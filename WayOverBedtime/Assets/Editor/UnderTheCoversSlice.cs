using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class UnderTheCoversSlice
{
    private const string Art = "Assets/Artwork/UnderTheCovers/";
    private const string Views = "Assets/UI/Resources/UI/";
    private static readonly Color Cream = new Color32(244, 233, 210, 255);
    private static readonly Color Ink = new Color32(34, 29, 28, 255);

    [MenuItem("Tools/Way Over Bedtime/Under the Covers/Author Home and Settings")]
    public static void Author()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode before authoring.");
        UnderTheCoversFonts.Prepare();
        AssetDatabase.Refresh();
        foreach (var name in new[] { "HomeBedroom", "SettingsBedroom", "SettingsBlanket", "TornFolio",
            "CroppedWordmark", "HomePlaySlip", "HomeNightsSlip", "PressedSlip", "WindowRake",
            "RecordsMark", "LeaderboardMark", "SettingsMark", "HelpMark", "SoundMark", "HomeTallyLeft",
            "HomeTallyRight", "HomeTallyLower", "ReturnMark", "FolioTabPaper", "FolioTabCharcoal",
            "FolioThumb", "TabRule", "MusicMark", "EffectsMark", "RadioWaves", "StitchedRail",
            "StitchedFill", "CheckboxFrame", "CheckboxCheck" }) ImportSprite(name);
        PrepareTheme();
        AuthorPrefab(Views + "MetaViews.prefab");
        AuthorPrefab(Views + "GameplayMetaViews.prefab");
        AssetDatabase.SaveAssets();
    }

    private static void AuthorPrefab(string path)
    {
        var root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            var view = root.GetComponent<MetaMenuView>();
            bool changed = false;
            if (view.home != null && view.home.GetComponent<PaperPage>() == null)
            {
                AuthorHome(view);
                changed = true;
            }
            if (view.settings.GetComponent<PaperPage>() == null)
            {
                AuthorSettings(view);
                changed = true;
            }
            if (changed) PrefabUtility.SaveAsPrefabAsset(root, path);
            if (Polish(view)) PrefabUtility.SaveAsPrefabAsset(root, path);
            CheckArtwork(view.home);
            CheckArtwork(view.settings);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    private static void PrepareTheme()
    {
        const string path = Views + "UnderTheCoversTheme.asset";
        if (AssetDatabase.LoadAssetAtPath<UiTheme>(path) != null) return;
        var theme = ScriptableObject.CreateInstance<UiTheme>();
        theme.headingFont = SliceFont("BedroomPencil-Regular");
        theme.bodyFont = SliceFont("AtkinsonHyperlegibleNext-Regular");
        theme.semiboldFont = SliceFont("AtkinsonHyperlegibleNext-SemiBold");
        theme.panelSlice = Sprite("TornFolio");
        theme.night = new Color32(21,27,35,255);
        theme.charcoal = new Color32(37,45,57,255);
        theme.raised = new Color32(50,57,72,255);
        theme.paper = Cream;
        theme.agedPaper = new Color32(201,189,171,255);
        theme.lamplight = new Color32(167,187,203,255);
        theme.border = new Color32(114,131,145,255);
        theme.dawn = new Color32(167,188,153,255);
        theme.error = new Color32(222,162,145,255);
        theme.ink = Ink;
        AssetDatabase.CreateAsset(theme,path);
    }

    private static TMP_FontAsset SliceFont(string name) =>
        AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/UI/Fonts/" + name + " SDF.asset");

    private static bool Polish(MetaMenuView view)
    {
        if (view.settings.TryGetComponent<CanvasGroup>(out _)) return false;
        var pages = new[] { view.home, view.settings };
        foreach (var page in pages)
        {
            if (page == null) continue;
            var group = page.gameObject.AddComponent<CanvasGroup>();
            var frame = (RectTransform)page.transform.Find("ScreenFrame");
            var light = page.transform.Find("Moonlight");
            page.GetComponent<PaperPage>().Configure(frame.GetComponent<CanvasGroup>(),
                light != null ? light.GetComponent<CanvasGroup>() : null, group);
            // The full-bleed image normally covers this backing, including on the first rendered frame.
            page.GetComponent<Image>().color = UiTheme.Production.night;
            var room = page.transform.Find("UnderTheCoversArtwork");
            if (light == null) continue;
            light.GetComponent<Image>().sprite = Sprite("WindowRake");
            var fitter = light.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = room.GetComponent<AspectRatioFitter>().aspectRatio;
        }
        var settings = view.settings;
        var blanket = (RectTransform)settings.transform.Find("ForegroundBlanket");
        // The foreground stays behind the paper's reading surface. The folio ends below the last row.
        blanket.SetSiblingIndex(1);
        Box((RectTransform)settings.transform.Find("SettingsFolio"), new Rect(.145f,.024f,.724f,.822f));
        if (view.home != null)
        {
            var page = view.home;
            var frame = page.transform.Find("ScreenFrame");
            Move(page, Find<Image>(page,"IllustratedTitle").rectTransform, frame,
                new Rect(.068f,.028f,.388f,.341f), new Rect(.052f,.025f,.38f,.277f));
            Move(page, (RectTransform)view.play.transform, frame,
                new Rect(.087f,.353f,.324f,.128f), new Rect(.077f,.305f,.50f,.148f));
            Move(page, (RectTransform)view.choose.transform, frame,
                new Rect(.111f,.496f,.276f,.108f), new Rect(.092f,.455f,.44f,.126f));
            foreach (var button in new[] {view.recordsAction,view.leaderboardAction,view.settingsAction,view.helpAction})
                Box(button.GetComponentInChildren<TMP_Text>(true).rectTransform,new Rect(.32f,0,.68f,1));
        }
        return true;
    }

    private static void CheckArtwork(UiPageView page)
    {
        if (page == null) return;
        foreach (var name in new[] { "UnderTheCoversArtwork", page.name == "Home" ? "IllustratedTitle" : "SettingsFolio" })
        {
            var image = Find<Image>(page, name);
            if (image.sprite == null)
                throw new InvalidOperationException($"{page.name}/{name} has no sprite. Check the texture import and prefab binding.");
        }
    }

    internal static bool IsAuthored(UiPageView page) =>
        page != null && page.transform.Find("UnderTheCoversArtwork") != null;

    private static void AuthorHome(MetaMenuView view)
    {
        var page = view.home;
        var frame = Prepare(page, "HomeBedroom");
        var ambient = ArtImage(page.transform, "Moonlight", "WindowRake", new Rect(0, 0, 1, 1));
        ambient.transform.SetSiblingIndex(1);
        frame.SetAsLastSibling();
        page.gameObject.AddComponent<PaperPage>().Configure(frame.gameObject.AddComponent<CanvasGroup>(),
            ambient.gameObject.AddComponent<CanvasGroup>());
        var audio = Feedback(view);

        // The source is the original wordmark, with its empty canvas trimmed.
        var title = Find<Image>(page, "IllustratedTitle");
        title.sprite = Sprite("CroppedWordmark");
        title.preserveAspect = true;
        Move(page, title.rectTransform, frame, new Rect(.068f, .012f, .388f, .357f),
            new Rect(.052f, .012f, .38f, .29f));
        Decoration(frame, "HomeTallyLeft", new Rect(.022f, .181f, .059f, .151f));
        Decoration(frame, "HomeTallyRight", new Rect(.438f, .174f, .051f, .152f));
        Decoration(frame, "HomeTallyLower", new Rect(.906f, .820f, .072f, .124f));

        HomeAction(page, frame, view.play, audio, true, new Rect(.087f,.353f,.324f,.128f),
            new Rect(.077f,.305f,.635f,.148f));
        HomeAction(page, frame, view.choose, audio, false, new Rect(.111f,.496f,.276f,.108f),
            new Rect(.092f,.455f,.53f,.126f));

        var sound = Find<TMP_Text>(page, "SoundRequirement");
        Move(page, sound.rectTransform, frame, new Rect(.195f,.604f,.226f,.079f),
            new Rect(.170f,.572f,.48f,.116f));
        SetType(sound, false, 25, TextAlignmentOptions.MidlineLeft, 21);
        var soundIcon = Find<Image>(page, "AudioRequired");
        soundIcon.sprite = Sprite("SoundMark");
        soundIcon.color = Color.white;
        Move(page, soundIcon.rectTransform, frame, new Rect(.150f,.609f,.037f,.063f),
            new Rect(.106f,.589f,.047f,.066f));

        Button[] items = { view.recordsAction, view.leaderboardAction, view.settingsAction, view.helpAction };
        string[] marks = { "RecordsMark", "LeaderboardMark", "SettingsMark", "HelpMark" };
        float[] starts = { .111f, .315f, .559f, .774f };
        float[] widths = { .189f, .229f, .200f, .135f };
        for (int i = 0; i < items.Length; i++)
        {
            var button = items[i];
            Move(page, (RectTransform)button.transform, frame, new Rect(starts[i],.842f,widths[i],.112f),
                new Rect(.065f + i%2*.464f,.72f + i/2*.125f,.420f,.115f));
            var caption = Caption(button, true, 35, TextAlignmentOptions.MidlineLeft, 25);
            Box(caption.rectTransform, new Rect(.28f,0,.72f,1));
            Decoration(button.transform, marks[i], new Rect(.035f,.12f,.265f,.76f));
            Control(button, null, null, null, null, audio);
        }
    }

    private static void HomeAction(UiPageView page, RectTransform frame, Button button,
        AudioSource audio, bool primary, Rect normal, Rect large)
    {
        Move(page, (RectTransform)button.transform, frame, normal, large);
        var previous = button.transform.Find("PaperArtwork");
        if (previous != null) UnityEngine.Object.DestroyImmediate(previous.gameObject);
        var image = ArtImage(button.transform, "PaperArtwork", primary ? "HomePlaySlip" : "HomeNightsSlip",
            new Rect(0,0,1,1));
        image.transform.SetAsFirstSibling();
        var text = Caption(button, true, primary ? 65 : 50, TextAlignmentOptions.Center, primary ? 44 : 36);
        text.color = primary ? Ink : Cream;
        Box(text.rectTransform, new Rect(.05f, 0, .88f, 1));
        Control(button, image, primary ? Sprite("PressedSlip") : null, null, null, audio);
    }

    private static void AuthorSettings(MetaMenuView view)
    {
        var page = view.settings;
        var frame = Prepare(page, "SettingsBedroom");
        var folio = ArtImage(page.transform, "SettingsFolio", "TornFolio", new Rect(.145f,.024f,.724f,.90f));
        folio.transform.SetSiblingIndex(1);
        var blanket = ArtImage(page.transform, "ForegroundBlanket", "SettingsBlanket", new Rect(0,.602f,1,.398f));
        blanket.transform.SetSiblingIndex(2);
        Decoration(page.transform,"RadioWaves",new Rect(.116f,.370f,.050f,.124f));
        frame.SetAsLastSibling();
        page.gameObject.AddComponent<PaperPage>().Configure(frame.gameObject.AddComponent<CanvasGroup>(), null);
        var audio = view.home != null ? Feedback(view) : null;
        page.description.gameObject.SetActive(false);
        SetType(page.title, true, 76, TextAlignmentOptions.Center, 50);
        // Heading gets extra width at enlarged sizes without moving the tabs below the folio.
        Move(page, page.title.rectTransform, frame, new Rect(.25f,.084f,.50f,.12f),
            new Rect(.24f,.050f,.52f,.168f));

        var tabs = page.GetComponentInChildren<UiSectionTabs>(true);
        Move(page, (RectTransform)tabs.transform, frame, new Rect(.315f,.216f,.397f,.112f),
            new Rect(.245f,.219f,.517f,.122f));
        tabs.paperTabs = new PaperControl[tabs.buttons.Length];
        for (int i = 0; i < tabs.buttons.Length; i++)
        {
            var button = tabs.buttons[i];
            Box((RectTransform)button.transform, new Rect(i*.50f,0,.49f,1));
            if (tabs.indicators != null && i < tabs.indicators.Length)
                tabs.indicators[i].gameObject.SetActive(false);
            var back = ArtImage(button.transform,"CharcoalTab","FolioTabCharcoal",new Rect(0,0,1,1));
            back.transform.SetAsFirstSibling();
            var front = ArtImage(button.transform,"SelectedPaper","FolioTabPaper",new Rect(0,0,1,1));
            front.transform.SetSiblingIndex(1);
            front.color = new Color(1,1,1,i == 0 ? 1 : 0);
            var caption = Caption(button, true, 50, TextAlignmentOptions.Center, 31);
            caption.color = i == 0 ? Ink : Cream;
            tabs.paperTabs[i] = Control(button, back, null, front, caption, audio);
        }
        tabs.indicators = Array.Empty<Image>();
        var rule = ArtImage(frame,"PencilRule","TabRule",new Rect(.244f,.321f,.543f,.013f));
        Move(page,rule.rectTransform,frame,new Rect(.244f,.321f,.543f,.013f),
            new Rect(.244f,.335f,.543f,.013f));

        foreach (var section in tabs.sections)
            Move(page,(RectTransform)section.transform,frame,new Rect(0,0,1,1));
        SliderRow(page, tabs.sections[0].transform, view.music, view.musicValue, "MusicMark", .369f);
        SliderRow(page, tabs.sections[0].transform, view.effects, view.effectsValue, "EffectsMark", .568f);
        SliderRow(page, tabs.sections[1].transform, view.textScale, view.textScaleValue, null, .369f);
        CheckRow(page, tabs.sections[1].transform, view.reducedMotion, view.reducedMotionLabel, .559f, audio);
        CheckRow(page, tabs.sections[1].transform, view.reducedFlash, view.reducedFlashLabel, .691f, audio);

        Move(page,(RectTransform)page.back.transform,frame,new Rect(.027f,.878f,.245f,.092f));
        Decoration(page.back.transform,"ReturnMark",new Rect(.005f,.16f,.20f,.66f));
        var backText = Caption(page.back, true, 44, TextAlignmentOptions.MidlineLeft, 29);
        Box(backText.rectTransform, new Rect(.23f,0,.77f,1));
        Control(page.back, null, null, null, null, audio);
        Move(page,page.status.rectTransform,frame,new Rect(.29f,.77f,.45f,.085f));
        SetType(page.status,false,22,TextAlignmentOptions.Center);
        // Content-width and footer grids belong to legacy pages. This folio uses authored regions.
    }

    private static void SliderRow(UiPageView page, Transform section, Slider slider, TMP_Text value,
        string icon, float y)
    {
        var label = Find<TMP_Text>(page,value.name+"Caption");
        Move(page,label.rectTransform,section,new Rect(.302f,y,.335f,.078f),
            new Rect(.288f,y-.040f,.365f,.118f));
        Move(page,value.rectTransform,section,new Rect(.643f,y,.142f,.078f),
            new Rect(.655f,y-.040f,.148f,.118f));
        SetType(label,false,34,TextAlignmentOptions.MidlineLeft,25);
        SetType(value,false,34,TextAlignmentOptions.MidlineRight,23);
        if (icon != null) Decoration(section,icon,new Rect(.215f,y-.002f,.075f,.120f));
        Move(page,(RectTransform)slider.transform,section,new Rect(.307f,y+.069f,.478f,.092f));
        var track = slider.transform.Find("Track").GetComponent<Image>();
        track.sprite = Sprite("StitchedRail");
        track.color = Color.white;
        track.type = Image.Type.Simple;
        Box(track.rectTransform,new Rect(0,.13f,1,.74f));
        var fill = slider.fillRect.GetComponent<Image>();
        fill.sprite = Sprite("StitchedFill");
        fill.color = Color.white;
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillAmount = slider.normalizedValue;
        Box((RectTransform)fill.transform.parent,new Rect(0,.13f,1,.74f));
        fill.rectTransform.offsetMin = fill.rectTransform.offsetMax = Vector2.zero;

        var handle = slider.handleRect.GetComponent<Image>();
        handle.sprite = Sprite("FolioThumb");
        handle.color = Color.white;
        handle.preserveAspect = true;
        handle.rectTransform.sizeDelta = new Vector2(58,62);
        Control(slider,handle,null,null,null,null);
    }

    private static void CheckRow(UiPageView page, Transform section, Button button, TMP_Text value,
        float y, AudioSource audio)
    {
        Move(page,(RectTransform)button.transform,section,new Rect(.295f,y,.50f,.095f),
            new Rect(.255f,y-.006f,.555f,.126f));
        var caption = Find<TMP_Text>(button,"SettingCaption");
        SetType(caption,false,32,TextAlignmentOptions.MidlineLeft,22);
        SetType(value,false,29,TextAlignmentOptions.MidlineRight,22);
        Box(caption.rectTransform,new Rect(.015f,0,.65f,1));
        Box(value.rectTransform,new Rect(.68f,0,.15f,1));
        var frame = Decoration(button.transform,"CheckboxFrame",new Rect(.855f,.02f,.14f,.96f));
        var check = Decoration(button.transform,"CheckboxCheck",new Rect(.855f,.02f,.14f,.96f));
        check.color = new Color(1,1,1,0);
        Control(button,frame,null,check,null,audio);
    }

    private static RectTransform Prepare(UiPageView page, string room)
    {
        var previous = page.transform.Find("UnderTheCoversArtwork");
        if (previous != null) UnityEngine.Object.DestroyImmediate(previous.gameObject);
        previous = page.transform.Find("SettingsFolio");
        if (previous != null) UnityEngine.Object.DestroyImmediate(previous.gameObject);
        var background = ArtImage(page.transform,"UnderTheCoversArtwork",room,new Rect(0,0,1,1));
        background.transform.SetAsFirstSibling();
        var fitter = background.gameObject.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = 16f/9;
        page.GetComponent<Image>().color = Color.clear;
        var frame = (RectTransform)page.transform.Find("ScreenFrame");
        var width = frame.GetComponent<UiContentWidth>();
        if (width != null) UnityEngine.Object.DestroyImmediate(width);
        Box(frame,new Rect(0,0,1,1));
        var adaptive = page.GetComponent<UiAdaptivePage>();
        adaptive.regions = Array.Empty<UiAdaptivePage.Region>();
        adaptive.normalOnly = adaptive.largeOnly = Array.Empty<GameObject>();
        adaptive.width = null;
        adaptive.footer = null;
        adaptive.useTextScaleOnly = true;
        return frame;
    }

    private static AudioSource Feedback(MetaMenuView view)
    {
        var source = view.GetComponent<AudioSource>();
        if (source != null) return source;
        source = view.gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Art+"PaperTap.wav");
        return source;
    }

    internal static PaperControl Control(Selectable target, Image art, Sprite pressed, Image selection,
        TMP_Text tabCaption, AudioSource audio)
    {
        var old = target.transform.Find("PaperArtwork");
        if (old != null && (art == null || old != art.transform))
            UnityEngine.Object.DestroyImmediate(old.gameObject);
        foreach (var behaviour in target.GetComponents<MonoBehaviour>())
            if (behaviour is UiMotion || behaviour is UiButtonState)
                UnityEngine.Object.DestroyImmediate(behaviour);
        if (target is Button && target.targetGraphic is Image hit) hit.color = Color.clear;
        target.transition = Selectable.Transition.None;
        var pencil = ArtImage(target.transform,"FocusStroke","TabRule",new Rect(.10f,.86f,.80f,.09f));
        var group = pencil.gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0;
        group.blocksRaycasts = false;
        var control = target.gameObject.AddComponent<PaperControl>();
        control.Configure(target,art,group,pressed,selection,tabCaption,audio);
        return control;
    }

    private static TMP_Text Caption(Button button, bool display, float size, TextAlignmentOptions alignment, float enlarged = 0)
    {
        var caption = button.GetComponentInChildren<TMP_Text>(true);
        SetType(caption,display,size,alignment,enlarged);
        return caption;
    }

    internal static void SetType(TMP_Text label, bool display, float size, TextAlignmentOptions alignment, float enlarged = 0)
    {
        var font = display ? UiTheme.Production.headingFont : UiTheme.Production.bodyFont;
        label.font = font;
        label.fontSharedMaterial = font.material;
        label.color = Cream;
        label.fontStyle = FontStyles.Normal;
        label.fontSize = size;
        label.alignment = alignment;
        label.fontFeatures = new System.Collections.Generic.List<UnityEngine.TextCore.OTL_FeatureTag>
            { UnityEngine.TextCore.OTL_FeatureTag.kern };
        var responsive = label.GetComponent<UiText>();
        if (responsive != null)
        {
            responsive.baseSize = size;
            responsive.enlargedBaseSize = enlarged;
        }
    }

    private static T Find<T>(Component root, string name) where T : Component =>
        root.GetComponentsInChildren<T>(true).First(item => item.name == name);
    private static Image Decoration(Transform parent,string name,Rect bounds)
    {
        var image = ArtImage(parent,name,name,bounds);
        image.preserveAspect = true;
        return image;
    }
    internal static Image ArtImage(Transform parent,string name,string sprite,Rect bounds)
    {
        var image = new GameObject(name,typeof(RectTransform),typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent,false);
        image.sprite = Sprite(sprite);
        image.raycastTarget = false;
        Box(image.rectTransform,bounds);
        return image;
    }

    private static void Move(UiPageView page,RectTransform rect,Transform parent,Rect normal,Rect? large = null)
    {
        rect.SetParent(parent,false);
        Box(rect,normal);
        if (!large.HasValue) return;
        var layout = page.GetComponent<UiAdaptivePage>();
        var area = large.Value;
        int index = Array.FindIndex(layout.regions, item => item.rect == rect);
        if (index < 0)
        {
            index = layout.regions.Length;
            Array.Resize(ref layout.regions,index+1);
        }
        layout.regions[index] = new UiAdaptivePage.Region
        {
            rect = rect,
            normal = new Vector4(normal.x,1-normal.yMax,normal.width,normal.height),
            large = new Vector4(area.x,1-area.yMax,area.width,area.height)
        };
    }

    internal static void Box(RectTransform rect,Rect bounds)
    {
        rect.anchorMin = new Vector2(bounds.xMin,1-bounds.yMax);
        rect.anchorMax = new Vector2(bounds.xMax,1-bounds.yMin);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private static Sprite Sprite(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Art+name+".png");

    internal static void ImportSprite(string name)
    {
        string path = Art+name+".png";
        if (AssetImporter.GetAtPath(path) is not TextureImporter importer)
            throw new InvalidOperationException($"Missing production artwork: {path}");
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        if (importer.textureType == TextureImporterType.Sprite && settings.spriteMeshType == SpriteMeshType.FullRect)
            return;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.SaveAndReimport();
    }
}
