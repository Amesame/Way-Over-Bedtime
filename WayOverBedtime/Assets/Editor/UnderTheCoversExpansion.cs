using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Adopts the generated layout and existing presenter bindings without rerunning the scene generator.</summary>
public static class UnderTheCoversExpansion
{
    private const string Runtime = "Assets/UI/Resources/UI/";
    private const string Artwork = "Assets/Artwork/";

    [MenuItem("Tools/Way Over Bedtime/Under the Covers/Author remaining screens")]
    public static void Author()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode before authoring.");
        UnderTheCoversSlice.Author();
        foreach (var name in new[] {"JournalBedroom","DawnBedroom","TerminalBedroom","ChapterPhone","ChapterDoor","ChapterLight","ChapterPaper","MotherOutcome","FatherOutcome","ShadowOutcome"})
            UnderTheCoversSlice.ImportSprite(name);

        var theme = UiTheme.Production;
        theme.primaryPaper = Sprite("HomePlaySlip");
        theme.secondaryPaper = Sprite("HomeNightsSlip");
        theme.pencilRule = Sprite("TabRule");
        theme.transitionBackdrop = Sprite("TerminalBedroom");
        EditorUtility.SetDirty(theme);

        Edit(Runtime+"MetaViews.prefab", root =>
        {
            var views = root.GetComponent<MetaMenuView>();
            Chapters(views.chooseNight);
            Journal(views.records, "JournalBedroom", "NotebookFolio");
            Journal(views.leaderboard, "JournalBedroom", "LeaderboardLedger");
            views.emptyRankArtwork = Spot(views.leaderboard, "RankingsPage", "EmptyRankInk", "LeaderboardMark");
            views.emptySubmissionArtwork = Spot(views.leaderboard, "SubmissionsPage", "EmptySubmissionInk", "RecordsMark");
            views.emptyHistoryArtwork = Spot(views.records, "RecentHistory", "EmptyHistoryInk", "RecordsMark");
            var input = views.nickname.GetComponent<Image>();
            input.sprite = Sprite("HomeNightsSlip");
            input.color = Color.white;
            input.type = Image.Type.Simple;
        });
        Edit(Runtime+"Guidance.prefab", root => Journal(root.GetComponent<NightBriefingPresenter>().help, "SettingsBedroom", "GestureFolio"));
        Edit(Runtime+"NightBriefing.prefab", root => Journal(root.GetComponent<UiPageView>(), "JournalBedroom", "BriefingFolio"));
        Edit(Runtime+"Confirmation.prefab", root => Modal(root.GetComponent<UiPageView>()));
        Edit(Artwork+"Prefabs/Pause.prefab", root => Modal(root.GetComponent<UiPageView>()));
        Edit(Runtime+"PreparationPanel.prefab", root => Preparation(root));
        Edit(Runtime+"ResultShell.prefab", root => Result(root.GetComponent<RunResultPresenter>()));

