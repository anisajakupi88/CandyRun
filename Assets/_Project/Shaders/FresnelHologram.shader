// My own URP shader: a transparent, glowing (emissive) Fresnel hologram
// with animated scanlines (scrolling texture coordinates) and a slight flicker.
Shader "CandyRun/FresnelHologram"
{
    Properties
    {
        [HDR] _HoloColor ("Hologram Color (HDR)", Color) = (0.3, 1.4, 2.0, 1)
        _FresnelPower ("Fresnel Power", Range(0.5, 8)) = 2.5
        _FresnelIntensity ("Fresnel Intensity", Range(0, 4)) = 1.5
        _BaseAlpha ("Base Opacity", Range(0, 1)) = 0.1
        [NoScaleOffset] _ScanTex ("Scanline Texture", 2D) = "white" {}
        _ScanTiling ("Scanlines per Metre", Float) = 20
        _ScanSpeed ("Scan Speed", Float) = 1.5
        _ScanStrength ("Scan Strength", Range(0, 1)) = 0.4
        _FlickerSpeed ("Flicker Speed", Float) = 15
    }

    SubShader
    {
        // Transparent objects are drawn after all opaque ones, back to front.
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "Hologram"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha One   // ADDITIVE: colour * alpha is added to what is behind -> it glows
            ZWrite Off           // don't hide things behind it in the depth buffer
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _HoloColor;
                half  _FresnelPower;
                half  _FresnelIntensity;
                half  _BaseAlpha;
                float _ScanTiling;
                float _ScanSpeed;
                half  _ScanStrength;
                float _FlickerSpeed;
            CBUFFER_END

            TEXTURE2D(_ScanTex); SAMPLER(sampler_ScanTex);

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float2 uv         : TEXCOORD2;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionWS = TransformObjectToWorld(IN.positionOS.xyz);   // Model
                OUT.positionCS = TransformWorldToHClip(OUT.positionWS);       // View x Projection
                OUT.normalWS   = TransformObjectToWorldNormal(IN.normalOS);
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 N = normalize(IN.normalWS);
                float3 V = GetWorldSpaceNormalizeViewDir(IN.positionWS);

                // Fresnel: 0 where the surface faces the camera, 1 at the silhouette edges.
                half fresnel = pow(1.0 - saturate(dot(N, V)), _FresnelPower) * _FresnelIntensity;

                // Animated UVs: v comes from the world height and scrolls with time,
                // so the scanlines move upward through the object.
                float2 scanUV = float2(IN.uv.x, IN.positionWS.y * _ScanTiling - _Time.y * _ScanSpeed);
                half scan = SAMPLE_TEXTURE2D(_ScanTex, sampler_ScanTex, scanUV).r * _ScanStrength;

                // Small flicker like a projector.
                half flicker = 0.9 + 0.1 * sin(_Time.y * _FlickerSpeed);

                half alpha = saturate((_BaseAlpha + fresnel + scan) * flicker);
                half3 color = _HoloColor.rgb * (1.0 + fresnel);   // edges brighter (HDR -> bloom)
                return half4(color, alpha);
            }
            ENDHLSL
        }
        // No ShadowCaster pass: a hologram is light, so it does not cast shadows.
    }
}
