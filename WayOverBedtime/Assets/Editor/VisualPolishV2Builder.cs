using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;
using WayOverBedtime.Core;
using Object = UnityEngine.Object;

/// <summary>Final authoring pass. Source paintings are immutable; generated bindings are repeatable.</summary>
public static partial class VisualPolishV2Builder
{
    public const string Root = "Assets/Artwork/VisualPolishV2/";
    private const string Views = "Assets/UI/Resources/UI/";
    [Serializable] public sealed class Entry { public string source, runtime, sha256; public int width, height; public Vector2 pivot; }
    [Serializable] public sealed class Sequence { public string id; public string[] paths; public float[] durations; }
    [Serializable] public sealed class Catalog { public int version; public string sourceCommit; public Entry[] entries; public Sequence[] sequences; }
    [Serializable] public sealed class Binding { public string source, runtime, sha256; public string[] consumerScenes; }
    [Serializable] public sealed class IntegrationMap { public string selection; public int importedPngs; public Binding[] bindings; }
    private static Catalog catalog;
    private static readonly HashSet<string> used = new HashSet<string>();
    private static Dictionary<string, Sprite> replacements;
    private static Sprite Art(string relative)
    {
        string path = Root + relative;
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null) throw new InvalidOperationException("Missing locked sprite: " + path);
        used.Add(path); return sprite;
    }
    /// <summary>
    /// The locked control plates carry a transparent gutter. At a 48-52 px target that gutter collapses
    /// the visible plate to a thin band, so the same artwork is cropped to its alpha bounds and the
    /// nine-slice border is reduced by the gutter it lost. The source painting stays untouched.
    /// </summary>
    private static Sprite TrimmedSlice(string relative)
    {
        var source = Art(relative);
        string path = Root + "derived/ui/controls/" + relative.Replace("/", "_").Replace(".png", "") + ".png";
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        texture.LoadImage(File.ReadAllBytes(Root + relative));
        int w = texture.width, h = texture.height;
        var pixels = texture.GetPixels();
        int xMin = w, yMin = h, xMax = -1, yMax = -1;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                if (pixels[y * w + x].a > .01f)
                { if (x < xMin) xMin = x; if (x > xMax) xMax = x; if (y < yMin) yMin = y; if (y > yMax) yMax = y; }
        if (xMax <= xMin || yMax <= yMin) { xMin = yMin = 0; xMax = w - 1; yMax = h - 1; }
        int cw = xMax - xMin + 1, ch = yMax - yMin + 1;
        if (!File.Exists(path))
        {
            var cropped = new Texture2D(cw, ch, TextureFormat.RGBA32, false);
            cropped.SetPixels(texture.GetPixels(xMin, yMin, cw, ch));
            cropped.Apply();
            File.WriteAllBytes(path, cropped.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(cropped);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }
        UnityEngine.Object.DestroyImmediate(texture);
        // The source border survives the crop, reduced by the gutter on each side.
        var border = source.border;
        border = new Vector4(
            Mathf.Max(0, border.x - xMin), Mathf.Max(0, border.y - yMin),
            Mathf.Max(0, border.z - (w - 1 - xMax)), Mathf.Max(0, border.w - (h - 1 - yMax)));
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        bool single = importer.spriteImportMode == SpriteImportMode.Single;
        if (!single || importer.spriteBorder != border)
        {
            importer.textureType = TextureImporterType.Sprite;
            // A generated PNG imports as Multiple; the per-sprite entry would keep border at zero.
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = source.pixelsPerUnit;
            importer.alphaIsTransparency = true; importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.spriteBorder = border;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    /// <summary>A rounded plate drawn from a signed distance field: no folded corner, clean mask shape.</summary>
    private static Sprite Rounded(string name, Color fill, Color rim, float rimWidth)
    {
        string path = Root + "derived/ui/" + name + ".png";
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        if (!File.Exists(path))
        {
            const int size = 128; const float radius = 20f;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];
            float half = size / 2f - 1.5f;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float qx = Mathf.Abs(x + .5f - size / 2f) - (half - radius);
                    float qy = Mathf.Abs(y + .5f - size / 2f) - (half - radius);
                    float distance = Mathf.Min(Mathf.Max(qx, qy), 0f)
                        + Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f)) - radius;
                    float alpha = Mathf.Clamp01(.5f - distance);
                    var color = fill; color.a *= alpha;
                    float band = Mathf.Clamp01((rimWidth - distance) / 1.5f);
                    if (band > 0f) color = Color.Lerp(color, rim, band * rim.a);
                    pixels[y * size + x] = color;
                }
            texture.SetPixels(pixels); texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true; importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.spritePixelsPerUnit = 100;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static Sprite RoundedMask() => Rounded("round-mask", Color.white, Color.white, 0f);

    private static Sprite RoundedPlate() => Rounded("round-plate",
        new Color(.93f, .86f, .74f, 1f), new Color(.16f, .12f, .18f, .55f), 2f);

    /// <summary>A pre-warped door sits on a full-room canvas; import it as one centred sprite.</summary>
    private static Sprite DoorOverlay(string name)
    {
        string path = Root + "derived/door/" + name + ".png";
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer == null) return null;
        if (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100;
            importer.alphaIsTransparency = true; importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    /// <summary>The door leaf crop ships with the source art; import it as one centred sprite.</summary>
    private static Sprite DoorLeaf(string name)
    {
        string path = Root + "derived/door/" + name + ".png";
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer == null) return null;
        if (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100;
            importer.alphaIsTransparency = true; importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static SpriteSequence Frames(string name)
    {
        var sequence = catalog.sequences.First(s => s.id == name);
        return new SpriteSequence { frames = sequence.paths.Select(Art).ToArray(), durations = sequence.durations };
    }
    private static SpriteSequence Frames(string[] paths, float duration)
        => new SpriteSequence { frames = paths.Select(Art).ToArray(), durations = paths.Select(_ => duration).ToArray() };

    [MenuItem("Tools/Way Over Bedtime/Visual Polish V2/Build and verify")]
    public static void BuildAndVerify()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode before building artwork.");
        used.Clear();
        string original = EditorSceneManager.GetActiveScene().path;
        Import();
        Theme();
        BuildDerivedPhoneArtwork();
        replacements = ReplacementMap();
        foreach (string path in new[] { "MetaViews", "GameplayMetaViews", "Guidance", "NightBriefing", "ResultShell", "Confirmation", "PreparationPanel", "Notice", "WaitingNote", "SceneCurtain" })
            Edit(Views + path + ".prefab");
        Edit("Assets/Artwork/Prefabs/Pause.prefab");
        Edit("Assets/Artwork/Prefabs/Tutorial.prefab");
        Edit("Assets/UI/Prefabs/PaperLedgerRow.prefab");
        Edit("Assets/UI/Prefabs/PrimaryButton.prefab");
        Edit("Assets/UI/Prefabs/SecondaryButton.prefab");
        foreach (string sceneName in new[] { "TitleScene", "GameScene", "Night2Scene", "Night3Scene", "WinScene", "DeathScene" })
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/" + sceneName + ".unity");
            foreach (var root in scene.GetRootGameObjects()) ApplyUi(root);
            int night = sceneName == "GameScene" ? 1 : sceneName == "Night2Scene" ? 2 : sceneName == "Night3Scene" ? 3 : 0;
            if (night > 0) Gameplay(night);
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        }
        Atlases();
        AssetDatabase.SaveAssets();
        WriteIntegrationMap();
        if (!string.IsNullOrEmpty(original)) EditorSceneManager.OpenScene(original);
        else EditorSceneManager.OpenScene("Assets/Scenes/TitleScene.unity");
        Debug.Log("Visual Polish V2: verified " + catalog.entries.Length + " imports, authored six scenes and shared views.");
    }

    /// <summary>Refresh only panel composition; never rebuild gameplay or locked artwork.</summary>
    public static void RefreshPanelDesign(GameObject root)
    {
        Composition(root);
        foreach (var result in root.GetComponentsInChildren<RunResultPresenter>(true)) Results(result);
        LessonPlates(root);
        ReadableControls(root);
        DialogMetrics(root);
        StorybookPanelAuthoring.Apply(root);
    }
    public static void Import()
    {
        string file = Root + "runtime-catalog.json";
        if (!File.Exists(file)) throw new InvalidOperationException("Run python3 docs/visual-polish-v2/tools/prepare_runtime_artwork.py first.");
        catalog = JsonUtility.FromJson<Catalog>(File.ReadAllText(file));
        AssetDatabase.Refresh();
        foreach (var entry in catalog.entries)
        {
            var importer = AssetImporter.GetAtPath(entry.runtime) as TextureImporter;
            if (importer == null) throw new InvalidOperationException("Not imported: " + entry.runtime);
            string before = EditorJsonUtility.ToJson(importer);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100;
            importer.mipmapEnabled = false; importer.isReadable = false; importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp; importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 2048;
            var settings = new TextureImporterSettings(); importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteAlignment = (int)SpriteAlignment.Custom; settings.spritePivot = entry.pivot;
            importer.SetTextureSettings(settings);
            if (entry.source == "assets/ui/controls/panel/normal.png")
                importer.spriteBorder = new Vector4(entry.width * .10f, entry.height * .10f, entry.width * .10f, entry.height * .10f);
            var android = importer.GetPlatformTextureSettings("Android");
            android.name = "Android"; android.overridden = true; android.maxTextureSize = 2048;
            bool detailed = entry.source.Contains("/controls/") || entry.source.Contains("/icons/") || entry.source.Contains("/ui/") || entry.pivot.y < .15f;
            android.format = detailed ? TextureImporterFormat.ASTC_4x4 : TextureImporterFormat.ASTC_6x6;
            android.compressionQuality = 100; importer.SetPlatformTextureSettings(android);
            if (before != EditorJsonUtility.ToJson(importer)) importer.SaveAndReimport();
        }
    }

    private static void Theme()
    {
        UnderTheCoversFonts.Prepare();
        foreach (string name in new[] { "UiTheme", "UnderTheCoversTheme" })
        {
            var theme = AssetDatabase.LoadAssetAtPath<UiTheme>(Views + name + ".asset");
            theme.headingFont = theme.bodyFont = theme.semiboldFont = UnderTheCoversFonts.Schoolbell;
            var fallback = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/UI/Fonts/SourceSans3-Regular SDF.asset");
            if (fallback != null && !theme.headingFont.fallbackFontAssetTable.Contains(fallback))
            { theme.headingFont.fallbackFontAssetTable.Add(fallback); EditorUtility.SetDirty(theme.headingFont); }
            theme.night = Hex(0x201B30); theme.charcoal = Hex(0x302639); theme.raised = Hex(0x44354F);
            theme.paper = Hex(0xF3E5CC); theme.agedPaper = Hex(0xCDBA9D); theme.ink = Hex(0x201B30);
            theme.lamplight = Hex(0xD89A50); theme.border = Hex(0x829FC5); theme.dawn = Hex(0xBBCAA6); theme.error = Hex(0xEBA38B);
            theme.panelSlice = null; // StorybookPanel supplies scalable geometry, never a raster plate.
            theme.primaryPaper = Art("assets/ui/controls/primary/normal.png");
            theme.secondaryPaper = Art("assets/ui/controls/secondary/normal.png");
            theme.pencilRule = Art("assets/base/UiRule.png");
            theme.transitionBackdrop = Art("assets/supplemental/effects/room-unlit-base.png");
            EditorUtility.SetDirty(theme);
        }
    }
    private static Color Hex(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);

    private static Dictionary<string, Sprite> ReplacementMap()
    {
        var result = new Dictionary<string, Sprite>();
        void Map(string source, string target) { result[source] = Art(target); }
        Map("HomeBedroom", "assets/base/Home.png"); Map("JournalBedroom", "assets/base/Journal.png");
        Map("SettingsBedroom", "assets/supplemental/effects/room-unlit-base.png");
        Map("TerminalBedroom", "assets/supplemental/effects/room-unlit-base.png");
        Map("DawnBedroom", "assets/base/Dawn.png"); Map("SettingsBlanket", "assets/complete-edition/room/quilt-00.png");
        foreach (string name in new[] { "TornFolio", "CharcoalFolio" }) Map(name, "assets/ui/controls/panel/normal.png");
        foreach (string name in new[] { "HomePlaySlip", "PrimarySlip", "ChapterPaper" }) Map(name, "assets/ui/controls/primary/normal.png");
        foreach (string name in new[] { "HomeNightsSlip", "SecondarySlip", "ChapterCharcoal" }) Map(name, "assets/ui/controls/secondary/normal.png");
        Map("PressedSlip", "assets/ui/controls/primary/pressed.png");
        Map("FolioTabPaper", "assets/ui/controls/tab-active/normal.png"); Map("SelectedTab", "assets/ui/controls/tab-active/normal.png");
        Map("FolioTabCharcoal", "assets/ui/controls/tab-inactive/normal.png");
        Map("FolioThumb", "assets/base/UiSliderThumb.png"); Map("SliderThumb", "assets/base/UiSliderThumb.png");
        Map("StitchedFill", "assets/base/UiSliderFill.png"); Map("StitchedRail", "assets/base/UiSliderRail.png"); Map("TabRule", "assets/base/UiRule.png");
        Map("CheckboxFrame", "assets/ui/controls/checkbox-off/normal.png"); Map("CheckboxCheck", "assets/ui/icons/256/check.png");
        Map("WindowRake", "assets/supplemental/effects/moonlight-shaft.png"); Map("Moonbeam", "assets/supplemental/effects/moonlight-shaft.png");
        string[] old = { "RecordsMark", "LeaderboardMark", "SettingsMark", "HelpMark", "SoundMark", "ReturnMark", "MusicMark", "EffectsMark" };
        string[] icons = { "records", "trophy", "settings", "help", "sound", "back", "music", "sound" };
        for (int i = 0; i < old.Length; i++) Map(old[i], "assets/ui/icons/256/" + icons[i] + ".png");
        string[] games = { "fight", "jump", "lane" };
        string[] chapters = { "ChapterPhone", "ChapterDoor", "ChapterLight" };
        for (int i = 0; i < games.Length; i++) Map(chapters[i], "assets/gameplay-vignettes/" + games[i] + ".png");
        Map("LessonPhone", "assets/complete-edition/tutorial/swipe-up.png"); Map("LessonTwoFingers", "assets/complete-edition/tutorial/two-finger-hold.png");
        Map("LessonFlashlight", "assets/complete-edition/tutorial/flashlight-hold.png");
        Map("MotherPortrait", "assets/complete-edition/threats-results/poses/mother/01-lean.png"); Map("FatherPortrait", "assets/complete-edition/threats-results/poses/father/01-inspect.png"); Map("ShadowPortrait", "assets/complete-edition/threats-results/poses/shadow/01-advance.png");
        string[] outcomes = { "FightClear", "JumpClear", "LaneClear", "MotherOutcome", "FatherOutcome", "ShadowOutcome", "JumpMiss", "LaneMiss" };
        string[] paintings = { "results/fight-win", "results/jump-win", "results/lane-win", "jumpscares/mother-pillow-jumpscare", "jumpscares/father-pillow-jumpscare", "jumpscares/shadow-pillow-jumpscare", "results/jump-miss", "results/lane-miss" };
        for (int i = 0; i < outcomes.Length; i++) Map(outcomes[i], "assets/complete-edition/threats-results/" + paintings[i] + "-landscape-safe.png");
        Map("FirstNightStamp", "assets/complete-edition/ui/badge-night-complete.png");
        Map("WideAwakeStamp", "assets/complete-edition/ui/star-bookmark.png");
        return result;
    }

    private static void Edit(string path)
    {
        if (!File.Exists(path)) return;
        var root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            ApplyUi(root);
            // Region ownership for the leaderboard lives on the page object; apply it after the
            // composition pass so no later step can restore the old page-space rects.
            if (path.EndsWith("MetaViews.prefab")) FixLeaderboard(root);
            if (path.EndsWith("Pause.prefab")) FixPause(root);
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }
    /// <summary>
    /// A deleted script leaves a component slot Unity refuses to serialize. Such a node is rebuilt by the
    /// composition pass, so the whole object is replaced and its children are lifted to the parent first.
    /// </summary>
    private static int StripMissing(GameObject root)
    {
        int removed = 0;
        foreach (var transform in root.GetComponentsInChildren<Transform>(true))
        {
            if (transform == null || transform.gameObject == root) continue;
            bool broken = false;
            foreach (var component in transform.GetComponents<Component>()) if (component == null) broken = true;
            if (!broken) continue;
            var parent = transform.parent;
            int children = transform.childCount;
            for (int i = children - 1; i >= 0; i--)
                transform.GetChild(i).SetParent(parent, false);
            UnityEngine.Object.DestroyImmediate(transform.gameObject);
            removed++;
        }
        return removed;
    }
    private static void ApplyUi(GameObject root)
    {
        // Practice was removed. Its objects must go before StripMissing, which would lift their
        // children into the safe area and leave the banner and sheet orphaned.
        foreach (var practice in root.GetComponentsInChildren<Transform>(true).ToArray())
        {
            if (practice == null) continue;
            if (practice.name == "PracticePresentation" || practice.name == "PracticeBanner" || practice.name == "PracticeSheet")
                UnityEngine.Object.DestroyImmediate(practice.gameObject);
        }
        int stripped = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(root) + StripMissing(root);
        if (stripped > 0) Debug.Log("Visual Polish V2: removed " + stripped + " missing component(s) from " + root.name);
        // Serialized sprite references include state artwork, illustrations and view arrays.
        foreach (var component in root.GetComponentsInChildren<Component>(true))
        {
            if (component == null || component is Transform) continue;
            var serialized = new SerializedObject(component);
            var property = serialized.GetIterator(); bool changed = false;
            while (property.NextVisible(true))
            {
                if (property.propertyType != SerializedPropertyType.ObjectReference || property.name == "m_Script") continue;
                if (property.objectReferenceValue is Sprite sprite && replacements.TryGetValue(sprite.name, out var replacement))
                { property.objectReferenceValue = replacement; changed = true; }
                else if (property.objectReferenceValue is Texture2D texture && replacements.TryGetValue(texture.name, out var plate))
                { property.objectReferenceValue = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GetAssetPath(plate)); changed = true; }
            }
            if (changed) serialized.ApplyModifiedPropertiesWithoutUndo();
        }
        foreach (var image in root.GetComponentsInChildren<Image>(true))
        {
            if (image.sprite == null) continue;
            if (image.sprite == UiTheme.Production.panelSlice) { image.type = Image.Type.Sliced; image.color = new Color(.58f, .52f, .66f, 1); }
            if (image.gameObject.TryGetComponent<AspectRatioFitter>(out var fit)) fit.aspectRatio = image.sprite.rect.width / image.sprite.rect.height;
        }
        foreach (var meta in root.GetComponentsInChildren<MetaMenuView>(true))
        {
            if (meta.home != null) Home(meta);
            if (meta.emptyHistoryArtwork != null) Spot(meta.emptyHistoryArtwork, "assets/supplemental/ui/individual/empty-history.png");
            if (meta.emptyRankArtwork != null) Spot(meta.emptyRankArtwork, "assets/supplemental/ui/individual/empty-rankings.png");
            if (meta.emptySubmissionArtwork != null) Spot(meta.emptySubmissionArtwork, "assets/supplemental/ui/individual/empty-submissions.png");
            if (meta.nickname != null)
            {
                var field = Ensure<PaintedNameField>(meta.nickname.gameObject);
                field.input = meta.nickname; field.artwork = meta.nickname.GetComponent<Image>();
                field.normal = Art("assets/complete-edition/ui/name-normal.png"); field.focused = Art("assets/complete-edition/ui/name-focused.png");
                field.invalidArtwork = Art("assets/complete-edition/ui/name-invalid.png"); field.disabled = Art("assets/complete-edition/ui/name-disabled.png");
                field.artwork.sprite = field.normal; field.artwork.color = Color.white;
                foreach (var image in meta.nickname.GetComponentsInChildren<Image>(true)) if (image != field.artwork) image.enabled = false;
                meta.nickname.textComponent.color = UiTheme.Production.ink; meta.nickname.caretColor = UiTheme.Production.ink;
                if (meta.nickname.placeholder is TMP_Text placeholder) placeholder.color = new Color(.20f, .16f, .24f, .72f);
                var existing = meta.leaderboard.status.transform.Find("NetworkArtworkV2");
                meta.onlineArtwork = existing != null ? existing.GetComponent<Image>() : UiFactory.Fill(meta.leaderboard.status.transform, "NetworkArtworkV2", Color.white);
                Box(meta.onlineArtwork.rectTransform, new Rect(-.08f, .1f, .07f, .8f)); meta.onlineArtwork.preserveAspect = true;
                meta.loadingArtwork = Art("assets/supplemental/ui/individual/loading-moon-spinner.png");
                meta.offlineArtwork = Art("assets/supplemental/ui/individual/offline-error-panda.png");
                meta.syncedArtwork = Art("assets/supplemental/ui/individual/sync-ink-arrows.png");
                meta.onlineArtwork.sprite = meta.loadingArtwork; meta.onlineArtwork.gameObject.SetActive(false);
            }
        }
        foreach (var briefing in root.GetComponentsInChildren<NightBriefingView>(true)) Briefing(briefing);
        foreach (var guidance in root.GetComponentsInChildren<NightBriefingPresenter>(true))
        {
            guidance.gameArt = new[] { "fight", "jump", "lane" }.Select(g => Art("assets/gameplay-vignettes/" + g + ".png")).ToArray();
            guidance.objectivePlates = guidance.gameArt;
            guidance.lessonPlates = new[] { "swipe-up", "two-finger-hold", "flashlight-hold" }
                .Select(g => Art("assets/complete-edition/tutorial/" + g + ".png")).ToArray();
            if (guidance.playingMarks != null) foreach (var mark in guidance.playingMarks) mark.color = UiTheme.Production.lamplight;
        }
        foreach (var button in root.GetComponentsInChildren<Button>(true)) Dress(button);
        Composition(root);
        // Scene instances of MetaViews carry their own overrides; keep the leaderboard geometry in sync.
        FixLeaderboard(root);
        FixPause(root);
        // The pause sheet is authored for 16:9; lift its action band inside the paper at 2.2:1.
        // The leaderboard ledger was flush to the top/right and its title sat off the paper over the
        // bright window; both are anchored to the paper now.
        foreach (var panel in root.GetComponentsInChildren<Transform>(true))
        {
            if (panel.name != "LeaderboardPanel") continue;
            var ledger = panel.Find("LeaderboardLedger") as RectTransform;
            if (ledger != null) Box(ledger, new Rect(.20f, .10f, .77f, .82f));
            // The title sits over the night window; move it onto the ledger paper.
            var header = panel.GetComponentsInChildren<RectTransform>(true).FirstOrDefault(t => t.name == "Header");
            if (header != null) Box(header, new Rect(.24f, .79f, .52f, .16f));
            var nickname = panel.GetComponentsInChildren<TMP_InputField>(true).FirstOrDefault(field => field.name == "NicknameInput");
            if (nickname != null && nickname.textComponent != null)
            {
                nickname.textComponent.margin = new Vector4(18, 8, 18, 8);
                var textRect = nickname.textComponent.rectTransform;
                textRect.offsetMin = new Vector2(12, 4); textRect.offsetMax = new Vector2(-12, -4);
            }
            // The page's adaptive regions own these rects at runtime; the prefab anchors alone lose.
            var adaptive = panel.GetComponentInParent<UiAdaptivePage>();
            if (adaptive != null)
            {
                adaptive.Normalize();
                void Set(RectTransform rect, Rect box)
                {
                    if (rect == null) return;
                    var value = new Vector4(box.x, box.y, box.width, box.height);
                    var list = adaptive.regions.Where(region => region.rect != rect).ToList();
                    list.Add(new UiAdaptivePage.Region { rect = rect, normal = value, large = value });
                    adaptive.regions = list.ToArray();
                }
                Set(header, new Rect(.24f, .79f, .52f, .16f));
                var tabs = panel.GetComponentsInChildren<RectTransform>(true).FirstOrDefault(t => t.name == "NightTabs");
                if (tabs != null)
                {
                    Set(tabs, new Rect(0, .82f, 1, .16f));
                    var buttons = tabs.GetComponentsInChildren<Button>(true);
                    for (int i = 0; i < buttons.Length && i < 3; i++)
                        Set((RectTransform)buttons[i].transform, new Rect(i / 3f + .01f, 0, .31f, 1));
                }
                var ranking = panel.GetComponentsInChildren<RectTransform>(true).FirstOrDefault(t => t.name == "RankingRegion");
                if (ranking != null) Set(ranking, new Rect(0, 0, 1, .80f));
                var refresh = panel.GetComponentsInChildren<RectTransform>(true).FirstOrDefault(t => t.name == "RefreshButton");
                if (refresh != null) Set(refresh, new Rect(.68f, .015f, .30f, .10f));
            }
        }
        // Practice was removed; the presentation itself is cleaned before StripMissing above.
        foreach (var actions in root.GetComponentsInChildren<Transform>(true).ToArray())
        {
            if (actions == null || actions.name != "Actions") continue;
            var button = actions.Find("Practice");
            if (button != null) UnityEngine.Object.DestroyImmediate(button.gameObject);
        }
        // Text size is fixed; the row is removed from every authored settings variant.
        foreach (var row in root.GetComponentsInChildren<Transform>(true))
            if (row.name == "TextScaleCaption" || row.name == "TextScaleValue" || row.name == "TextScaleValueCaption" || row.name == "TextScaleSlider")
                row.gameObject.SetActive(false);
        // The gold fill sat proud of its blue track; inset it slightly on every slider.
        foreach (var slider in root.GetComponentsInChildren<Slider>(true))
        {
            var fill = slider.fillRect;
            if (fill == null) continue;
            fill.anchorMin = new Vector2(.03f, .18f);
            fill.anchorMax = new Vector2(.97f, .82f);
            fill.offsetMin = fill.offsetMax = Vector2.zero;
        }
        foreach (var pause in root.GetComponentsInChildren<Transform>(true))
        {
            if (!pause.name.StartsWith("Pause")) continue;
            var actions = pause.Find("Actions") as RectTransform;
            if (actions != null) Box(actions, new Rect(.10f, .185f, .80f, .46f));
        }
        LessonPlates(root);
        ReadableControls(root);
        foreach (var result in root.GetComponentsInChildren<RunResultPresenter>(true)) Results(result);
        DialogMetrics(root);
        StorybookPanelAuthoring.Apply(root);
    }

    private static void DialogMetrics(GameObject root)
    {
        foreach (var page in root.GetComponentsInChildren<UiPageView>(true))
        {
            if (page.name != "Notice" && page.name != "Confirmation") continue;
            Size(page.title, 30);
            // Compact dialogs measure inside their own frame, not the full-screen backdrop.
            var adaptive = page.GetComponent<UiAdaptivePage>();
            if (adaptive != null)
                adaptive.adaptiveHeader = adaptive.adaptiveBody = adaptive.adaptiveActions = null;
            Region(page, (RectTransform)page.title.transform.parent, new Rect(.07f, .75f, .86f, .20f), new Rect(.07f, .75f, .86f, .20f));
            Region(page, page.content, new Rect(.07f, .23f, .86f, .50f), new Rect(.07f, .23f, .86f, .50f));
            if (page.primary != null)
                Region(page, (RectTransform)page.primary.transform.parent, new Rect(.07f, .04f, .86f, .16f), new Rect(.07f, .04f, .86f, .16f));
            if (page.primary != null)
                Region(page, (RectTransform)page.primary.transform, page.name == "Notice" ? new Rect(.30f, 0, .40f, 1) : new Rect(.54f, 0, .44f, 1),
                    page.name == "Notice" ? new Rect(.30f, 0, .40f, 1) : new Rect(.54f, 0, .44f, 1));
            if (page.back != null)
                Region(page, (RectTransform)page.back.transform, new Rect(.02f, 0, .44f, 1), new Rect(.02f, 0, .44f, 1));
            Region(page, page.title.rectTransform, new Rect(.04f, .04f, .92f, .92f), new Rect(.04f, .04f, .92f, .92f));
            foreach (var button in new[] { page.primary, page.back })
            {
                if (button == null) continue;
                var label = button.GetComponentInChildren<TMP_Text>(true);
                Size(label, 22);
                PageRegionRemove(page, label.rectTransform);
                UiFactory.Stretch(label.rectTransform);
                label.rectTransform.offsetMin = new Vector2(12, 2);
                label.rectTransform.offsetMax = new Vector2(-12, -2);
            }
        }
    }
    /// <summary>The lesson painting must sit inside its decorative border, not across it.</summary>
    /// <summary>UI masks clip to a rectangle, so the corner radius is baked into the bitmap.</summary>
    private static Sprite RoundedCopy(Sprite source, float radiusFraction = .085f)
    {
        if (source == null) return null;
        string sourcePath = AssetDatabase.GetAssetPath(source);
        if (string.IsNullOrEmpty(sourcePath)) return source;
        // Already a baked copy: never round again or the suffix and the radius would accumulate.
        if (sourcePath.Contains("/derived/rounded/")) return source;
        string path = Root + "derived/rounded/" + Path.GetFileNameWithoutExtension(sourcePath) + "-round.png";
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        if (!File.Exists(path))
        {
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            texture.LoadImage(File.ReadAllBytes(sourcePath));
            int w = texture.width, h = texture.height;
            var pixels = texture.GetPixels();
            float radius = Mathf.Min(w, h) * radiusFraction;
            float halfW = w / 2f - 1f, halfH = h / 2f - 1f;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float qx = Mathf.Abs(x + .5f - w / 2f) - (halfW - radius);
                    float qy = Mathf.Abs(y + .5f - h / 2f) - (halfH - radius);
                    float distance = Mathf.Min(Mathf.Max(qx, qy), 0f)
                        + Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f)) - radius;
                    var color = pixels[y * w + x];
                    color.a *= Mathf.Clamp01(.5f - distance);
                    pixels[y * w + x] = color;
                }
            var rounded = new Texture2D(w, h, TextureFormat.RGBA32, false);
            rounded.SetPixels(pixels); rounded.Apply();
            File.WriteAllBytes(path, rounded.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture); UnityEngine.Object.DestroyImmediate(rounded);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer != null && (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single))
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = source.pixelsPerUnit;
            importer.alphaIsTransparency = true; importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path) ?? source;
    }

    private static void LessonPlates(GameObject root)
    {
        foreach (var guidance in root.GetComponentsInChildren<NightBriefingPresenter>(true))
        {
            guidance.lessonPlates = guidance.lessonPlates.Select(sprite => RoundedCopy(sprite)).ToArray();
            guidance.objectivePlates = guidance.objectivePlates.Select(sprite => RoundedCopy(sprite)).ToArray();
            guidance.gameArt = guidance.gameArt.Select(sprite => RoundedCopy(sprite)).ToArray();
            var plate = guidance.lessonIllustration;
            if (plate == null) continue;
            // Composition owns the frame and mask; never replace the stencil with button paper.
            foreach (var fitter in plate.GetComponents<AspectRatioFitter>())
                UnityEngine.Object.DestroyImmediate(fitter);
            plate.preserveAspect = true;
            // Lesson plates are assigned at runtime, so the rounded copy is what ships.
        }
    }

    /// <summary>Persisted leaderboard geometry: title on the ledger, horizontal night tabs, Refresh inside.</summary>
    private static void FixLeaderboard(GameObject root)
    {
        var page = root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "LeaderboardPanel");
        if (page == null) return;
        var adaptive = page.GetComponent<UiAdaptivePage>();
        if (adaptive == null) return;
        adaptive.Normalize();
        void Set(RectTransform rect, Rect box)
        {
            if (rect == null) return;
            var value = new Vector4(box.x, box.y, box.width, box.height);
            // The short-landscape layout is a separate array; a rect must carry the same box in both.
            adaptive.regions = Assign(adaptive.regions, rect, value);
            adaptive.shortLandscape = Assign(adaptive.shortLandscape, rect, value);
            // The page bakes anchors at composition time; runtime keeps the serialized anchors.
            rect.anchorMin = new Vector2(box.x, box.y);
            rect.anchorMax = new Vector2(box.x + box.width, box.y + box.height);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            if (!UnityEditor.PrefabUtility.IsPartOfPrefabAsset(rect.gameObject))
                UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(rect);
        }
        // Compose pins the header band to the top; only x/width separate it from the section tabs.
        // Match the Records masthead so the title ink ends before the tab strip.
        Set(page.GetComponentsInChildren<RectTransform>(true).FirstOrDefault(t => t.name == "Header"),
            new Rect(.03f, .78f, .24f, .20f));
        var tabs = page.GetComponentsInChildren<RectTransform>(true).FirstOrDefault(t => t.name == "NightTabs");
        if (tabs != null)
        {
            Set(tabs, new Rect(0, .82f, 1, .16f));
            var buttons = tabs.GetComponentsInChildren<Button>(true);
            for (int i = 0; i < buttons.Length && i < 3; i++)
                Set((RectTransform)buttons[i].transform, new Rect(i / 3f + .01f, 0, .31f, 1));
        }
        Set(page.GetComponentsInChildren<RectTransform>(true).FirstOrDefault(t => t.name == "RankingRegion"),
            new Rect(0, 0, 1, .80f));
        Set(page.GetComponentsInChildren<RectTransform>(true).FirstOrDefault(t => t.name == "RefreshButton"),
            new Rect(.68f, .015f, .30f, .10f));
        // Scenes hold MetaViews as a prefab instance: record the override or the values are discarded.
        if (!UnityEditor.PrefabUtility.IsPartOfPrefabAsset(page.gameObject))
            UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(adaptive);
        // Restore the authored account boxes taken from the committed prefab; a short-layout pass
        // rewrote the arrays in place, so both layouts are written explicitly.
        void Restore(RectTransform rect, Vector4 normal, Vector4 large, Vector4 shortLarge)
        {
            if (rect == null) return;
            UiAdaptivePage.Region[] Apply(UiAdaptivePage.Region[] source, Vector4 wide)
            {
                if (source == null) source = new UiAdaptivePage.Region[0];
                var list = source.ToList();
                int index = list.FindIndex(region => region.rect == rect);
                if (index < 0) list.Add(new UiAdaptivePage.Region { rect = rect, normal = normal, large = wide });
                else
                {
                    var region = list[index];
                    region.normal = normal; region.large = wide;
                    list[index] = region;
                }
                return list.ToArray();
            }
            adaptive.regions = Apply(adaptive.regions, large);
            adaptive.shortLandscape = Apply(adaptive.shortLandscape, shortLarge);
            rect.anchorMin = new Vector2(normal.x, normal.y);
            rect.anchorMax = new Vector2(normal.x + normal.z, normal.y + normal.w);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            if (!UnityEditor.PrefabUtility.IsPartOfPrefabAsset(rect.gameObject))
                UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(rect);
            if (!UnityEditor.PrefabUtility.IsPartOfPrefabAsset(page.gameObject))
                UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(adaptive);
        }
        Restore(page.GetComponentsInChildren<RectTransform>(true).FirstOrDefault(t => t.name == "GuestExplanation"),
            new Vector4(.02f, .49f, .96f, .43f), new Vector4(.02f, .45f, .96f, .55f), new Vector4(.02f, .45f, .96f, .55f));
        Restore(page.GetComponentsInChildren<RectTransform>(true).FirstOrDefault(t => t.name == "NicknameInput"),
            new Vector4(.02f, .1f, .53f, .36f), new Vector4(.02f, .1f, .53f, .36f), new Vector4(0, .045f, .565f, .395f));
        Restore(page.GetComponentsInChildren<RectTransform>(true).FirstOrDefault(t => t.name == "RegisterButton"),
            new Vector4(.6f, .1f, .38f, .36f), new Vector4(.6f, .1f, .38f, .36f), new Vector4(.58f, .045f, .42f, .395f));
        // The guest tab keeps its authored copy alignment; only the primary action changes language.
        var registerSlip = page.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "ActionSlip" && t.parent != null && t.parent.name == "RegisterButton");
        if (registerSlip != null)
        {
            var slip = registerSlip.GetComponent<Image>();
            if (slip != null) slip.sprite = Art("assets/ui/controls/primary/normal.png");
        }
        var field = page.GetComponentsInChildren<TMP_InputField>(true).FirstOrDefault(f => f.name == "NicknameInput");
        if (field != null && field.textComponent != null)
        {
            field.textComponent.margin = new Vector4(18, 8, 18, 8);
            field.textComponent.rectTransform.offsetMin = new Vector2(12, 4);
            field.textComponent.rectTransform.offsetMax = new Vector2(-12, -4);
        }
    }

    /// <summary>Pause actions are four fixed slots; a layout group must not stretch rows into each other.</summary>
    private static void FixPause(GameObject root)
    {
        foreach (var page in root.GetComponentsInChildren<Transform>(true).Where(t => t.name == "Pause"))
        {
            var actions = page.GetComponentsInChildren<RectTransform>(true).FirstOrDefault(t => t.name == "Actions");
            if (actions == null) continue;
            foreach (var layout in actions.GetComponents<LayoutGroup>()) UnityEngine.Object.DestroyImmediate(layout);
            var slots = new Dictionary<string, Rect>
            {
                { "Help", new Rect(.04f, .52f, .44f, .48f) },
                { "Settings", new Rect(.52f, .52f, .44f, .48f) },
                { "Retry", new Rect(.04f, 0f, .44f, .48f) },
                { "Back", new Rect(.52f, 0f, .44f, .48f) },
            };
            var owned = new List<RectTransform>();
            foreach (var pair in slots)
            {
                var button = actions.Find(pair.Key) as RectTransform;
                if (button == null) continue;
                owned.Add(button);
                var box = pair.Value;
                button.anchorMin = new Vector2(box.x, box.y);
                button.anchorMax = new Vector2(box.x + box.width, box.y + box.height);
                button.offsetMin = button.offsetMax = Vector2.zero;
                if (!UnityEditor.PrefabUtility.IsPartOfPrefabAsset(button.gameObject))
                    UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(button);
            }
            // The adaptive page must not re-place the fixed pause slots from stale regions.
            var adaptive = page.GetComponent<UiAdaptivePage>();
            if (adaptive != null && owned.Count > 0)
            {
                adaptive.actionsBottomInset = .06f;
                adaptive.regions = adaptive.regions.Where(region => region.rect == null || !owned.Contains(region.rect)).ToArray();
                adaptive.shortLandscape = adaptive.shortLandscape.Where(region => region.rect == null || !owned.Contains(region.rect)).ToArray();
                if (!UnityEditor.PrefabUtility.IsPartOfPrefabAsset(page.gameObject))
                    UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(adaptive);
            }
        }
    }

    /// <summary>Rewrite one page region in place, keeping keyboard flags, and append it when absent.</summary>
    private static UiAdaptivePage.Region[] Assign(UiAdaptivePage.Region[] source, RectTransform rect, Vector4 value)
    {
        if (source == null) source = new UiAdaptivePage.Region[0];
        var list = source.ToList();
        int index = list.FindIndex(region => region.rect == rect);
        if (index < 0) list.Add(new UiAdaptivePage.Region { rect = rect, normal = value, large = value });
        else
        {
            var region = list[index];
            region.normal = value;
            region.large = value;
            list[index] = region;
        }
        return list.ToArray();
    }

    private static void Spot(GameObject go, string path)
    {
        var image = go.GetComponent<Image>(); if (image == null) return;
        image.sprite = Art(path); image.color = Color.white; image.preserveAspect = true;
    }
    private static void Home(MetaMenuView view)
    {
        var caption = view.play.GetComponentInChildren<TMP_Text>(true);
        caption.fontSize = 36;
        var captionMetrics = caption.GetComponent<UiText>();
        captionMetrics.baseSize = 36; captionMetrics.enlargedBaseSize = 28;
        Region(view.home, (RectTransform)view.play.transform, new Rect(.08f, .47f, .35f, .15f), new Rect(.075f, .52f, .52f, .18f));
        view.choose.gameObject.SetActive(false);
        var adaptive = view.home.GetComponent<UiAdaptivePage>();
        if (adaptive != null)
        {
            adaptive.normalOnly = adaptive.normalOnly.Where(g => g != view.choose.gameObject).ToArray();
            adaptive.largeOnly = adaptive.largeOnly.Where(g => g != view.choose.gameObject).ToArray();
        }
        var title = view.home.GetComponentsInChildren<Image>(true).FirstOrDefault(i => i.name == "IllustratedTitle");
        if (title != null)
        {
            title.enabled = false;
            var child = title.transform.Find("LiveTitle");
            var text = child != null ? child.GetComponent<TMP_Text>() : UiFactory.Text(title.transform, "LiveTitle", "", 68, true);
            UiFactory.Stretch(text.rectTransform);
            text.text = "WAY OVER\nBEDTIME"; text.font = UiTheme.Production.headingFont;
            text.fontSharedMaterial = text.font.material; text.fontSize = 68; text.color = UiTheme.Production.paper;
            text.alignment = TextAlignmentOptions.Center; text.raycastTarget = false;
            var metrics = text.GetComponent<UiText>();
            metrics.baseSize = 68; metrics.enlargedBaseSize = 44; metrics.menuText = false;
        }
        foreach (var item in view.home.GetComponentsInChildren<Transform>(true))
            if (item.name.StartsWith("HomeTally", StringComparison.Ordinal)) item.gameObject.SetActive(false);
    }
    private static void Briefing(NightBriefingView view)
    {
        var page = view.GetComponent<UiPageView>(); if (page == null) return;
        page.secondary.transform.SetParent(page.primary.transform.parent, false);
        Region(page, (RectTransform)page.back.transform, new Rect(0, .04f, .18f, .92f), new Rect(0, 0, .18f, 1));
        Region(page, (RectTransform)page.secondary.transform, new Rect(.205f, .04f, .18f, .92f), new Rect(.19f, 0, .18f, 1));
        Region(page, page.status.rectTransform, new Rect(.29f, .10f, .36f, .13f), new Rect(.29f, .10f, .40f, .13f));
        var footer = page.secondary.GetComponentInParent<GridLayoutGroup>();
        if (footer != null) { footer.constraintCount = 4; footer.cellSize = new Vector2(240, 88); }
        var layout = view.GetComponent<UiAdaptivePage>();
        if (layout != null)
        {
            layout.footerColumns = 4;
            // Compose pins the action band to the page bottom; the folio bevel needs a small inset.
            layout.actionsBottomInset = .025f;
        }
    }
    private static void Dress(Button button)
    {
        var image = button.GetComponentsInChildren<Image>(true).FirstOrDefault(i => i.sprite != null &&
            (i.sprite.name == "normal" || i.sprite.name == "UiPrimary" || i.sprite.name == "UiSecondary"));
        if (image == null) return;
        string path = AssetDatabase.GetAssetPath(image.sprite);
        bool primary = path.Contains("/primary/"); bool secondary = path.Contains("/secondary/");
        if (!primary && !secondary) return;
        string family = primary ? "primary" : "secondary";
        image.color = Color.white;
        var oldMotion = button.GetComponent<UiMotion>(); if (oldMotion != null) Object.DestroyImmediate(oldMotion);
        var states = button.GetComponent<PaintedControlStates>() ?? button.gameObject.AddComponent<PaintedControlStates>();
        states.control = button; states.artwork = image;
        states.normal = Art("assets/ui/controls/" + family + "/normal.png");
        states.pressed = Art("assets/ui/controls/" + family + "/pressed.png");
        states.focused = Art("assets/ui/controls/" + family + "/focused.png");
        states.disabled = Art("assets/ui/controls/" + family + "/disabled.png");
        foreach (var label in button.GetComponentsInChildren<TMP_Text>(true)) label.color = primary ? UiTheme.Production.ink : UiTheme.Production.paper;
    }
    private static void Results(RunResultPresenter result)
    {
        string[] outcomes = { "results/fight-win", "results/jump-win", "results/lane-win", "jumpscares/mother-pillow-jumpscare", "jumpscares/father-pillow-jumpscare", "jumpscares/shadow-pillow-jumpscare", "results/jump-miss", "results/lane-miss" };
        result.resultPlates = outcomes.Select(p => Art("assets/complete-edition/threats-results/" + p + "-landscape-safe.png")).ToArray();
        var existing = result.view.transform.Find("PaintedResultV2");
        var background = existing != null ? existing.GetComponent<Image>() : UiFactory.Fill(result.view.transform, "PaintedResultV2", Color.white);
        UiFactory.Stretch(background.rectTransform); background.sprite = result.resultPlates[0];
        background.preserveAspect = false; background.type = Image.Type.Simple;
        var plate = background.GetComponent<UiRoomBackdrop>() ?? background.gameObject.AddComponent<UiRoomBackdrop>();
        plate.focalPoint = new Vector2(.5f, .5f);
        background.transform.SetSiblingIndex(2); result.sceneArtwork = background;
        for (int i = 0; i < result.variants.Length; i++)
        {
            foreach (var image in result.variants[i].GetComponentsInChildren<Image>(true)) image.enabled = false;
        }
        if (result.dawnArtwork != null) foreach (var image in result.dawnArtwork.GetComponentsInChildren<Image>(true)) image.enabled = false;
        var page = result.view;
        var header = page.title.transform.parent;
        Region(page, (RectTransform)header, new Rect(.61f, .71f, .32f, .21f), new Rect(.05f, .66f, .66f, .30f));
        Region(page, page.title.rectTransform, new Rect(0, .06f, 1, .66f), new Rect(0, .06f, 1, .66f));
        Size(page.title, 44);
        Region(page, page.content, new Rect(.61f, .28f, .32f, .41f), new Rect(.05f, .25f, .66f, .41f));
        if (result.scorePaper != null) Region(page, (RectTransform)result.scorePaper.transform, new Rect(.575f, .235f, .39f, .72f), new Rect(.015f, .21f, .75f, .78f));
        var backing = page.transform.Find("ResultFooterV2");
        var footer = backing != null ? backing.GetComponent<Image>() : UiFactory.Fill(page.transform, "ResultFooterV2", new Color(.12f, .10f, .18f, .96f));
        Box(footer.rectTransform, new Rect(0, 0, 1, .205f));
        footer.transform.SetSiblingIndex(background.transform.GetSiblingIndex()+1);
        var adaptive = page.GetComponent<UiAdaptivePage>();
        if (adaptive != null)
        {
            adaptive.useTextScaleOnly = true;
            adaptive.shortLandscape = Array.Empty<UiAdaptivePage.Region>();
            // Result content has its own reading plate; generic full-page reflow would move it over the artwork.
            adaptive.adaptiveHeader = adaptive.adaptiveBody = adaptive.adaptiveActions = null;
        }
        // The kicker used to sit on the card's inner rule; keep the night label inside the header band.
        if (page.kicker != null && adaptive != null)
        {
            var kickerRect = (RectTransform)page.kicker.transform;
            Size(page.kicker, 20);
            var box = new Vector4(0, .75f, .95f, .24f);
            var regions = adaptive.regions.Where(region => region.rect != kickerRect).ToList();
            regions.Add(new UiAdaptivePage.Region { rect = kickerRect, normal = box, large = box });
            adaptive.regions = regions.ToArray();
            kickerRect.anchorMin = new Vector2(box.x, box.y);
            kickerRect.anchorMax = new Vector2(box.x + box.z, box.y + box.w);
            kickerRect.offsetMin = kickerRect.offsetMax = Vector2.zero;
            if (!UnityEditor.PrefabUtility.IsPartOfPrefabAsset(page.gameObject))
            {
                UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(kickerRect);
                UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(adaptive);
            }
        }
        // Reading backing remains visible for victories as well as defeats.
        if (result.scorePaper != null) result.scorePaper.GetComponent<Image>().color = new Color(.58f, .52f, .66f, .96f);
        var rule = page.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "HandRuledHeader");
        if (rule != null)
        {
            rule.gameObject.SetActive(false);
            if (adaptive != null) adaptive.normalOnly = adaptive.normalOnly.Where(g => g != rule.gameObject).ToArray();
        }
    }

    private static void Region(UiPageView page, RectTransform rect, Rect normal, Rect large)
    {
        var adaptive = page.GetComponent<UiAdaptivePage>();
        if (adaptive == null) { Box(rect, normal); return; }
        var regions = adaptive.regions.ToList();
        regions.RemoveAll(r => r.rect == rect);
        regions.Add(new UiAdaptivePage.Region { rect = rect,
            normal = new Vector4(normal.x, normal.y, normal.width, normal.height),
            large = new Vector4(large.x, large.y, large.width, large.height) });
        adaptive.regions = regions.ToArray();
        adaptive.shortLandscape = adaptive.shortLandscape.Where(r => r.rect != rect).ToArray();
        Box(rect, normal);
    }

    private static void Atlases()
    {
        string folder = Root + "Atlases"; Directory.CreateDirectory(folder); AssetDatabase.Refresh();
        AssetDatabase.DeleteAsset(folder + "/RoomAndPages.spriteatlas");
        var groups = used.GroupBy(p => p.Contains("/fight/") || p.Contains("/rabbit-") || p.Contains("/panda-fight") ? "Fight"
            : p.Contains("/jump/") || p.Contains("/jump-world/") || p.Contains("/panda-side") || p.Contains("/profile-jump") || p.Contains("/landing-transition") ? "Jump"
            : p.Contains("/lane/") || p.Contains("/panda-rear") || p.Contains("/panda-bank") ? "Lane"
            : p.Contains("/phone/") || p.Contains("phone-idle") ? "Phone" : p.Contains("/ui/") || p.Contains("/Ui") || p.Contains("/controls/") || p.Contains("/icons/") ? "Interface"
            : p.Contains("/threats-results/results/") ? "Results" : p.Contains("/threats-results/jumpscares/") ? "Scares" : p.Contains("/threats-results/poses/") ? "Threats"
            : p.EndsWith("/Home.png") || p.EndsWith("/Journal.png") || p.EndsWith("/Dawn.png") || p.Contains("/tutorial/") || p.Contains("/gameplay-vignettes/") ? "MenuIllustrations" : "Bedroom");
        foreach (var group in groups)
        {
            string path = folder + "/" + group.Key + ".spriteatlas";
            var atlas = AssetDatabase.LoadAssetAtPath<SpriteAtlas>(path);
            if (atlas == null) { atlas = new SpriteAtlas(); AssetDatabase.CreateAsset(atlas, path); }
            atlas.Remove(atlas.GetPackables());
            atlas.Add(group.OrderBy(p => p).Select(p => AssetDatabase.LoadAssetAtPath<Sprite>(p)).Cast<Object>().ToArray());
            var pack = atlas.GetPackingSettings(); pack.enableRotation = false; pack.enableTightPacking = false; pack.padding = 4; atlas.SetPackingSettings(pack);
            var texture = atlas.GetTextureSettings(); texture.readable = false; texture.generateMipMaps = false; atlas.SetTextureSettings(texture);
            var android = atlas.GetPlatformSettings("Android"); android.name = "Android"; android.overridden = true; android.maxTextureSize = 2048;
            android.format = group.Key == "Interface" ? TextureImporterFormat.ASTC_4x4 : TextureImporterFormat.ASTC_6x6;
            atlas.SetPlatformSettings(android); EditorUtility.SetDirty(atlas);
        }
    }
    private static void WriteIntegrationMap()
    {
        string[] names = { "TitleScene", "GameScene", "Night2Scene", "Night3Scene", "WinScene", "DeathScene" };
        var dependencies = names.ToDictionary(name => name, name => new HashSet<string>(AssetDatabase.GetDependencies("Assets/Scenes/" + name + ".unity", true)));
        var report = new IntegrationMap
        {
            selection = "artwork/visual-polish-v2/manifests/minigame-polish.json", importedPngs = catalog.entries.Length,
            bindings = catalog.entries.Where(e => used.Contains(e.runtime)).OrderBy(e => e.source).Select(e => new Binding
            {
                source = e.source, runtime = e.runtime, sha256 = e.sha256,
                consumerScenes = names.Where(name => dependencies[name].Contains(e.runtime)).ToArray()
            }).ToArray()
        };
        string path = Path.GetFullPath(Path.Combine(Application.dataPath, "../../docs/visual-polish-v2/integration-map.json"));
        File.WriteAllText(path, JsonUtility.ToJson(report, true) + "\n");
    }
    private static T Ensure<T>(GameObject go) where T : Component
    {
        var component = go.GetComponent<T>();
        return component != null ? component : go.AddComponent<T>();
    }
    private static void Set(Object target, string field, Object value)
    { var data = new SerializedObject(target); data.FindProperty(field).objectReferenceValue = value; data.ApplyModifiedPropertiesWithoutUndo(); }
    private static void Vector(Object target, string field, Vector3 value)
    { var data = new SerializedObject(target); data.FindProperty(field).vector3Value = value; data.ApplyModifiedPropertiesWithoutUndo(); }
    private static void Box(RectTransform rect, Rect area)
    { rect.anchorMin = area.min; rect.anchorMax = area.max; rect.offsetMin = rect.offsetMax = Vector2.zero; }
}
