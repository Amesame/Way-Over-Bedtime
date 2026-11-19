using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;

public static class UnderTheCoversFonts
{
    private const string Folder = "Assets/UI/Fonts/";
    private const string ExtendedPunctuation = "‘’“”–—…×";

    [MenuItem("Tools/Way Over Bedtime/Under the Covers/Prepare font assets")]
    public static void Prepare()
    {
        string characters = new string(Enumerable.Range(32, 95).Select(code => (char)code).ToArray());
        var regular = PrepareFont("AtkinsonHyperlegibleNext-Regular", characters + ExtendedPunctuation);
        PrepareFont("AtkinsonHyperlegibleNext-SemiBold", characters + ExtendedPunctuation);
        var display = PrepareFont("BedroomPencil-Regular",
            " ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789.,:;!?-–—/'’\"“”()&+…_%");
        display.fallbackFontAssetTable ??= new System.Collections.Generic.List<TMP_FontAsset>();
        if (!display.fallbackFontAssetTable.Contains(regular))
        {
            display.fallbackFontAssetTable.Add(regular);
            EditorUtility.SetDirty(display);
        }
        AssetDatabase.SaveAssets();
    }

    private static TMP_FontAsset PrepareFont(string name, string characters)
    {
        string path = Folder + name + " SDF.asset";
        var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
        if (existing != null) return existing;

        var source = AssetDatabase.LoadAssetAtPath<Font>(Folder + name + ".ttf");
        if (source == null) throw new InvalidOperationException($"Missing source font {name}");
        var font = TMP_FontAsset.CreateFontAsset(source, 64, 8,
            UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 1024, 1024,
            AtlasPopulationMode.Dynamic, false);
        font.name = name + " SDF";
        if (!font.TryAddCharacters(characters, out string missing, true))
            throw new InvalidOperationException($"{name} is missing required glyphs: {missing}");
        font.atlasPopulationMode = AtlasPopulationMode.Static;
        AssetDatabase.CreateAsset(font, path);
        AssetDatabase.AddObjectToAsset(font.atlasTexture, font);
        AssetDatabase.AddObjectToAsset(font.material, font);
        EditorUtility.SetDirty(font);
        return font;
    }
}