        var scene = EditorSceneManager.GetActiveScene().path;
        foreach (var name in new[] {"GameScene","Night2Scene","Night3Scene"})
        {
            var current = EditorSceneManager.OpenScene("Assets/Scenes/"+name+".unity");
            var presenter = UnityEngine.Object.FindFirstObjectByType<NightBriefingPresenter>(FindObjectsInactive.Include);
            if (presenter != null && presenter.briefing != null)
            {
                presenter.gameArt = ChapterArt();
                EditorUtility.SetDirty(presenter);
            }
            var binder = UnityEngine.Object.FindFirstObjectByType<GameUiBinder>(FindObjectsInactive.Include);
            if (binder != null) DressButton(binder.pauseAction, false);
            var hud = UnityEngine.Object.FindFirstObjectByType<NightHudPresenter>(FindObjectsInactive.Include);
            if (hud != null)
            {
                if (hud.counter != null) FontOnly(hud.counter, UiTheme.Production.semiboldFont);
                if (hud.readiness != null) FontOnly(hud.readiness, UiTheme.Production.bodyFont);
            }
            var flashlight = UnityEngine.Object.FindFirstObjectByType<FlashlightButton>(FindObjectsInactive.Include);
            if (flashlight != null) DressButton(flashlight.GetComponent<Button>(), false);
            var defeat = UnityEngine.Object.FindFirstObjectByType<DefeatPresentation>(FindObjectsInactive.Include);
            if (defeat != null && defeat.heading != null) FontOnly(defeat.heading, UiTheme.Production.headingFont);
            EditorSceneManager.SaveScene(current);
        }
        if (!string.IsNullOrEmpty(scene)) EditorSceneManager.OpenScene(scene);
        AssetDatabase.SaveAssets();
    }

    private static void Chapters(UiPageView page)
    {
        bool first = page.GetComponent<PaperPage>() == null;
        if (first)
        {
            Room(page, "HomeBedroom");
            PageType(page);
            EdgeRule(page);
            BindPageMotion(page);
        }
        page.description.gameObject.SetActive(false);
        var layout = page.GetComponent<UiAdaptivePage>();
        layout.normalOnly = layout.normalOnly.Where(item => item != page.description.gameObject).ToArray();
        UnderTheCoversSlice.SetType(page.title,true,58,TextAlignmentOptions.Center,37);
        var chips = Descendant(page, "Chapters");
        var illustrations = ChapterArt();
        var cards = chips.Cast<Transform>().ToArray();
        for (int i=0; i<Math.Min(3,cards.Length); i++)
        {
            var card = cards[i];
            if (card.GetComponent<PaperChapter>() != null) continue;
            var existing = card.Find("ChapterStock");
            var stock = existing != null ? existing.GetComponent<Image>() :
                UnderTheCoversSlice.ArtImage(card, "ChapterStock", "TornFolio", new Rect(-.01f,-.05f,1.02f,1.13f));
            stock.transform.SetAsFirstSibling();
            var button = card.GetComponentInChildren<Button>(true);
            card.gameObject.AddComponent<PaperChapter>().Configure(stock,Sprite("ChapterPaper"),Sprite("TornFolio"),
                card.GetComponentsInChildren<TMP_Text>(true).Where(label => !label.transform.IsChildOf(button.transform)).ToArray());
            var art = Descendant(card, "MinigameArt").GetComponent<Image>();
            art.sprite = illustrations[i];
            art.preserveAspect = true;
            var title = Descendant(card, "ChapterTitle").GetComponent<TMP_Text>();
            FontOnly(title,UiTheme.Production.headingFont);
            title.GetComponent<UiText>().baseSize = 33;
        }
    }

    private static void Journal(UiPageView page, string room, string folio)
    {
        if (page.GetComponent<PaperPage>() == null)
        {
            Room(page,room);
            Layer(page.transform,folio,"TornFolio",new Rect(.055f,.055f,.89f,.835f),1);
            EdgeRule(page);
            PageType(page);
            BindPageMotion(page);
        }
        UnderTheCoversSlice.SetType(page.title,true,58,TextAlignmentOptions.Center,36);
        if (page.name == "RecordsPanel")
        {
            var campaign = Descendant(page, "CampaignOverview");
            for (int i=0; i<3; i++)
            {
                var entry = campaign.Find("CampaignNight"+i);
                if (entry == null) continue;
                var existing = entry.Find("ArchiveIllustration");
                if (existing != null)
                {
                    UnderTheCoversSlice.Box((RectTransform)existing,new Rect(.025f,.41f,.22f,.21f));
                    continue;
                }
                var art = Layer(entry,"ArchiveIllustration",new[]{"ChapterPhone","ChapterDoor","ChapterLight"}[i],
                    new Rect(.025f,.41f,.22f,.21f),0);
                art.preserveAspect = true;
                // Decorative thumbnails yield their area to the expanded single-entry reader.
                var adaptive = page.GetComponent<UiAdaptivePage>();
                if (adaptive != null) adaptive.normalOnly = adaptive.normalOnly.Append(art.gameObject).ToArray();
            }
            var awards = Descendant(page,"AchievementSection");
            if (awards.Find("BadgeStamp") == null)
                Layer(awards,"BadgeStamp","LeaderboardMark",new Rect(.435f,.16f,.13f,.25f),0).preserveAspect=true;
        }
    }

    private static void Modal(UiPageView page)
    {
        if (page.GetComponent<PaperPage>() != null) return;
        // Keep the current room and encounter behind Pause. The folio sits above the input-blocking scrim.
        Layer(page.transform,"ModalPaper","TornFolio",new Rect(.16f,.12f,.68f,.73f),0);
        PageType(page);
        BindPageMotion(page);
    }

    private static void Preparation(GameObject root)
    {
        foreach (var label in root.GetComponentsInChildren<TMP_Text>(true))
            FontOnly(label,UiTheme.Production.headingFont);
    }

    private static GameObject Spot(UiPageView page, string sectionName, string name, string mark)
    {
        var section = page.GetComponentsInChildren<RectTransform>(true).FirstOrDefault(r => r.name == sectionName);
        if (section == null) return null;
        var existing = section.Find(name);
        if (existing != null) return existing.gameObject;
        // Beyond the text column and behind list rows.
        var ink = Layer(section,name,mark,new Rect(.66f,.37f,.25f,.49f),0);
        ink.preserveAspect = true;
        ink.color = new Color(.84f,.70f,.53f,.28f);
        return ink.gameObject;
    }

    private static void Result(RunResultPresenter result)
    {
        var page = result.view;
        if (page.GetComponent<PaperPage>() == null)
        {
            Room(page,"TerminalBedroom");
            result.dawnArtwork = Layer(page.transform,"DawnRoom","DawnBedroom",new Rect(0,0,1,1),1).gameObject;
            result.dawnArtwork.SetActive(false);
            Layer(page.transform,"RunNote","TornFolio",new Rect(.055f,.205f,.48f,.55f),2);
            EdgeRule(page);
            PageType(page);
            BindPageMotion(page);
        }

        // The scoreboard already owns the strings. Reposition the plate and artwork around those bindings.
        UnderTheCoversSlice.Box((RectTransform)page.transform.Find("RunNote"),new Rect(.055f,.080f,.48f,.670f));
        var rule = (RectTransform)page.transform.Find("HandRuledHeader");
        UnderTheCoversSlice.Box(rule,new Rect(.085f,.205f,.345f,.012f));
        UnderTheCoversSlice.SetType(page.title,true,58,TextAlignmentOptions.MidlineLeft,36);
        UnderTheCoversSlice.SetType(page.kicker,false,25,TextAlignmentOptions.MidlineLeft,20);
        page.kicker.color = UiTheme.Production.lamplight;
        Normal(page,page.title.rectTransform,new Rect(.055f,.32f,.69f,.60f));
        Normal(page,page.kicker.rectTransform,new Rect(.06f,-.01f,.45f,.36f));
        Normal(page,page.description.rectTransform,new Rect(.105f,.16f,.61f,.37f));
        Normal(page,result.objective.rectTransform,new Rect(.71f,.16f,.29f,.37f));
        Normal(page,page.status.rectTransform,new Rect(.105f,.60f,.86f,.38f));

        // These are overrides on ResultShell. The in-game terminal beat has its own existing timings and art.
        var artParent = (RectTransform)Descendant(page,"Artwork");
        var stack = artParent.GetComponent<VerticalLayoutGroup>();
        if (stack != null) stack.enabled = false;
        for (int i=0; i<result.variants.Length; i++)
        {
            var variant = result.variants[i];
            UnderTheCoversSlice.Box((RectTransform)variant.transform,new Rect(-.13f,-.19f,1.20f,1.22f));
            var column = variant.GetComponent<VerticalLayoutGroup>();
            if (column != null) column.enabled = false;
            var image = Descendant(variant.transform,"OutcomeIllustration").GetComponent<Image>();
            image.preserveAspect = true;
            if (i >= 3 && i <= 5)
            {
                image.sprite = Sprite(new[] {"MotherOutcome","FatherOutcome","ShadowOutcome"}[i-3]);
                UnderTheCoversSlice.Box(image.rectTransform,new Rect(0,0,1,1));
            }
            else
            {
                image.sprite = ChapterArt()[i<3 ? i : i-5];
                UnderTheCoversSlice.Box(image.rectTransform,new Rect(.12f,.18f,.79f,.64f));
                var panda = variant.transform.Find("Panda");
                if (panda != null)
                    UnderTheCoversSlice.Box((RectTransform)panda,new Rect(.36f,.70f,.26f,.27f));
            }
        }
    }

    private static void Normal(UiPageView page, RectTransform target, Rect bounds)
    {
        UnderTheCoversSlice.Box(target,bounds);
        var adaptive = page.GetComponent<UiAdaptivePage>();
        if (adaptive == null) return;
        int index = Array.FindIndex(adaptive.regions, r => r.rect == target);
        if (index >= 0)
            adaptive.regions[index].normal = new Vector4(bounds.x,1-bounds.yMax,bounds.width,bounds.height);
    }

    private static void Room(UiPageView page, string name)
    {
        page.GetComponent<Image>().color = UiTheme.Production.night;
        var layout = Layer(page.transform, "IllustratedRoom", name, new Rect(0,0,1,1),0);
        var fitter = layout.gameObject.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = 16f/9;
    }

    private static void EdgeRule(UiPageView page)
    {
        Layer(page.transform,"HandRuledHeader","TabRule",new Rect(.23f,.172f,.54f,.014f),1);
    }

    private static void PageType(UiPageView page)
    {
        var theme = UiTheme.Production;
        foreach (var label in page.GetComponentsInChildren<TMP_Text>(true))
        {
            bool display = label == page.title || label.GetComponentInParent<Button>() != null ||
                label.font == UiTheme.Current.headingFont;
            FontOnly(label,display ? theme.headingFont : theme.bodyFont);
            label.color = label == page.status ? theme.agedPaper : theme.paper;
        }
        var buttons = page.GetComponentsInChildren<Button>(true);
        foreach (var button in buttons) DressButton(button, button == page.primary);
        foreach (var tabs in page.GetComponentsInChildren<UiSectionTabs>(true))
            DressTabs(tabs);
    }

    private static void BindPageMotion(UiPageView page)
    {
        var frame = page.transform.Find("ScreenFrame");
        if (frame == null) return;
        var group = frame.GetComponent<CanvasGroup>();
        if (group == null) group = frame.gameObject.AddComponent<CanvasGroup>();
        page.gameObject.AddComponent<PaperPage>().Configure(group,null);
    }

    private static void DressButton(Button button, bool primary)
    {
        if (button == null || button.GetComponent<PaperControl>() != null) return;
        var art = Layer(button.transform, "ActionSlip", primary ? "HomePlaySlip" : "HomeNightsSlip",
            new Rect(0,0,1,1),0);
        var text = button.GetComponentInChildren<TMP_Text>(true);
        if (text != null)
        {
            FontOnly(text,UiTheme.Production.headingFont);
            text.color = primary ? UiTheme.Production.ink : UiTheme.Production.paper;
        }
        UnderTheCoversSlice.Control(button,art,primary ? Sprite("PressedSlip") : null,null,null,null);
    }

    private static void DressTabs(UiSectionTabs tabs)
    {
        tabs.paperTabs = new PaperControl[tabs.buttons.Length];
        for (int i=0; i<tabs.buttons.Length; i++)
        {
            var button = tabs.buttons[i];
            var old = button.transform.Find("ActionSlip");
            if (old != null) UnityEngine.Object.DestroyImmediate(old.gameObject);
            var input = button.GetComponent<PaperControl>();
            if (input != null) UnityEngine.Object.DestroyImmediate(input);
            old = button.transform.Find("FocusStroke");
            if (old != null) UnityEngine.Object.DestroyImmediate(old.gameObject);
            var shade = Layer(button.transform,"TabStock","FolioTabCharcoal",new Rect(.10f,0,.80f,1),0);
            var selected = Layer(button.transform,"SelectedPaper","FolioTabPaper",new Rect(.10f,0,.80f,1),1);
            selected.color = new Color(1,1,1,i==0 ? 1 : 0);
            if (tabs.indicators != null && i < tabs.indicators.Length)
                tabs.indicators[i].gameObject.SetActive(false);
            tabs.paperTabs[i] = UnderTheCoversSlice.Control(button,shade,null,selected,
                button.GetComponentInChildren<TMP_Text>(true),null);
        }
        tabs.indicators = Array.Empty<Image>();
    }

    private static void FontOnly(TMP_Text text, TMP_FontAsset asset)
    {
        if (asset == null) return;
        text.font = asset;
        text.fontSharedMaterial = asset.material;
    }

    private static Sprite[] ChapterArt() => new[] {Sprite("ChapterPhone"),Sprite("ChapterDoor"),Sprite("ChapterLight")};
    private static Sprite Sprite(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Artwork+"UnderTheCovers/"+name+".png");
    private static Transform Descendant(Component root,string name) =>
        root.GetComponentsInChildren<Transform>(true).First(item => item.name == name);
    private static Image Layer(Transform parent,string name,string artwork,Rect bounds,int sibling)
    {
        var image = UnderTheCoversSlice.ArtImage(parent,name,artwork,bounds);
        image.transform.SetSiblingIndex(sibling);
        return image;
    }
    private static void Edit(string path, Action<GameObject> operation)
    {
        var root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            operation(root);
            PrefabUtility.SaveAsPrefabAsset(root,path);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }
}
