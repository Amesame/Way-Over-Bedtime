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
        replacements = ReplacementMap();
        foreach (string path in new[] { "MetaViews", "GameplayMetaViews", "Guidance", "NightBriefing", "ResultShell", "Confirmation", "PreparationPanel", "Notice", "WaitingNote", "SceneCurtain" })
            Edit(Views + path + ".prefab");
        Edit("Assets/Artwork/Prefabs/Pause.prefab");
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
            theme.panelSlice = Art("assets/ui/controls/panel/normal.png");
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
        try { ApplyUi(root); PrefabUtility.SaveAsPrefabAsset(root, path); }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }
    private static void ApplyUi(GameObject root)
    {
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
        foreach (var result in root.GetComponentsInChildren<RunResultPresenter>(true)) Results(result);
        foreach (var guidance in root.GetComponentsInChildren<NightBriefingPresenter>(true))
        {
            guidance.gameArt = new[] { "fight", "jump", "lane" }.Select(g => Art("assets/gameplay-vignettes/" + g + ".png")).ToArray();
            guidance.objectivePlates = guidance.gameArt;
            guidance.gestureArt = new[] { "swipe-up", "two-finger-hold", "flashlight-hold" }.Select(g => Art("assets/complete-edition/tutorial/" + g + ".png")).ToArray();
            guidance.lessonPlates = guidance.gestureArt;
            if (guidance.secondGesture != null) guidance.secondGesture.sprite = Art("assets/complete-edition/tutorial/swipe-down.png");
            if (guidance.gestureDemo != null) guidance.gestureDemo.enabled = false; // The new plates already show accurate contacts.
            if (guidance.playingMarks != null) foreach (var mark in guidance.playingMarks) mark.color = UiTheme.Production.lamplight;
        }
        foreach (var button in root.GetComponentsInChildren<Button>(true)) Dress(button);
        ReadableControls(root);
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
        if (view.practice == null)
        {
            view.practice = Object.Instantiate(page.secondary, page.primary.transform.parent);
            view.practice.name = "Practice";
        }
        view.practice.GetComponentInChildren<TMP_Text>(true).text = "Practice";
        page.secondary.transform.SetParent(page.primary.transform.parent, false);
        Region(page, (RectTransform)page.back.transform, new Rect(0, .04f, .18f, .92f), new Rect(0, 0, .18f, 1));
        Region(page, (RectTransform)page.secondary.transform, new Rect(.205f, .04f, .18f, .92f), new Rect(.19f, 0, .18f, 1));
        view.practice.transform.SetParent(page.primary.transform.parent, false);
        Region(page, (RectTransform)view.practice.transform, new Rect(.405f, .04f, .27f, .92f), new Rect(.38f, 0, .28f, 1));
        Region(page, page.status.rectTransform, new Rect(.29f, .10f, .36f, .13f), new Rect(.29f, .10f, .40f, .13f));
        view.practice.transform.SetSiblingIndex(2);
        var footer = page.secondary.GetComponentInParent<GridLayoutGroup>();
        if (footer != null) { footer.constraintCount = 4; footer.cellSize = new Vector2(240, 88); }
        var layout = view.GetComponent<UiAdaptivePage>(); if (layout != null) layout.footerColumns = 4;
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
        UiFactory.Stretch(background.rectTransform); background.sprite = result.resultPlates[0]; background.preserveAspect = true;
        background.transform.SetSiblingIndex(2); result.sceneArtwork = background;
        for (int i = 0; i < result.variants.Length; i++)
        {
            foreach (var image in result.variants[i].GetComponentsInChildren<Image>(true)) image.enabled = false;
        }
        if (result.dawnArtwork != null) foreach (var image in result.dawnArtwork.GetComponentsInChildren<Image>(true)) image.enabled = false;
        var page = result.view;
        var header = page.title.transform.parent;
        Region(page, (RectTransform)header, new Rect(.60f, .73f, .35f, .21f), new Rect(.05f, .69f, .66f, .30f));
        Region(page, page.content, new Rect(.60f, .25f, .34f, .47f), new Rect(.05f, .25f, .66f, .41f));
        if (result.scorePaper != null) Region(page, (RectTransform)result.scorePaper.transform, new Rect(.56f, .21f, .42f, .77f), new Rect(.015f, .21f, .75f, .78f));
        var backing = page.transform.Find("ResultFooterV2");
        var footer = backing != null ? backing.GetComponent<Image>() : UiFactory.Fill(page.transform, "ResultFooterV2", new Color(.12f, .10f, .18f, .96f));
        Box(footer.rectTransform, new Rect(0, 0, 1, .205f));
        footer.transform.SetSiblingIndex(background.transform.GetSiblingIndex()+1);
        var adaptive = page.GetComponent<UiAdaptivePage>();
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
