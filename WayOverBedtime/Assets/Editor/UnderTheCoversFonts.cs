using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;

public static class UnderTheCoversFonts
{
    private const string Folder = "Assets/UI/Fonts/";
    public const string Name = "Schoolbell-Regular";

    [MenuItem("Tools/Way Over Bedtime/Typography/Rebuild Schoolbell atlas")]
    public static void RebuildDisplay()
    {
        PrepareFont(true);
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Tools/Way Over Bedtime/Typography/Prepare Schoolbell")]
    public static void Prepare()
    {
        PrepareFont(false);
        AssetDatabase.SaveAssets();
    }

    internal static TMP_FontAsset Schoolbell => PrepareFont(false);

    private static TMP_FontAsset PrepareFont(bool rebuild)
    {
        const string name = Name;
        string characters = new string(Enumerable.Range(32, 95).Select(code => (char)code).ToArray())
            + "·‘’“”–—…×";
        string path = Folder + name + " SDF.asset";
        var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
        if (existing != null && !rebuild) return existing;

        var source = AssetDatabase.LoadAssetAtPath<Font>(Folder + name + ".ttf");
        if (source == null) throw new InvalidOperationException($"Missing source font {name}");
        var font = TMP_FontAsset.CreateFontAsset(source, 80, 8,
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

            atlas.Reinitialize(font.atlasWidth, font.atlasHeight, font.atlasTexture.format, false);
            atlas.LoadRawTextureData(font.atlasTexture.GetRawTextureData<byte>());
            atlas.Apply(false);
            EditorUtility.CopySerialized(font, existing);
            existing.atlasTextures = new[] { atlas };
            existing.material = material;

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
