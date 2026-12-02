using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static partial class UnderTheCoversExpansion
{
    [MenuItem("Tools/Way Over Bedtime/Under the Covers/Author encounter interface")]
    public static void AuthorEncounterInterface()
    {
        if (EditorApplication.isPlaying) throw new System.InvalidOperationException("Exit Play Mode before authoring.");
        Edit(Runtime+"PreparationPanel.prefab",root => Countdown(root.GetComponent<UiPreparationView>()));
        Edit(Artwork+"Prefabs/Pause.prefab",root => PauseSheet(root.GetComponent<UiPageView>()));
        Edit(Runtime+"Confirmation.prefab",root => ConfirmationSheet(root.GetComponent<UiPageView>()));
        string original = EditorSceneManager.GetActiveScene().path;
        foreach (string sceneName in new[]{"GameScene","Night2Scene","Night3Scene"})
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/"+sceneName+".unity");
            var spill = Object.FindFirstObjectByType<PhoneLightBinding>(FindObjectsInactive.Include).GetComponent<SpriteRenderer>();
            var surface = Object.FindFirstObjectByType<PhoneScreenSurface>(FindObjectsInactive.Include);
            // Light falls on the blanket, behind both the raised glass and the actors on it.
            spill.sortingOrder = surface.transform.Find("GameBg").GetComponent<SpriteRenderer>().sortingOrder - 1;
            EditorUtility.SetDirty(spill);
            var hud = Object.FindFirstObjectByType<NightHudPresenter>(FindObjectsInactive.Include);
            var header = (RectTransform)hud.counter.transform.parent;
            // The lane game draws new rows at the top of the glass. Keep the readout on the bezel.
            header.sizeDelta = new Vector2(552,36);
            header.localPosition = new Vector3(surface.center.x,surface.center.y + surface.size.y*.585f,0);
            header.GetComponent<Canvas>().sortingOrder = surface.GetComponentInParent<PlayerVisualScript>().GetComponent<SpriteRenderer>().sortingOrder + 1;
            var paper = header.Find("Paper").GetComponent<Image>();
            paper.sprite = Sprite("TabRule");
            paper.color = new Color(.18f,.14f,.10f,.75f);
            UnderTheCoversSlice.Box(paper.rectTransform,new Rect(.025f,.89f,.95f,.035f));
            UnderTheCoversSlice.Box(hud.counter.rectTransform,new Rect(.035f,0,.57f,.85f));
            UnderTheCoversSlice.Box(hud.readiness.rectTransform,new Rect(.63f,0,.33f,.85f));
            UnderTheCoversSlice.SetType(hud.counter,false,27,TextAlignmentOptions.MidlineLeft);
            FontOnly(hud.counter,UiTheme.Production.semiboldFont);
            UnderTheCoversSlice.SetType(hud.readiness,true,26,TextAlignmentOptions.MidlineRight);
            foreach (var label in new[]{hud.counter,hud.readiness})
            {
                label.color = UiTheme.Production.ink;
                label.GetComponent<UiText>().enabled = false; // World-space type follows the original glass.
            }
            if (hud.health != null)
            {
                var health = hud.health.transform;
                var p = health.localPosition;
                health.localPosition = new Vector3(p.x,surface.center.y + surface.size.y*.47f,p.z);
            }
            TerminalArt(Object.FindFirstObjectByType<DefeatPresentation>(FindObjectsInactive.Include));
            var prep = Object.FindFirstObjectByType<UiPreparationView>(FindObjectsInactive.Include);
            var rect = (RectTransform)prep.transform;
            CenterCountdown(rect);
            PrefabUtility.RecordPrefabInstancePropertyModifications(rect);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
        if (!string.IsNullOrEmpty(original)) EditorSceneManager.OpenScene(original);
        AssetDatabase.SaveAssets();
    }

    private static void TerminalArt(DefeatPresentation defeat)
    {
        var page = defeat.overlay.GetComponent<UiPageView>();
        var room = page.transform.Find("TerminalMoonlight").GetComponent<Image>();
        if (!room.GetComponent<UiRoomBackdrop>()) room.gameObject.AddComponent<UiRoomBackdrop>();
        room.color = new Color(.48f, .54f, .63f, 1);
        var header = defeat.heading.transform.parent;
        // Frame the lettering against the same room coordinates as the portrait.
        // The journal's capped text width would wrap a wide phone like a tablet.
        header.SetParent(page.transform, false);
        PlaceRegion(page, header, new Rect(.035f, .25f, .30f, .39f),
            new Rect(.025f, .18f, .35f, .52f));
        PlaceRegion(page, defeat.heading, new Rect(0, 0, 1, 1));
        var portraits = new[] { "MotherPortrait", "FatherPortrait", "ShadowPortrait" };
        for (int i = 0; i < defeat.variants.Length; i++)
        {
            var variant = (RectTransform)defeat.variants[i].transform;
            // A scene-owned prefab instance remains independently editable.
            variant.SetParent(page.transform, false);
            variant.SetSiblingIndex(room.transform.GetSiblingIndex() + 1);
            bool portrait = i < portraits.Length;
            UnderTheCoversSlice.Box(variant, portrait ? new Rect(.39f,-.035f,.655f,1.10f)
                : new Rect(.50f,.28f,.49f,.58f));
            if (i == 2)
            {
                // Shadow's crown and shoulder continue beyond the room. Align the
                // right eye to the safe edge as the square portrait follows room height.
                variant.pivot = new Vector2(.76f, .5f);
                UnderTheCoversSlice.Box(variant, new Rect(.93f, -.035f, 0, 1.10f));
                var crop = variant.GetComponent<AspectRatioFitter>() ?? variant.gameObject.AddComponent<AspectRatioFitter>();
                crop.aspectRatio = 1;
                crop.aspectMode = AspectRatioFitter.AspectMode.HeightControlsWidth;
                PrefabUtility.RecordPrefabInstancePropertyModifications(crop);
            }
            var image = Descendant(variant, "OutcomeIllustration").GetComponent<Image>();
            if (portrait)
            {
                image.sprite = Sprite(portraits[i]);
                if (!image.GetComponent<UiPortraitEdges>()) image.gameObject.AddComponent<UiPortraitEdges>();
            }
            image.rectTransform.pivot = portrait ? new Vector2(1, 0) : new Vector2(.5f, .5f);
            UiFactory.Stretch(image.rectTransform);
            image.preserveAspect = true;
            image.raycastTarget = false;
            foreach (var changed in new Component[] {variant, image, image.rectTransform})
                PrefabUtility.RecordPrefabInstancePropertyModifications(changed);
        }
    }

    private static void CenterCountdown(RectTransform rect)
    {
        rect.pivot = new Vector2(.5f,.5f);
        UnderTheCoversSlice.Box(rect,new Rect(.18f,.19f,.64f,.59f));
    }

    private static void Countdown(UiPreparationView view)
    {
        var stack = view.GetComponent<VerticalLayoutGroup>();
        if (stack != null) Object.DestroyImmediate(stack);
        CenterCountdown((RectTransform)view.transform);
        UnderTheCoversSlice.Box(view.heading.rectTransform,new Rect(0,0,1,.22f));
        UnderTheCoversSlice.Box(view.count.rectTransform,new Rect(0,.22f,1,.51f));
        UnderTheCoversSlice.Box(view.hint.rectTransform,new Rect(0,.75f,1,.25f));
        UnderTheCoversSlice.SetType(view.heading,true,38,TextAlignmentOptions.Center,26);
        UnderTheCoversSlice.SetType(view.count,true,114,TextAlignmentOptions.Center,62);
        UnderTheCoversSlice.SetType(view.hint,false,25,TextAlignmentOptions.Center,22);
        view.hint.text = "";
        view.hint.gameObject.SetActive(false);
        if (view.transform.Find("CountRule") == null)
            Layer(view.transform,"CountRule","TabRule",new Rect(.39f,.735f,.22f,.008f),0);
    }

    private static void PauseSheet(UiPageView page)
    {
        var actions = Descendant(page,"Actions");
        var grid = actions.GetComponent<GridLayoutGroup>();
        var adaptive = page.GetComponent<UiAdaptivePage>();
        adaptive.footer = null;
        adaptive.normalMaximum = 880;
        if (grid != null) Object.DestroyImmediate(grid);
        PlaceRegion(page,Descendant(page,"ScreenFrame"),new Rect(0,.035f,1,.93f));
        PlaceRegion(page,Descendant(page,"ModalPaper"),new Rect(.17f,-.005f,.66f,.98f),new Rect(.02f,-.05f,.96f,1.05f));
        PlaceRegion(page,page.title,new Rect(.15f,.09f,.70f,.16f));
        PlaceRegion(page,page.primary,new Rect(.30f,.255f,.40f,.196f));
        PlaceRegion(page,actions,new Rect(.17f,.469f,.66f,.45f),new Rect(.06f,.469f,.88f,.45f));
        PlaceRegion(page,Descendant(actions,"Help"),new Rect(.04f,0,.435f,.42f));
        PlaceRegion(page,Descendant(actions,"Settings"),new Rect(.525f,0,.435f,.42f));
        PlaceRegion(page,Descendant(actions,"Retry"),new Rect(.04f,.55f,.435f,.42f));
        PlaceRegion(page,page.back,new Rect(.525f,.55f,.435f,.42f));
        if (actions.Find("ChoiceRule") == null)
            Layer(actions,"ChoiceRule","TabRule",new Rect(.095f,.478f,.81f,.012f),0);
        foreach (var action in new[]{Descendant(actions,"Retry"),page.back.transform})
        {
            action.Find("ActionSlip").GetComponent<Image>().sprite = Sprite("SecondarySlip");
            action.GetComponentInChildren<TMP_Text>(true).color = UiTheme.Production.error;
        }
    }

    [MenuItem("Tools/Way Over Bedtime/Under the Covers/Author notices")]
    public static void AuthorNotices()
    {
        if (EditorApplication.isPlaying) throw new System.InvalidOperationException("Exit Play Mode before authoring.");
        var template = AssetDatabase.LoadAssetAtPath<GameObject>(Runtime+"Confirmation.prefab");
        foreach (bool waiting in new[]{false,true})
        {
            string path = Runtime + (waiting ? "WaitingNote" : "Notice") + ".prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null)
            {
                var preview = EditorSceneManager.NewPreviewScene();
                try
                {
                    var instance = (GameObject)PrefabUtility.InstantiatePrefab(template,preview);
                    PrefabUtility.SaveAsPrefabAsset(instance,path);
                }
                finally { EditorSceneManager.ClosePreviewScene(preview); }
            }
            Edit(path,root =>
            {
                var page = root.GetComponent<UiPageView>();
                var frame = Descendant(page,"ScreenFrame");
                var adaptive = page.GetComponent<UiAdaptivePage>();
                adaptive.normalMaximum = waiting ? 620 : 705;
                PlaceRegion(page,frame,waiting ? new Rect(0,.34f,1,.32f) : new Rect(0,.255f,1,.49f),
                    waiting ? new Rect(0,.20f,1,.60f) : new Rect(0,.075f,1,.85f));
                Descendant(page,"ModalPaper").gameObject.SetActive(false);
                var stockBounds = new Rect(-.065f,-.09f,1.13f,1.18f);
                var stock = frame.Find("NoteStock") as RectTransform;
                if (stock == null) Layer(frame,"NoteStock","TornFolio",stockBounds,0);
                else UnderTheCoversSlice.Box(stock,stockBounds);
                PlaceRegion(page,Descendant(page,"Header"),waiting ? new Rect(.06f,.05f,.88f,.34f) : new Rect(.06f,.035f,.88f,.24f));
                PlaceRegion(page,page.content,waiting ? new Rect(.075f,.42f,.85f,.50f) : new Rect(.075f,.30f,.85f,.36f));
                PlaceRegion(page,page.primary.transform.parent,new Rect(.065f,.695f,.87f,.27f));
                PlaceRegion(page,page.primary,new Rect(.29f,0,.42f,1));
                page.back.gameObject.SetActive(false);
                page.primary.gameObject.SetActive(!waiting);
                page.title.text = waiting ? "Connecting" : "Saved progress";
                page.description.text = waiting ? "Fetching tonight’s fastest times…" : "Recovered your saved progress.";
                page.primary.GetComponentInChildren<TMP_Text>(true).text = "OK";
            });
        }
        AssetDatabase.SaveAssets();
    }

    private static void ConfirmationSheet(UiPageView page)
    {
        FreeFooter(page);
        var frame = Descendant(page,"ScreenFrame");
        var adaptive = page.GetComponent<UiAdaptivePage>();
        PlaceRegion(page,frame,new Rect(.14f,.16f,.72f,.68f),new Rect(.03f,.04f,.94f,.92f));
        adaptive.normalMaximum = 795;
        PlaceRegion(page,Descendant(page,"ModalPaper"),new Rect(.14f,.105f,.72f,.78f),new Rect(.015f,-.06f,.97f,1.04f));
        PlaceRegion(page,Descendant(page,"Header"),new Rect(.055f,.04f,.89f,.24f));
        PlaceRegion(page,page.title,new Rect(0,0,1,1));
        UnderTheCoversSlice.SetType(page.title,true,45,TextAlignmentOptions.Center,30);
        PlaceRegion(page,page.content,new Rect(.06f,.31f,.88f,.39f));
        var reader = page.content.Find("DialogReading") as RectTransform;
        if (reader == null)
        {
            var scroll = UiFactory.Scroll(page.content,"DialogReading",out var content);
            reader = (RectTransform)scroll.transform;
            page.description.transform.SetParent(content,false);
            adaptive.regions = adaptive.regions.Where(rule => rule.rect != page.description.rectTransform).ToArray();
            LedgerScrollbar(reader);
        }
        UiFactory.Stretch(reader);
        UnderTheCoversSlice.SetType(page.description,false,27,TextAlignmentOptions.TopLeft,23);
        PlaceRegion(page,page.primary.transform.parent,new Rect(.065f,.72f,.87f,.25f));
        PlaceRegion(page,page.back,new Rect(0,0,.44f,1));
        PlaceRegion(page,page.primary,new Rect(.53f,0,.47f,1));
        page.consequenceStock = page.primary.transform.Find("ActionSlip").GetComponent<Image>();
    }
}
