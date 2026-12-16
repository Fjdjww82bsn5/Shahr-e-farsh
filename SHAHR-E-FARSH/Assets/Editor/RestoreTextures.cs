#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Creates the carpet textures for this project when the png files are missing.
/// In the GitHub repository the original 1024px artworks are not stored, so this
/// editor script generates stylized procedural Persian-carpet patterns
/// (red and blue variants) used by the CI APK build. Locally, if the original
/// Assets/Art/Textures/*.png files exist, they are kept untouched.
/// Runs automatically on editor load and is also called by BuildAndroid.
/// </summary>
public static class RestoreTextures
{
    const string TextureDir = "Assets/Art/Textures";
    const int Size = 512;

    [InitializeOnLoadMethod]
    static void OnLoad() => Ensure();

    /// <summary>Generates procedural carpet pngs if the files are missing.</summary>
    public static void Ensure()
    {
        Directory.CreateDirectory(TextureDir);
        WriteIfMissing("PersianCarpet_Red.png",
            new Color32(140, 32, 28, 255), new Color32(168, 48, 34, 255));
        WriteIfMissing("PersianCarpet_Blue.png",
            new Color32(28, 44, 82, 255), new Color32(40, 66, 112, 255));
        AssetDatabase.Refresh();
    }

    static void WriteIfMissing(string fileName, Color32 fieldDark, Color32 fieldLight)
    {
        string path = TextureDir + "/" + fileName;
        if (File.Exists(path)) return;

        Color32 deep = Blend(fieldDark, new Color32(0, 0, 0, 255), 0.45f);
        Color32 gold = new Color32(196, 152, 76, 255);
        Color32 goldDark = new Color32(148, 110, 52, 255);
        Color32 pale = Blend(gold, new Color32(255, 255, 255, 255), 0.55f);

        var tex = new Texture2D(Size, Size, TextureFormat.RGB24, false);
        var px = new Color32[Size * Size];
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                int edge = Mathf.Min(Mathf.Min(x, y), Mathf.Min(Size - 1 - x, Size - 1 - y));
                int med = Mathf.Abs(x - Size / 2) + Mathf.Abs(y - Size / 2);
                int corner = Mathf.Min(Mathf.Min(x + y, x + Size - 1 - y),
                                       Mathf.Min(Size - 1 - x + y, Size - 1 - x + Size - 1 - y));
                Color32 c;

                if (edge < 12) c = deep;                                   // outer edge
                else if (edge < 34)                                        // outer band with diamonds
                {
                    c = ((x + y) / 11 % 2 == 0) ? goldDark : deep;
                }
                else if (edge < 44) c = gold;                              // gold divider line
                else if (corner < 96 && corner > 66) c = goldDark;         // corner spandrel arc
                else if (med < 34) c = pale;                               // medallion rosette
                else if (med < 62) c = gold;                               // medallion ring
                else if (med < 70) c = deep;                               // medallion outline
                else if (med > 116 && med < 124) c = goldDark;             // inner diamond outline
                else if (med > 168 && med < 176) c = goldDark;             // outer diamond outline
                else
                {
                    c = ((x / 16 + y / 16) % 2 == 0) ? fieldDark : fieldLight;  // woven field
                    int gx = x % 64, gy = y % 64;                              // small motifs
                    if (Mathf.Abs(gx - 32) + Mathf.Abs(gy - 32) < 5) c = goldDark;
                }

                float n = ((x * 7919 ^ y * 104729) & 15) / 15f * 0.10f - 0.05f;  // fabric noise
                px[y * Size + x] = Shade(c, n);
            }
        }
        tex.SetPixels32(px);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        Debug.Log("[RestoreTextures] generated procedural " + fileName);
    }

    static Color32 Blend(Color32 a, Color32 b, float t)
    {
        return new Color32(
            (byte)Mathf.RoundToInt(Mathf.Lerp(a.r, b.r, t)),
            (byte)Mathf.RoundToInt(Mathf.Lerp(a.g, b.g, t)),
            (byte)Mathf.RoundToInt(Mathf.Lerp(a.b, b.b, t)),
            255);
    }

    static Color32 Shade(Color32 c, float d)
    {
        return new Color32(
            (byte)Mathf.Clamp(c.r + d * 255f, 0f, 255f),
            (byte)Mathf.Clamp(c.g + d * 255f, 0f, 255f),
            (byte)Mathf.Clamp(c.b + d * 255f, 0f, 255f),
            c.a);
    }
}
#endif
