using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static partial class UnderTheCoversExpansion
{
    [MenuItem("Tools/Way Over Bedtime/Under the Covers/Author player journey")]
    public static void AuthorPlayerJourney()
    {
        if (EditorApplication.isPlaying) throw new System.InvalidOperationException("Exit Play Mode before authoring.");
        foreach (var plate in new[] { "LessonPhone", "LessonTwoFingers", "LessonFlashlight", "LessonContact" })
            UnderTheCoversSlice.ImportSprite(plate);
        Edit(Runtime + "MetaViews.prefab", root => ChapterCards(root.GetComponent<MetaMenuView>()));
        Edit(Runtime + "Guidance.prefab", root => Lesson(root.GetComponent<NightBriefingPresenter>()));
        Edit(Runtime + "NightBriefing.prefab", root => Preflight(root.GetComponent<UiPageView>()));
        AssetDatabase.SaveAssets();
    }

    // Normal and enlarged geometry share top-left design coordinates in this authoring pass.
    private static void PlaceRegion(UiPageView page, Component target, Rect normal, Rect? alternate = null)
    {
        var rect = (RectTransform)target.transform;
        Normal(page, rect, normal);
        var expanded = alternate ?? normal;
        Large(page, target, expanded.x, 1 - expanded.yMax, expanded.width, expanded.height);
    }

    private static void FreeFooter(UiPageView page)
    {
        var layout = page.GetComponent<UiAdaptivePage>();
        layout.footer = null;
        var grid = (page.primary != null ? page.primary : page.back).transform.parent.GetComponent<GridLayoutGroup>();
        if (grid != null) Object.DestroyImmediate(grid);
    }

    private static void ChapterCards(MetaMenuView views)
    {
        var page = views.chooseNight;
        var frame = Descendant(page, "ScreenFrame");
        // Let narrow/large-text layouts use the same card as the three-card spread.
        FreeFooter(page);
        PlaceRegion(page, frame, new Rect(.015f,.015f,.97f,.97f));
        PlaceRegion(page, Descendant(page,"Header"), new Rect(.04f,0,.92f,.16f));
        PlaceRegion(page, page.title, new Rect(0,0,1,1));
        PlaceRegion(page, page.content, new Rect(.015f,.18f,.97f,.64f), new Rect(.015f,.17f,.97f,.63f));
        PlaceRegion(page, Descendant(page,"Chapters"), new Rect(0,0,1,1));
        PlaceRegion(page, page.back.transform.parent, new Rect(.02f,.835f,.96f,.16f));
        PlaceRegion(page, page.back, new Rect(0,0,.22f,1));
        var pager = page.GetComponentInChildren<UiEntryPager>(true);
        pager.transform.SetParent(page.back.transform.parent, false);
        PlaceRegion(page, pager, new Rect(.30f,0,.70f,1));
        for (int i = 0; i < views.chapterActions.Length; i++)
        {
            var button = views.chapterActions[i];
            var card = button.transform.parent;
            PlaceRegion(page, card, new Rect(i/3f+.007f,0,1f/3-.014f,1), new Rect(.025f,0,.95f,1));
            var stock = card.Find("ChapterStock").GetComponent<Image>();
            var plate = card.Find("MinigameArt").GetComponent<Image>();
            PlaceRegion(page, stock, new Rect(0,0,1,1));
            PlaceRegion(page, plate, new Rect(.05f,.03f,.90f,.38f), new Rect(.035f,.08f,.35f,.84f));
            plate.preserveAspect = true;
            var night = card.Find("Night").GetComponent<TMP_Text>();
            var title = card.Find("ChapterTitle").GetComponent<TMP_Text>();
            PlaceRegion(page, night, new Rect(.035f,.41f,.93f,.145f), new Rect(.40f,.03f,.58f,.23f));
            PlaceRegion(page, title, new Rect(.025f,.555f,.95f,.15f), new Rect(.39f,.26f,.60f,.26f));
            UnderTheCoversSlice.SetType(title,true,29,TextAlignmentOptions.Center,25);
            // The action owns the whole sheet. Keep the visible state on the sheet itself.
            PlaceRegion(page, button, new Rect(0,0,1,1));
            var background = button.GetComponent<Image>();
            background.color = Color.clear;
            background.raycastTarget = true;
            button.transform.SetAsLastSibling();
            var slip = button.transform.Find("ActionSlip").GetComponent<Image>();
            slip.gameObject.SetActive(false);
            var label = button.GetComponentInChildren<TMP_Text>(true);
            PlaceRegion(page,label,new Rect(.025f,.705f,.95f,.14f),new Rect(.39f,.52f,.60f,.24f));
            UnderTheCoversSlice.SetType(label,true,27,TextAlignmentOptions.Center,23);
            var focus = button.transform.Find("FocusStroke").GetComponent<CanvasGroup>();
            UnderTheCoversSlice.Box((RectTransform)focus.transform, new Rect(.18f,.84f,.64f,.018f));
            button.GetComponent<PaperControl>().Configure(button,stock,focus,null,null,null,button.GetComponent<AudioSource>());
            card.Find("State").gameObject.SetActive(false);
            views.chapterStatus[i] = label;
            var best = views.chapterBests[i];
            PlaceRegion(page,best,new Rect(.04f,.853f,.92f,.14f),new Rect(.39f,.76f,.60f,.22f));
            UnderTheCoversSlice.SetType(best,false,23,TextAlignmentOptions.Center,21);
            var captions = new[] { night, title, label, best };
            card.GetComponent<PaperChapter>().Configure(stock,Sprite("ChapterPaper"),Sprite("ChapterCharcoal"),captions);
            var unlocked = i == 0;
            card.GetComponent<PaperChapter>().Present(unlocked);
            label.text = unlocked ? "Play night" : "Locked";
            best.text = unlocked ? "No best yet" : "Clear Night " + i;
        }
    }

    private static void Lesson(NightBriefingPresenter guide)
    {
        var page = guide.help;
        var body = page.content;
        var footer = page.primary.transform.parent;
        FreeFooter(page);
        var adaptive = page.GetComponent<UiAdaptivePage>();
        adaptive.normalOnly = adaptive.normalOnly.Where(item => item != guide.helpArt.gameObject &&
            item != guide.pageCounter.gameObject && item != guide.secondGesture.transform.parent.gameObject).ToArray();
        guide.helpArt.gameObject.SetActive(true);
        guide.pageCounter.gameObject.SetActive(true);
        guide.secondGesture.transform.parent.gameObject.SetActive(true);
        PlaceRegion(page, Descendant(page,"GestureFolio"),new Rect(.032f,.02f,.936f,.895f));
        PlaceRegion(page, Descendant(page,"Header"),new Rect(.035f,0,.93f,.145f));
        PlaceRegion(page, page.title,new Rect(0,0,1,1));
        PlaceRegion(page, body,new Rect(.035f,.17f,.93f,.62f));
        PlaceRegion(page, footer,new Rect(.02f,.805f,.96f,.185f));
        PlaceRegion(page, page.back,new Rect(.015f,.05f,.22f,.90f));
        PlaceRegion(page, page.primary,new Rect(.735f,.05f,.25f,.90f));
        guide.pageCounter.transform.SetParent(footer,false);
        PlaceRegion(page,guide.pageCounter,new Rect(.38f,.12f,.24f,.74f));
        var reading = Descendant(page,"InstructionRegion");
        PlaceRegion(page,reading,new Rect(.445f,0,.55f,.69f));
        UnderTheCoversSlice.SetType(page.description,false,28,TextAlignmentOptions.TopLeft,22);
        var plates = new[]{Sprite("LessonPhone"),Sprite("LessonTwoFingers"),Sprite("LessonFlashlight")};
        var plate = body.Find("LessonPlate");
        var scene = plate != null ? plate.GetComponent<Image>() : UiFactory.Fill(body,"LessonPlate",Color.white);
        scene.preserveAspect = true;
        scene.sprite = plates[0];
        scene.transform.SetAsFirstSibling();
        PlaceRegion(page,scene,new Rect(0,0,.425f,.69f));
        guide.lessonIllustration = scene;
        guide.lessonPlates = plates;
        var fitted = scene.transform.Find("IllustrationBounds") as RectTransform;
        if (fitted == null) fitted = UiFactory.Rect(scene.transform,"IllustrationBounds");
        var fit = fitted.GetComponent<AspectRatioFitter>() ?? fitted.gameObject.AddComponent<AspectRatioFitter>();
        fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        fit.aspectRatio = plates[0].rect.width / plates[0].rect.height;
        var demo = scene.GetComponent<LessonGestureDemo>() ?? scene.gameObject.AddComponent<LessonGestureDemo>();
        guide.gestureDemo = demo;
        demo.plateBounds = fit;
        demo.firstContact = ContactMark(fitted,"FirstContact",demo.phoneLow);
        demo.secondContact = ContactMark(fitted,"SecondContact",demo.rightFinger);
        demo.secondContact.gameObject.SetActive(false);
        guide.objectivePlates = new[]{Sprite("FightClear"),Sprite("JumpClear"),Sprite("LaneClear")};
        PlaceRegion(page,guide.helpArt,new Rect(.055f,.68f,.19f,.32f));
        PlaceRegion(page,guide.secondGesture,new Rect(.24f,.68f,.17f,.32f));
        guide.playingMarks = new Image[guide.musicExamples.Length];
        for (int i = 0; i < guide.musicExamples.Length; i++)
        {
            var cue = guide.musicExamples[i];
            cue.transform.SetParent(body,false);
            bool second = cue == guide.musicExamples[2];
            bool single = i == 0 || i == 3;
            PlaceRegion(page,cue,new Rect(second ? .745f : .475f,.70f,.245f,.27f),
                single ? new Rect(.39f,.68f,.53f,.31f) : new Rect(second ? .677f : .34f,.68f,.323f,.31f));
            var label = cue.GetComponentInChildren<TMP_Text>(true);
            UnderTheCoversSlice.SetType(label,true,27,TextAlignmentOptions.Center,20);
            var existing = cue.transform.Find("PlayingStroke");
            var stroke = existing != null ? existing.GetComponent<Image>() :
                UnderTheCoversSlice.ArtImage(cue.transform,"PlayingStroke","TabRule",new Rect(.25f,.72f,.50f,.042f));
            stroke.raycastTarget = false;
            stroke.gameObject.SetActive(false);
            guide.playingMarks[i] = stroke;
        }
        UnderTheCoversSlice.SetType(page.title,true,49,TextAlignmentOptions.Center,33);
    }

    // Can also be applied to an already authored journey without rebuilding chapter cards.
    [MenuItem("Tools/Way Over Bedtime/Under the Covers/Author teaching details")]
    public static void AuthorTeachingDetails()
    {
        if (EditorApplication.isPlaying) throw new System.InvalidOperationException("Exit Play Mode before authoring.");
        Edit(Runtime + "Guidance.prefab", root =>
        {
            var page = root.GetComponent<NightBriefingPresenter>().help;
            var region = (RectTransform)Descendant(page, "InstructionRegion");
            var scroll = region.GetComponentInChildren<ScrollRect>(true);
            LedgerScrollbar(region);
            // Keep the full illustrated reading width at normal size. Only overflowing
            // copy needs the narrow rail. Swiping anywhere on the text remains available.
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
            var rail = scroll.verticalScrollbar;
            var railRect = (RectTransform)rail.transform;
            railRect.anchorMin = new Vector2(1, 0);
            railRect.anchorMax = Vector2.one;
            railRect.pivot = new Vector2(1, .5f);
            railRect.sizeDelta = new Vector2(14, 0);
            railRect.anchoredPosition = Vector2.zero;
            scroll.verticalScrollbarSpacing = 6;
            rail.interactable = false;
            rail.navigation = new Navigation { mode = Navigation.Mode.None };
            foreach (var graphic in rail.GetComponentsInChildren<Graphic>(true)) graphic.raycastTarget = false;
        });
        Edit(Runtime + "NightBriefing.prefab", root =>
        {
            var page = root.GetComponent<UiPageView>();
            var view = root.GetComponent<NightBriefingView>();
            var column = view.controls.transform.parent;
            var paper = Descendant(page, "BriefingFolio").GetComponent<Image>();
            paper.type = Image.Type.Sliced;
            paper.pixelsPerUnitMultiplier = 4.5f;
            // Help keeps its position in both the illustrated spread and the reader.
            var footer = page.primary.transform.parent;
            page.secondary.transform.SetParent(footer, false);
            PlaceRegion(page, page.secondary, new Rect(.365f,.04f,.25f,.92f));
            PlaceRegion(page, page.illustration, new Rect(0,0,1,.35f));
            PlaceRegion(page, page.description, new Rect(.01f,.37f,.98f,.47f));
            PlaceRegion(page, page.status, new Rect(.01f,.85f,.47f,.15f));
            var heading = column.Find("Heading").GetComponent<TMP_Text>();
            PlaceRegion(page, heading, new Rect(0,0,.53f,.25f));
            heading.alignment = TextAlignmentOptions.MidlineLeft;
            heading.text = "Listen for";
            var portraits = new[] { "MotherPortrait", "FatherPortrait", "ShadowPortrait" };
            view.threatPortraits = new Image[portraits.Length];
            for (int i = 0; i < portraits.Length; i++)
            {
                var existing = column.Find(portraits[i]);
                var box = new Rect(.45f + i * .185f, 0, .18f, .24f);
                var image = existing != null ? existing.GetComponent<Image>() :
                    UnderTheCoversSlice.ArtImage(column, portraits[i], portraits[i], box);
                image.preserveAspect = true;
                image.raycastTarget = false;
                image.gameObject.SetActive(i == 0);
                view.threatPortraits[i] = image;
            }
            PlaceRegion(page, view.controls, new Rect(0,.265f,1,.735f));
        });
        AssetDatabase.SaveAssets();
    }

    private static Image ContactMark(RectTransform parent, string name, Vector2 point)
    {
        var existing = parent.Find(name);
        var image = existing != null ? existing.GetComponent<Image>() : UiFactory.Fill(parent,name,Color.white);
        image.sprite = Sprite("LessonContact");
        image.type = Image.Type.Filled;
        image.fillMethod = Image.FillMethod.Radial360;
        image.fillOrigin = (int)Image.Origin360.Top;
        image.raycastTarget = false;
        var half = new Vector2(.0325f,.065f);
        image.rectTransform.anchorMin = point - half;
        image.rectTransform.anchorMax = point + half;
        image.rectTransform.offsetMin = image.rectTransform.offsetMax = Vector2.zero;
        return image;
    }

    private static void Preflight(UiPageView page)
    {
        FreeFooter(page);
        var footer = page.primary.transform.parent;
        if (page.back == null)
        {
            page.back = UiFactory.Button(footer,"Back","Back");
            DressButton(page.back,false);
        }
        PlaceRegion(page,footer,new Rect(.03f,.805f,.94f,.185f));
        PlaceRegion(page,page.back,new Rect(0,.04f,.20f,.92f));
        PlaceRegion(page,page.primary,new Rect(.70f,.04f,.30f,.92f));
        page.secondary.transform.SetParent(Descendant(page,"ScreenFrame"),false);
        PlaceRegion(page,page.secondary,new Rect(.072f,.662f,.20f,.125f), new Rect(.36f,.815f,.25f,.16f));
        PlaceRegion(page,Descendant(page,"BriefingFolio"),new Rect(.04f,.025f,.92f,.88f));
        PlaceRegion(page,Descendant(page,"Header"),new Rect(.05f,0,.9f,.17f));
        PlaceRegion(page,page.kicker,new Rect(0,0,.25f,1),new Rect(0,0,.32f,1));
        PlaceRegion(page,page.title,new Rect(.26f,0,.74f,1),new Rect(.325f,0,.675f,1));
        PlaceRegion(page,page.content,new Rect(.052f,.16f,.896f,.62f));
        var columns = Descendant(page,"BriefingColumns");
        PlaceRegion(page,columns,new Rect(0,0,1,1));
        var objective = page.description.transform.parent;
        var hint = page.GetComponent<NightBriefingView>().controls;
        page.GetComponent<UiAdaptivePage>().illustratedLabels = new[] { page.description, hint };
        var threats = hint.transform.parent;
        foreach(var side in new[]{objective,threats})
        {
            var stack = side.GetComponent<LayoutGroup>();
            if (stack != null) Object.DestroyImmediate(stack);
        }
        PlaceRegion(page,objective,new Rect(0,0,.48f,1));
        PlaceRegion(page,threats,new Rect(.52f,0,.48f,1));
        PlaceRegion(page,page.illustration,new Rect(0,0,1,.43f));
        PlaceRegion(page,page.description,new Rect(.01f,.44f,.98f,.37f));
        UnderTheCoversSlice.SetType(page.description,false,26,TextAlignmentOptions.TopLeft);
        var heading = threats.Find("Heading").GetComponent<TMP_Text>();
        heading.text = "Listen in the dark";
        PlaceRegion(page,heading,new Rect(0,0,1,.16f));
        PlaceRegion(page,hint,new Rect(0,.17f,1,.83f));
        UnderTheCoversSlice.SetType(hint,false,25,TextAlignmentOptions.TopLeft);
        PlaceRegion(page,page.status,new Rect(.235f,.835f,.24f,.15f));
    }
}
