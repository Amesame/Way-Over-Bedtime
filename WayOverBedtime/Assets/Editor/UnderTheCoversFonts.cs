using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;

public static class UnderTheCoversFonts
{
    private const string Folder = "Assets/UI/Fonts/";
    private const string ExtendedPunctuation = "‘’“”–—…×";

    private const string DisplayCharacters =
        " ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789.,:;!?-–—/'‘’\"“”()&+…_%";

    [MenuItem("Tools/Way Over Bedtime/Under the Covers/Rebuild Bedroom Pencil atlas")]
    public static void RebuildDisplay()
    {
        PrepareFont("BedroomPencil-Regular", DisplayCharacters, true);
        Prepare();
    }

    [MenuItem("Tools/Way Over Bedtime/Under the Covers/Prepare font assets")]
    public static void Prepare()
    {
        string characters = new string(Enumerable.Range(32, 95).Select(code => (char)code).ToArray());
        var regular = PrepareFont("AtkinsonHyperlegibleNext-Regular", characters + ExtendedPunctuation);
        PrepareFont("AtkinsonHyperlegibleNext-SemiBold", characters + ExtendedPunctuation);
        var display = PrepareFont("BedroomPencil-Regular", DisplayCharacters);
        AddFallback(display, regular);
        // The chapter completion checkmark is in the existing Source Sans atlas.
        AddFallback(regular, AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Folder + "SourceSans3-Regular SDF.asset"));
        AssetDatabase.SaveAssets();
    }

    private static void AddFallback(TMP_FontAsset font, TMP_FontAsset fallback)
    {
        if (fallback == null) throw new InvalidOperationException($"Missing fallback for {font.name}");
        font.fallbackFontAssetTable ??= new System.Collections.Generic.List<TMP_FontAsset>();
        if (font.fallbackFontAssetTable.Contains(fallback)) return;
        font.fallbackFontAssetTable.Add(fallback);
        EditorUtility.SetDirty(font);
    }

    private static TMP_FontAsset PrepareFont(string name, string characters, bool rebuild = false)
    {
        string path = Folder + name + " SDF.asset";
        var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
        if (existing != null && !rebuild) return existing;

        var source = AssetDatabase.LoadAssetAtPath<Font>(Folder + name + ".ttf");
        if (source == null) throw new InvalidOperationException($"Missing source font {name}");
        var font = TMP_FontAsset.CreateFontAsset(source, 64, 8,
            UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 1024, 1024,
            AtlasPopulationMode.Dynamic, false);
        font.name = name + " SDF";
        if (!font.TryAddCharacters(characters, out string missing, true))
            throw new InvalidOperationException($"{name} is missing required glyphs: {missing}");
        font.atlasPopulationMode = AtlasPopulationMode.Static;
        if (existing != null)
        {
            // Preserve both subasset file IDs. Authored TMP labels reference the shared
            // material directly, and material presets can reference the atlas texture.
            var atlas = existing.atlasTexture;
            var material = existing.material;
            var fallbacks = existing.fallbackFontAssetTable?.ToList();
            atlas.Reinitialize(font.atlasWidth, font.atlasHeight, font.atlasTexture.format, false);
            atlas.LoadRawTextureData(font.atlasTexture.GetRawTextureData<byte>());
            atlas.Apply(false);
            EditorUtility.CopySerialized(font, existing);
            existing.atlasTextures = new[] { atlas };
            existing.material = material;
            existing.fallbackFontAssetTable = fallbacks;
            existing.ReadFontAssetDefinition();
            EditorUtility.SetDirty(atlas);
            EditorUtility.SetDirty(existing);
            UnityEngine.Object.DestroyImmediate(font);
            return existing;
        }
        AssetDatabase.CreateAsset(font, path);
        AssetDatabase.AddObjectToAsset(font.atlasTexture, font);
        AssetDatabase.AddObjectToAsset(font.material, font);
        EditorUtility.SetDirty(font);
        return font;
    }
}
