// My own URP shader: Blinn-Phong lighting with normal mapping.
// Light = ambient (light probes / sky) + for every light: diffuse (Lambert) + specular (Blinn-Phong).
Shader "CandyRun/BlinnPhongNormal"
{
    Properties
    {
        _BaseMap ("Albedo Texture", 2D) = "white" {}
        _BaseColor ("Albedo Color", Color) = (1, 1, 1, 1)
        [Normal] _NormalMap ("Normal Map", 2D) = "bump" {}
        _NormalStrength ("Normal Strength", Range(0, 2)) = 1
        _SpecColor ("Specular Color", Color) = (1, 1, 1, 1)
        _Shininess ("Shininess", Range(2, 256)) = 32
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        // Shared by all passes. Material values live in one constant buffer,
        // which makes the shader compatible with URP's SRP Batcher.
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;       // tiling (xy) and offset (zw) from the material
            half4  _BaseColor;
            half4  _SpecColor;
            half   _NormalStrength;
            half   _Shininess;
        CBUFFER_END
        ENDHLSL

        // ---------------------------------------------------------------- main pass
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            // Variants so the shader can receive shadows and extra (point / spot) lights.
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile _ _FORWARD_PLUS          // Forward+ light loop (older name)
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP    // Forward+ light loop (newer name)

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);   SAMPLER(sampler_BaseMap);
            TEXTURE2D(_NormalMap); SAMPLER(sampler_NormalMap);

            struct Attributes                    // per-vertex data from the mesh
            {
                float4 positionOS : POSITION;    // OS = object space
                float3 normalOS   : NORMAL;
                float4 tangentOS  : TANGENT;     // w = +1 or -1 (bitangent direction)
                float2 uv         : TEXCOORD0;
            };

            struct Varyings                      // vertex -> fragment (interpolated)
            {
                float4 positionCS : SV_POSITION; // CS = clip space
                float2 uv         : TEXCOORD0;
                float3 positionWS : TEXCOORD1;   // WS = world space
                float3 normalWS   : TEXCOORD2;
                float4 tangentWS  : TEXCOORD3;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                // Model matrix: object space -> world space.
                OUT.positionWS = TransformObjectToWorld(IN.positionOS.xyz);
                // View matrix, then Projection matrix: world space -> clip space.
                OUT.positionCS = TransformWorldToHClip(OUT.positionWS);

                // Normals use the inverse-transpose of the model matrix (correct with non-uniform scale).
                OUT.normalWS  = TransformObjectToWorldNormal(IN.normalOS);
                OUT.tangentWS = float4(TransformObjectToWorldDir(IN.tangentOS.xyz),
                                       IN.tangentOS.w * GetOddNegativeScale());

                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);   // uv * tiling + offset
                return OUT;
            }

            // Blinn-Phong for ONE light. L = direction to the light, V = direction to the camera.
            half3 BlinnPhong(Light light, half3 N, half3 V, half3 albedo)
            {
                half3 L = light.direction;
                half3 H = normalize(L + V);                    // half vector between L and V
                half  NdotL = saturate(dot(N, L));             // Lambert diffuse term
                half  spec  = pow(saturate(dot(N, H)), _Shininess);
                spec *= step(0.0001, NdotL);                   // no highlight on the dark side

                half3 radiance = light.color * (light.distanceAttenuation * light.shadowAttenuation);
                return radiance * (albedo * NdotL + _SpecColor.rgb * spec);
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv).rgb * _BaseColor.rgb;

                // ---- Normal mapping: tangent-space normal from the texture -> world space.
                half3 normalTS = UnpackNormalScale(
                    SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, IN.uv), _NormalStrength);
                float3 n = normalize(IN.normalWS);
                float3 t = normalize(IN.tangentWS.xyz);
                float3 b = cross(n, t) * IN.tangentWS.w;      // bitangent
                half3  N = normalize(TransformTangentToWorld(normalTS, half3x3(t, b, n)));

                half3 V = GetWorldSpaceNormalizeViewDir(IN.positionWS);

                // ---- Ambient: light from the sky / light probes (spherical harmonics).
                half3 color = SampleSH(N) * albedo;

                // ---- Main (directional) light, with real-time shadows.
                Light mainLight = GetMainLight(TransformWorldToShadowCoord(IN.positionWS));
                color += BlinnPhong(mainLight, N, V, albedo);

                // ---- Additional lights (point and spot lights).
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0;          // needed by the Forward+ light loop
                inputData.positionWS = IN.positionWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(IN.positionCS);

                uint lightCount = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(lightCount)
                    Light light = GetAdditionalLight(lightIndex, IN.positionWS, half4(1, 1, 1, 1));
                    color += BlinnPhong(light, N, V, albedo);
                LIGHT_LOOP_END
                #endif

                return half4(color, 1);
            }
            ENDHLSL
        }

        // ---------------------------------------------------------------- shadow caster
        // Renders the object into the shadow map so it CASTS shadows.
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex ShadowVert
            #pragma fragment ShadowFrag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;   // set by URP while rendering shadows
            float3 _LightPosition;

            struct ShadowAttributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };

            float4 ShadowVert(ShadowAttributes IN) : SV_POSITION
            {
                float3 positionWS = TransformObjectToWorld(IN.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(IN.normalOS);
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                    float3 lightDir = normalize(_LightPosition - positionWS);
                #else
                    float3 lightDir = _LightDirection;
                #endif
                // Bias pushes the surface slightly away to avoid "shadow acne".
                float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, lightDir));
                #if UNITY_REVERSED_Z
                    positionCS.z = min(positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #else
                    positionCS.z = max(positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                return positionCS;
            }

            half4 ShadowFrag() : SV_Target { return 0; }
            ENDHLSL
        }

        // ---------------------------------------------------------------- depth / normals
        // Used by URP for the depth texture and screen-space ambient occlusion.
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex DepthVert
            #pragma fragment DepthFrag
            float4 DepthVert(float4 positionOS : POSITION) : SV_POSITION
            {
                return TransformObjectToHClip(positionOS.xyz);
            }
            half DepthFrag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On

            HLSLPROGRAM
            #pragma vertex DNVert
            #pragma fragment DNFrag
            struct DNAttributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct DNVaryings   { float4 positionCS : SV_POSITION; float3 normalWS : TEXCOORD0; };

            DNVaryings DNVert(DNAttributes IN)
            {
                DNVaryings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                return OUT;
            }
            half4 DNFrag(DNVaryings IN) : SV_Target
            {
                return half4(normalize(IN.normalWS), 0);
            }
            ENDHLSL
        }
    }
}
