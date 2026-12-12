using System.IO;
using UnityEditor;
using UnityEngine;

// EDITOR TOOL (must live in a folder called "Editor").
// URP's Lit shader wants ONE "Metallic Map": metallic in the RGB channels and
// smoothness in the ALPHA channel. Most free PBR sets give a separate metallic map
// and a ROUGHNESS map instead (roughness = 1 - smoothness).
// This tool combines them: select both textures, then
// Assets > Candy Run > Pack Metallic + Smoothness.
public static class MetallicSmoothnessPacker
{
    [MenuItem("Assets/Candy Run/Pack Metallic + Smoothness")]
    static void Pack()
    {
        Texture2D metal = null, rough = null;
        foreach (Object o in Selection.objects)
        {
            if (o is not Texture2D t) continue;
            string n = t.name.ToLower();
            if (n.Contains("rough")) rough = t;
            else if (n.Contains("metal")) metal = t;
        }
        if (metal == null || rough == null)
        {
            Debug.LogError("Select BOTH the metallic texture and the roughness texture first.");
            return;
        }

        int w = rough.width, h = rough.height;
        Color[] m = ReadPixels(metal, w, h);
        Color[] r = ReadPixels(rough, w, h);

        // Linear (non-sRGB) texture: these are data values, not colours.
        var packed = new Texture2D(w, h, TextureFormat.RGBA32, false, true);
        var outPx = new Color[w * h];
        for (int i = 0; i < outPx.Length; i++)
        {
            float metallic = m[i].r;
            float smoothness = 1f - r[i].r;            // roughness -> smoothness
            outPx[i] = new Color(metallic, metallic, metallic, smoothness);
        }
        packed.SetPixels(outPx);
        packed.Apply();

        // Save next to the roughness texture as a PNG.
        string folder = Path.GetDirectoryName(AssetDatabase.GetAssetPath(rough));
        string path = Path.Combine(folder, "Foil_MetallicSmoothness.png").Replace('\\', '/');
        File.WriteAllBytes(path, packed.EncodeToPNG());
        Object.DestroyImmediate(packed);
        AssetDatabase.ImportAsset(path);

        // Mark it as data (not colour) so the GPU does not "gamma correct" it.
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.sRGBTexture = false;
        importer.SaveAndReimport();

        Debug.Log("Packed metallic + smoothness into " + path);
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    // Copies a texture into a readable array of pixels by drawing it into a RenderTexture,
    // so the original textures don't need "Read/Write" enabled.
    static Color[] ReadPixels(Texture2D src, int w, int h)
    {
        RenderTexture rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32,
                                                      RenderTextureReadWrite.Linear);
        Graphics.Blit(src, rt);
        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = rt;

        var tmp = new Texture2D(w, h, TextureFormat.RGBA32, false, true);
        tmp.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        tmp.Apply();

        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(rt);
        Color[] px = tmp.GetPixels();
        Object.DestroyImmediate(tmp);
        return px;
    }
}