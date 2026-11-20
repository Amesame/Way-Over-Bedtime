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
    private const string LedgerPrefab = "Assets/UI/Prefabs/PaperLedgerRow.prefab";

    private static readonly string[] OutcomeArt = {
        "FightClear", "JumpClear", "LaneClear", "MotherOutcome", "FatherOutcome", "ShadowOutcome", "JumpMiss", "LaneMiss"
    };

    [MenuItem("Tools/Way Over Bedtime/Under the Covers/Author chapter cards")]
    public static void AuthorChapters()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode before authoring.");
        AssetDatabase.Refresh();
        UnderTheCoversSlice.ImportSprite("ChapterCharcoal");
        Edit(Runtime+"MetaViews.prefab",root => Chapters(root.GetComponent<MetaMenuView>().chooseNight));
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Tools/Way Over Bedtime/Under the Covers/Author run outcomes")]
    public static void AuthorOutcomes()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode before authoring.");
        AssetDatabase.Refresh();
        foreach (var asset in OutcomeArt) UnderTheCoversSlice.ImportSprite(asset);
        Edit(Runtime+"ResultShell.prefab", root => Result(root.GetComponent<RunResultPresenter>()));
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Tools/Way Over Bedtime/Under the Covers/Author guidance")]
    public static void AuthorGuidance()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode before authoring.");
        Edit(Runtime+"Guidance.prefab", root => Guide(root.GetComponent<NightBriefingPresenter>()));
        Edit(Runtime+"NightBriefing.prefab", root => Briefing(root.GetComponent<UiPageView>()));
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Tools/Way Over Bedtime/Under the Covers/Author journals")]
    public static void AuthorJournals()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode before authoring.");
        AssetDatabase.Refresh();
        UnderTheCoversSlice.ImportSprite("FirstNightStamp");
        UnderTheCoversSlice.ImportSprite("WideAwakeStamp");
        var ledger = AuthorLedgerRow();
        Edit(Runtime+"MetaViews.prefab", root =>
        {
            var views = root.GetComponent<MetaMenuView>();
            Journal(views.records, "JournalBedroom", "NotebookFolio");
            Journal(views.leaderboard, "JournalBedroom", "LeaderboardLedger");
            views.ledgerRow = ledger;
            views.emptyRankArtwork = Spot(views.leaderboard, "RankingsPage", "EmptyRankInk", "LeaderboardMark");
            views.emptySubmissionArtwork = Spot(views.leaderboard, "SubmissionsPage", "EmptySubmissionInk", "RecordsMark");
            views.emptyHistoryArtwork = Spot(views.records, "RecentHistory", "EmptyHistoryInk", "RecordsMark");
            JournalDetails(views);
        });
        AssetDatabase.SaveAssets();
    }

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

        AuthorChapters();
        AuthorJournals();
        AuthorGuidance();
        Edit(Runtime+"Confirmation.prefab", root => Modal(root.GetComponent<UiPageView>()));
        Edit(Artwork+"Prefabs/Pause.prefab", root => Modal(root.GetComponent<UiPageView>()));
        Edit(Runtime+"PreparationPanel.prefab", root => Preparation(root));
        AuthorOutcomes();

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
        AuthorPlayPresentation();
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
        page.title.text = "Choose a night";
        var layout = page.GetComponent<UiAdaptivePage>();
        layout.normalOnly = layout.normalOnly.Where(item => item != page.description.gameObject).ToArray();
        UnderTheCoversSlice.SetType(page.title,true,65,TextAlignmentOptions.Center,37);
        var back = page.back;
        var backArt = back.transform.Find("ActionSlip").GetComponent<Image>();
        backArt.sprite = Sprite("ReturnMark");
        UnderTheCoversSlice.Box(backArt.rectTransform,new Rect(0,.19f,.19f,.62f));
        backArt.preserveAspect = true;
        var backLabel = back.GetComponentInChildren<TMP_Text>();
        UnderTheCoversSlice.Box(backLabel.rectTransform,new Rect(.22f,0,.68f,1));
        backLabel.alignment = TextAlignmentOptions.MidlineLeft;
        var footer = back.transform.parent.GetComponent<GridLayoutGroup>();
        footer.childAlignment = TextAnchor.MiddleLeft;
        var chips = Descendant(page, "Chapters");
        var illustrations = ChapterArt();
        var cards = chips.Cast<Transform>().ToArray();
        for (int i=0; i<Math.Min(3,cards.Length); i++)
        {
            var card = cards[i];
            var existing = card.Find("ChapterStock");
            var stock = existing != null ? existing.GetComponent<Image>() :
                UnderTheCoversSlice.ArtImage(card, "ChapterStock", "TornFolio", new Rect(-.01f,-.05f,1.02f,1.13f));
            stock.transform.SetAsFirstSibling();
            var button = card.GetComponentInChildren<Button>(true);
            var paper = card.GetComponent<PaperChapter>() ?? card.gameObject.AddComponent<PaperChapter>();
            paper.Configure(stock,Sprite("ChapterPaper"),Sprite("ChapterCharcoal"),
                card.GetComponentsInChildren<TMP_Text>(true).Where(label => !label.transform.IsChildOf(button.transform)).ToArray());
            var art = Descendant(card, "MinigameArt").GetComponent<Image>();
            art.sprite = illustrations[i];
            art.preserveAspect = true;
            UnderTheCoversSlice.Box(stock.rectTransform,new Rect(.025f,-.035f,.95f,1.18f));
            UnderTheCoversSlice.Box(art.rectTransform,new Rect(.08f,.025f,.84f,.51f));
            var night = Descendant(card, "Night").GetComponent<TMP_Text>();
            night.text = "Night " + (i+1);
            Normal(page,night.rectTransform,new Rect(.06f,.535f,.88f,.13f));
            UnderTheCoversSlice.SetType(night,true,38,TextAlignmentOptions.Center,29);
            var title = Descendant(card, "ChapterTitle").GetComponent<TMP_Text>();
            Normal(page,title.rectTransform,new Rect(.05f,.67f,.90f,.115f));
            UnderTheCoversSlice.SetType(title,true,31,TextAlignmentOptions.Center,25);
            var game = Descendant(card,"Minigame").gameObject;
            game.SetActive(false);
            layout.normalOnly = layout.normalOnly.Where(item => item != game).ToArray();
            var state = Descendant(card,"State").GetComponent<TMP_Text>();
            Normal(page,state.rectTransform,new Rect(.07f,.81f,.86f,.09f));
            var best = Descendant(card,"Best").GetComponent<TMP_Text>();
            Normal(page,best.rectTransform,new Rect(.08f,.92f,.84f,.09f));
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
        }
    }

    private static PaperLedgerRow AuthorLedgerRow()
    {
        var existing = AssetDatabase.LoadAssetAtPath<PaperLedgerRow>(LedgerPrefab);
        if (existing != null)
        {
            Edit(LedgerPrefab,ConfigureLedgerLayout);
            return AssetDatabase.LoadAssetAtPath<PaperLedgerRow>(LedgerPrefab);
        }
        var root = UiFactory.Rect(null,"PaperLedgerRow");
        try
        {
            var columns = UiFactory.Row(root,"Columns",24);
            UiFactory.Stretch(columns);
            ConfigureLedgerLayout(root.gameObject);
            var first = UiFactory.Text(columns,"Entry","",25,true);
            var middle = UiFactory.Text(columns,"Detail","",24);
            var last = UiFactory.Text(columns,"Time","",24);
            FontOnly(first,UiTheme.Production.headingFont);
            FontOnly(middle,UiTheme.Production.bodyFont);
            FontOnly(last,UiTheme.Production.semiboldFont);
            foreach (var label in new[] {first,middle,last})
            {
                label.color = UiTheme.Production.paper;
                label.alignment = TextAlignmentOptions.MidlineLeft;
            }
            last.alignment = TextAlignmentOptions.MidlineRight;
            var firstColumn = UiFactory.Layout(first.gameObject,-1,0,.24f);
            UiFactory.Layout(middle.gameObject,-1,0,.6f);
            var lastColumn = UiFactory.Layout(last.gameObject,-1,0,.21f);
            var rule = Layer(root,"PencilRuling","TabRule",new Rect(.015f,.94f,.97f,.05f),0);
            rule.color = new Color(.82f,.71f,.58f,.40f);
            root.gameObject.AddComponent<PaperLedgerRow>().Configure(first,middle,last,firstColumn,lastColumn);
            return PrefabUtility.SaveAsPrefabAsset(root.gameObject,LedgerPrefab).GetComponent<PaperLedgerRow>();
        }
        finally { UnityEngine.Object.DestroyImmediate(root.gameObject); }
    }

    private static void ConfigureLedgerLayout(GameObject root)
    {
        UiFactory.Layout(root,48);
        var layout = root.GetComponentInChildren<HorizontalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleLeft;
        layout.childForceExpandHeight = true;
        layout.childForceExpandWidth = false;
        layout.padding = new RectOffset(18,18,2,2);
    }

    private static void JournalDetails(MetaMenuView views)
    {
        var records = views.records;
        var board = views.leaderboard;
        foreach (var (page, key) in new[] {(records,"HistoryList"),(board,"RankingRegion"),(board,"SubmissionRegion")})
        {
            var region = (RectTransform)Descendant(page,key);
            var bounds = key == "RankingRegion" ? new Rect(.075f,.19f,.85f,.78f) : new Rect(.075f,.14f,.85f,.82f);
            Normal(page,region,bounds);
            LedgerScrollbar(region);
        }
        views.boardRows.GetComponent<VerticalLayoutGroup>().spacing = 3;
        views.recordRows.GetComponent<VerticalLayoutGroup>().spacing = 5;
        var awards = Descendant(records,"AchievementSection");
        foreach (string oldName in new[] {"BadgeStamp","AchievementHeading"})
        {
            var old = awards.Find(oldName);
            if (old != null) old.gameObject.SetActive(false);
        }
        views.achievements.gameObject.SetActive(true);
        UnderTheCoversSlice.Box(views.achievements.rectTransform,new Rect(.32f,0,.36f,.12f));
        UnderTheCoversSlice.SetType(views.achievements,false,23,TextAlignmentOptions.Center,20);
        views.achievements.color = UiTheme.Production.lamplight;
        if (views.badgeStates == null || views.badgeStates.Length == 0)
        {
            views.badgeStates = new TMP_Text[MetaMenuController.BadgeNames.Length];
            views.badgeStamps = new Image[views.badgeStates.Length];
            for (int i=0; i<views.badgeStates.Length; i++)
            {
                var card = UiFactory.Rect(awards,i==0 ? "FirstNight" : "WideAwake");
                UnderTheCoversSlice.Box(card,new Rect(.13f+.40f*i,.12f,.34f,.84f));
                views.badgeStamps[i] = Layer(card,"Stamp",i==0 ? "FirstNightStamp" : "WideAwakeStamp",new Rect(.24f,0,.52f,.58f),0);
                views.badgeStamps[i].preserveAspect = true;
                var heading = UiFactory.Text(card,"BadgeTitle",MetaMenuController.BadgeNames[i],34,true);
                UnderTheCoversSlice.Box(heading.rectTransform,new Rect(0,.58f,1,.22f));
                UnderTheCoversSlice.SetType(heading,true,34,TextAlignmentOptions.Center,23);
                var state = UiFactory.Text(card,"BadgeState",string.Empty,24);
                UnderTheCoversSlice.Box(state.rectTransform,new Rect(0,.80f,1,.20f));
                UnderTheCoversSlice.SetType(state,false,24,TextAlignmentOptions.Center,20);
                views.badgeStates[i] = state;
            }
        }
        var input = views.nickname.GetComponent<Image>();
        input.sprite = Sprite("HomeNightsSlip");
        input.color = Color.white;
        input.type = Image.Type.Simple;
        foreach (var marker in views.nightSelection)
        {
            marker.sprite = Sprite("TabRule");
            marker.color = Color.white;
            UnderTheCoversSlice.Box(marker.rectTransform,new Rect(.27f,.82f,.46f,.12f));
        }
    }

    private static void LedgerScrollbar(RectTransform region)
    {
        var scroll = region.GetComponentInChildren<ScrollRect>(true);
        if (scroll.verticalScrollbar != null) return;
        var track = UnderTheCoversSlice.ArtImage(scroll.transform,"PaperScroll","TabRule",new Rect(.975f,0,.025f,1));
        track.color = new Color(.8f,.67f,.50f,.3f);
        track.raycastTarget = true;
        var control = track.gameObject.AddComponent<Scrollbar>();
        control.direction = Scrollbar.Direction.BottomToTop;
        var sliding = UiFactory.Rect(track.transform,"SlidingArea");
        UiFactory.Stretch(sliding);
        var handle = UiFactory.Rect(sliding,"Handle");
        UiFactory.Stretch(handle);
        var thumb = UnderTheCoversSlice.ArtImage(handle,"FoldedThumb","FolioThumb",new Rect(0,0,1,1));
        thumb.preserveAspect = true;
        control.targetGraphic = thumb;
        control.handleRect = handle;
        scroll.verticalScrollbar = control;
        scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
        scroll.viewport.offsetMax = new Vector2(-36,0);
    }

    private static void Modal(UiPageView page)
    {
        if (page.GetComponent<PaperPage>() != null) return;
        // Keep the current room and encounter behind Pause. The folio sits above the input-blocking scrim.
        Layer(page.transform,"ModalPaper","TornFolio",new Rect(.16f,.12f,.68f,.73f),0);
        PageType(page);
        BindPageMotion(page);
    }

    private static void Guide(NightBriefingPresenter guide)
    {
        var page = guide.help;
        Journal(page,"SettingsBedroom","GestureFolio");
        var reading = (RectTransform)Descendant(page,"InstructionRegion");
        Normal(page,reading,new Rect(.09f,.10f,.47f,.86f));
        UnderTheCoversSlice.SetType(page.description,false,29,TextAlignmentOptions.TopLeft,24);
        UnderTheCoversSlice.SetType(guide.pageCounter,false,23,TextAlignmentOptions.Center,20);
        UnderTheCoversSlice.Box(guide.pageCounter.rectTransform,new Rect(.61f,.85f,.25f,.12f));
        UnderTheCoversSlice.Box(guide.helpArt.rectTransform,new Rect(.56f,.02f,.38f,.53f));
        if (guide.secondGesture == null)
        {
            var companion = UiFactory.Fill(page.content,"HidePhoneGesture",Color.white);
            companion.preserveAspect = true;
            companion.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Artwork+"Tutorial/swipe-down-v01.png");
            UnderTheCoversSlice.Box(companion.rectTransform,new Rect(.62f,.45f,.27f,.36f));
            guide.secondGesture = companion;
            var adaptive = page.GetComponent<UiAdaptivePage>();
            var group = UiFactory.Rect(page.content,"CompanionGesture");
            UiFactory.Stretch(group);
            companion.transform.SetParent(group,false);
            adaptive.normalOnly = adaptive.normalOnly.Append(group.gameObject).ToArray();
        }
        page.back.transform.SetAsFirstSibling();
        page.primary.transform.SetAsLastSibling();
        var footer = page.back.transform.parent.GetComponent<GridLayoutGroup>();
        footer.constraintCount = 4;
        footer.cellSize = new Vector2(222,58);
        var cues = new[] {"Normal music","Mother’s music","Father’s music","Shadow’s music"};
        for (int i=0; i<cues.Length; i++)
        {
            guide.musicExamples[i].GetComponentInChildren<TMP_Text>().text = cues[i];
            var mark = guide.musicExamples[i].transform.Find("PlayCue");
            if (mark != null) mark.gameObject.SetActive(false);
        }
    }

    private static void Briefing(UiPageView page)
    {
        Journal(page,"JournalBedroom","BriefingFolio");
        var columns = (RectTransform)Descendant(page,"BriefingColumns");
        Normal(page,columns,new Rect(.08f,.045f,.84f,.87f));
        var view = page.GetComponent<NightBriefingView>();
        UnderTheCoversSlice.SetType(page.description,false,28,TextAlignmentOptions.Center,23);
        UnderTheCoversSlice.SetType(view.controls,false,26,TextAlignmentOptions.TopLeft,23);
        var heading = Descendant(page,"Heading").GetComponent<TMP_Text>();
        UnderTheCoversSlice.SetType(heading,true,30,TextAlignmentOptions.TopLeft,23);
    }

    [MenuItem("Tools/Way Over Bedtime/Under the Covers/Author play presentation")]
    public static void AuthorPlayPresentation()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode before authoring.");
        AuthorCurtain();
        var scene = EditorSceneManager.GetActiveScene().path;
        foreach (var name in new[] {"GameScene","Night2Scene","Night3Scene"})
        {
            var current = EditorSceneManager.OpenScene("Assets/Scenes/"+name+".unity");
            var hud = UnityEngine.Object.FindFirstObjectByType<NightHudPresenter>(FindObjectsInactive.Include);
            if (hud != null && hud.counter != null)
            {
                var paper = hud.counter.transform.parent.Find("Paper").GetComponent<Image>();
                paper.sprite = Sprite("HomePlaySlip");
                paper.color = Color.white;
                UnderTheCoversSlice.Box(paper.rectTransform,new Rect(-.02f,-.11f,1.04f,1.23f));
                hud.counter.fontSize = 31;
                hud.readiness.fontSize = 27;
            }
            var defeat = UnityEngine.Object.FindFirstObjectByType<DefeatPresentation>(FindObjectsInactive.Include);
            if (defeat != null)
            {
                var page = defeat.overlay.GetComponent<UiPageView>();
                UnderTheCoversSlice.SetType(defeat.heading,true,55,TextAlignmentOptions.Center,35);
                for (int i=0; i<defeat.variants.Length; i++)
                {
                    var variant = defeat.variants[i].transform;
                    UnderTheCoversSlice.Box((RectTransform)variant,new Rect(.11f,-.04f,.78f,1.07f));
                    var layout = variant.GetComponent<VerticalLayoutGroup>();
                    layout.enabled = false;
                    var art = Descendant(variant,"OutcomeIllustration").GetComponent<Image>();
                    art.sprite = Sprite(OutcomeArt[i+3]);
                    art.preserveAspect = true;
                    UiFactory.Stretch(art.rectTransform);
                    foreach (var change in new Component[] {variant,layout,art,art.rectTransform})
                        PrefabUtility.RecordPrefabInstancePropertyModifications(change);
                }
                var backdrop = page.GetComponent<Image>();
                backdrop.color = UiTheme.Production.night;
                var room = page.transform.Find("TerminalMoonlight");
                if (room == null)
                {
                    Room(page,"TerminalBedroom","TerminalMoonlight").color = new Color(.59f,.66f,.74f,.63f);
                    BindPageMotion(page);
                }
            }
            EditorSceneManager.SaveScene(current);
        }
        if (!string.IsNullOrEmpty(scene)) EditorSceneManager.OpenScene(scene);
        AssetDatabase.SaveAssets();
    }

    private static void AuthorCurtain()
    {
        var path = Runtime+"SceneCurtain.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null) return;
        var root = UiFactory.Rect(null,"Charcoal Curtain");
        try
        {
            UiFactory.Stretch(root);
            var group = root.gameObject.AddComponent<CanvasGroup>();
            group.interactable = false;
            var backing = root.gameObject.AddComponent<Image>();
            backing.color = UiTheme.Production.night;
            var room = Layer(root,"Moonlit Room","TerminalBedroom",new Rect(0,0,1,1),0);
            if (UiTheme.Production.transitionBackdrop != null)
                room.sprite = UiTheme.Production.transitionBackdrop;
            room.color = new Color(1,1,1,.86f);
            var fit = room.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = 16f/9;
            PrefabUtility.SaveAsPrefabAsset(root.gameObject,path);
        }
        finally { UnityEngine.Object.DestroyImmediate(root.gameObject); }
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
        UnderTheCoversSlice.Box(rule,new Rect(.10f,.235f,.18f,.010f));
        UnderTheCoversSlice.SetType(page.title,true,61,TextAlignmentOptions.MidlineLeft,36);
        UnderTheCoversSlice.SetType(page.kicker,false,25,TextAlignmentOptions.MidlineLeft,20);
        page.kicker.color = UiTheme.Production.lamplight;
        Normal(page,page.title.rectTransform,new Rect(.06f,.38f,.69f,.55f));
        Normal(page,page.kicker.rectTransform,new Rect(.065f,.08f,.45f,.33f));
        Normal(page,page.description.rectTransform,new Rect(.105f,.16f,.61f,.37f));
        Normal(page,result.objective.rectTransform,new Rect(.71f,.16f,.29f,.37f));
        Normal(page,page.status.rectTransform,new Rect(.105f,.68f,.86f,.31f));
        AuthorResultNote(result);

        // These are overrides on ResultShell. The in-game terminal beat has its own existing timings and art.
        var artParent = (RectTransform)Descendant(page,"Artwork");
        Normal(page,artParent,new Rect(.50f,-.28f,.50f,1.63f));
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
            image.sprite = Sprite(OutcomeArt[i]);
            UnderTheCoversSlice.Box(image.rectTransform,i >= 3 && i <= 5 ?
                new Rect(.01f,0,.99f,1) : new Rect(.10f,.23f,.83f,.54f));
            var panda = variant.transform.Find("Panda");
            if (panda != null) panda.gameObject.SetActive(false);
        }
    }

    private static void AuthorResultNote(RunResultPresenter result)
    {
        if (result.noteStats != null) return;
        var page = result.view;
        var note = UiFactory.Rect(page.description.transform.parent,"RunLedger");
        UnderTheCoversSlice.Box(note,new Rect(.105f,.13f,.80f,.54f));
        result.noteStats = note.gameObject;
        result.noteGame = Label("Minigame", "", new Rect(0,0,1,.32f),32,true);
        Label("TimeLabel", "Time", new Rect(0,.36f,.58f,.27f),25,false);
        result.noteTime = Label("TimeValue", "", new Rect(.65f,.36f,.34f,.27f),25,false,true);
        result.noteObjective = Label("ObjectiveLabel", "", new Rect(0,.67f,.58f,.27f),25,false);
        result.noteProgress = Label("ObjectiveValue", "", new Rect(.65f,.67f,.34f,.27f),25,false,true);
        for (int i=0; i<3; i++)
        {
            var line = Layer(note,"LedgerRule"+(i+1),"TabRule",new Rect(0,.31f+i*.31f,1,.015f),0);
            line.color = new Color(.82f,.71f,.58f,.54f);
        }
        var responsive = page.GetComponent<UiAdaptivePage>();
        responsive.normalOnly = responsive.normalOnly.Append(note.gameObject).ToArray();
        responsive.largeOnly = responsive.largeOnly.Concat(new[] {page.description.gameObject,result.objective.gameObject}).ToArray();
        page.description.gameObject.SetActive(false);
        result.objective.gameObject.SetActive(false);

        TMP_Text Label(string name,string value,Rect bounds,float size,bool display,bool right = false)
        {
            var label = UiFactory.Text(note,name,value,size,display);
            UnderTheCoversSlice.Box(label.rectTransform,bounds);
            UnderTheCoversSlice.SetType(label,display,size,right ? TextAlignmentOptions.MidlineRight : TextAlignmentOptions.MidlineLeft,size);
            return label;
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

    private static Image Room(UiPageView page, string name, string layerName = "IllustratedRoom")
    {
        page.GetComponent<Image>().color = UiTheme.Production.night;
        var layout = Layer(page.transform, layerName, name, new Rect(0,0,1,1),0);
        var fitter = layout.gameObject.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = 16f/9;
        return layout;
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
