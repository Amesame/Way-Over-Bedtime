using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static partial class UnderTheCoversExpansion
{
    [MenuItem("Tools/Way Over Bedtime/Under the Covers/Author full canvas room art")]
    public static void AuthorRoomBackdrops()
    {
        if (EditorApplication.isPlaying) throw new System.InvalidOperationException("Exit Play Mode before authoring.");
        foreach (var prefab in new[] {"MetaViews","GameplayMetaViews","Guidance","NightBriefing","ResultShell"})
            Edit(Runtime + prefab + ".prefab", root =>
            {
                foreach (var image in root.GetComponentsInChildren<Image>(true))
                {
                    if (image.name != "UnderTheCoversArtwork" && image.name != "IllustratedRoom" && image.name != "DawnRoom") continue;
                    if (!image.GetComponent<UiRoomBackdrop>()) image.gameObject.AddComponent<UiRoomBackdrop>();
                }
            });
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Tools/Way Over Bedtime/Under the Covers/Author result presentation")]
    public static void AuthorResultPresentation()
    {
        if (EditorApplication.isPlaying) throw new System.InvalidOperationException("Exit Play Mode before authoring.");
        foreach (var name in new[] {"MotherPortrait","FatherPortrait","ShadowPortrait"})
            UnderTheCoversSlice.ImportSprite(name);
        Edit(Runtime + "ResultShell.prefab", root => ResultSpread(root.GetComponent<RunResultPresenter>()));
        AssetDatabase.SaveAssets();
    }

    private static void ResultSpread(RunResultPresenter result)
    {
        var page = result.view;
        var adaptive = page.GetComponent<UiAdaptivePage>();
        var art = Descendant(page, "Artwork");
        art.SetParent(page.transform, false);
        var note = Descendant(page,"RunNote");
        result.scorePaper = note.gameObject;
        // The sprite border keeps its deep tear outside the text column at every scale.
        var paper = note.GetComponent<Image>();
        paper.type = Image.Type.Sliced;
        paper.pixelsPerUnitMultiplier = 7;
        art.SetSiblingIndex(result.dawnArtwork.transform.GetSiblingIndex()+1);
        PlaceRegion(page,art,new Rect(.43f,-.06f,.59f,1.12f),new Rect(.56f,-.02f,.46f,1.07f));
        PlaceRegion(page,note,new Rect(.025f,.018f,.545f,.787f),new Rect(.01f,.004f,.68f,.765f));
        for (int i=0; i<result.variants.Length; i++)
        {
            var variant = result.variants[i].transform;
            var image = Descendant(variant,"OutcomeIllustration").GetComponent<Image>();
            UnderTheCoversSlice.Box((RectTransform)variant,new Rect(0,0,1,1));
            if (i < 3)
            {
                DawnFigures(variant, image, i);
                continue;
            }
            bool portrait = i >= 3 && i <= 5;
            if (portrait)
            {
                image.sprite = Sprite(new[]{"MotherPortrait","FatherPortrait","ShadowPortrait"}[i-3]);
                if (!image.GetComponent<UiPortraitEdges>()) image.gameObject.AddComponent<UiPortraitEdges>();
            }
            image.rectTransform.pivot = new Vector2(.5f,portrait ? 0 : .5f);
            var vignette = new Rect(.19f,.32f,.76f,.46f);
            UnderTheCoversSlice.Box(image.rectTransform,portrait ? new Rect(i == 3 ? .135f : 0,0,1,1) : vignette);
            image.preserveAspect = true;
            image.raycastTarget = false;
        }
        adaptive.normalMaximum = 1360;
        PlaceRegion(page,Descendant(page,"ScreenFrame"),new Rect(0,.01f,1,.98f));
        PlaceRegion(page,Descendant(page,"Header"),new Rect(.05f,.047f,.48f,.217f),new Rect(.04f,0,.62f,.25f));
        PlaceRegion(page,page.kicker,new Rect(.018f,.07f,.90f,.33f), new Rect(.018f,-.018f,.90f,.48f));
        PlaceRegion(page,page.title,new Rect(.012f,.40f,.98f,.60f), new Rect(.012f,.448f,.98f,.54f));
        UnderTheCoversSlice.SetType(page.title,true,56,TextAlignmentOptions.MidlineLeft,33);
        UnderTheCoversSlice.SetType(page.kicker,false,26,TextAlignmentOptions.MidlineLeft,22);
        page.kicker.color = UiTheme.Production.lamplight;
        PlaceRegion(page,Descendant(page,"HandRuledHeader"),new Rect(.072f,.139f,.17f,.009f));
        PlaceRegion(page,page.content,new Rect(.06f,.273f,.47f,.515f),new Rect(.045f,.24f,.56f,.49f));
        var empty = result.emptyState.GetComponentInChildren<TMP_Text>(true);
        empty.text = "Choose a night to begin.";
        UnderTheCoversSlice.SetType(empty,false,28,TextAlignmentOptions.TopLeft,24);
        PlaceRegion(page,empty,new Rect(0,.04f,1,.92f));
        PlaceRegion(page,result.composition.transform,new Rect(0,0,1,1));
        PlaceRegion(page,Descendant(page,"Summary"),new Rect(0,0,1,1));
        PlaceRegion(page,result.noteStats.transform,new Rect(0,0,.83f,.51f));
        var ledger = result.noteStats.transform;
        PlaceRegion(page,result.noteGame,new Rect(0,0,1,.32f));
        PlaceRegion(page,Descendant(ledger,"TimeLabel"),new Rect(0,.34f,.56f,.30f));
        PlaceRegion(page,result.noteTime,new Rect(.59f,.34f,.41f,.30f));
        PlaceRegion(page,result.noteObjective,new Rect(0,.66f,.56f,.31f));
        PlaceRegion(page,result.noteProgress,new Rect(.59f,.66f,.41f,.31f));
        PlaceRegion(page,page.status,new Rect(0,.531f,1,.18f));
        UnderTheCoversSlice.SetType(page.status,false,24,TextAlignmentOptions.TopLeft,20);
        var summary = page.status.transform.parent;
        if (result.resultHint == null) result.resultHint = UiFactory.Text(summary,"CauseHint","");
        UnderTheCoversSlice.SetType(result.resultHint,false,24,TextAlignmentOptions.TopLeft,20);
        PlaceRegion(page,result.resultHint,new Rect(0,.71f,1,.29f));
        if (!adaptive.normalOnly.Contains(result.resultHint.gameObject))
            adaptive.normalOnly = adaptive.normalOnly.Append(result.resultHint.gameObject).ToArray();
        adaptive.illustratedLabels = new[]{page.title,result.noteGame,result.noteTime,result.noteObjective,result.noteProgress,result.resultHint,page.status};
        var reader = result.enlargedSummary != null ? result.enlargedSummary.GetComponentInParent<ScrollRect>(true) : null;
        if (reader != null)
        {
            LedgerScrollbar((RectTransform)reader.transform);
            // The whole sheet accepts a reading swipe. The folded tab indicates
            // reading position without intercepting that swipe at the outer edge.
            reader.verticalScrollbar.interactable = false;
            reader.verticalScrollbar.navigation = new Navigation { mode = Navigation.Mode.None };
            reader.verticalScrollbar.GetComponent<Image>().raycastTarget = false;
        }
        FreeFooter(page);
        PlaceRegion(page,page.primary.transform.parent,new Rect(.035f,.82f,.93f,.17f),new Rect(.01f,.805f,.98f,.19f));
        PlaceRegion(page,page.primary,new Rect(0,0,.249f,.92f),new Rect(.005f,0,.254f,1));
        PlaceRegion(page,result.choose,new Rect(.27f,.07f,.20f,.78f),new Rect(.268f,0,.178f,1));
        foreach (var action in new[]{result.help,result.replay})
            PlaceRegion(page,action,new Rect(.49f,.07f,.23f,.78f),new Rect(.457f,0,.265f,1));
        foreach (var action in new[]{result.submit,result.retrySave})
            PlaceRegion(page,action,new Rect(.735f,.07f,.26f,.78f),new Rect(.732f,0,.264f,1));
        foreach (var action in new[]{result.choose,result.help,result.replay,result.submit,result.retrySave})
            action.transform.Find("ActionSlip").GetComponent<Image>().sprite = Sprite("SecondarySlip");
    }

    // Paper figures on the sunlit quilt. The window stays visible above their silhouettes.
    private static void DawnFigures(Transform variant, Image lead, int chapter)
    {
        var detail = variant.Find("Dawn companion");
        var companion = detail != null ? detail.GetComponent<Image>() :
            UiFactory.Rect(variant,"Dawn companion").gameObject.AddComponent<Image>();
        companion.transform.SetAsFirstSibling();
        switch (chapter)
        {
            case 0:
                SetDawnFigure(lead,"rabbit-idle-v01",new Rect(.20f,.46f,.31f,.30f));
                SetDawnFigure(companion,"panda-defeated-v01",new Rect(.43f,.56f,.26f,.23f));
                break;
            case 1:
                SetDawnFigure(lead,"panda-airborne-v01",new Rect(.19f,.41f,.34f,.29f));
                SetDawnFigure(companion,"jump-obstacle-v01",new Rect(.19f,.61f,.27f,.16f));
                break;
            default:
                SetDawnFigure(lead,"panda-lane-run-v01",new Rect(.205f,.48f,.33f,.29f));
                SetDawnFigure(companion,"lane-obstacle-v01",new Rect(.095f,.62f,.18f,.14f));
                break;
        }
    }

    private static void SetDawnFigure(Image image, string sprite, Rect bounds)
    {
        image.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Artwork+"Minigames/"+sprite+".png");
        UnderTheCoversSlice.Box(image.rectTransform,bounds);
        image.color = new Color(1,.93f,.83f);
        image.preserveAspect = true;
        image.raycastTarget = false;
        var edge = image.GetComponent<Outline>() ?? image.gameObject.AddComponent<Outline>();
        edge.effectColor = new Color(.98f,.82f,.63f,.92f);
        edge.effectDistance = new Vector2(1.6f,-1.6f);
    }
}
