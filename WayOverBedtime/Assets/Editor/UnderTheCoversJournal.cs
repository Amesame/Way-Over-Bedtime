using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static partial class UnderTheCoversExpansion
{
    [MenuItem("Tools/Way Over Bedtime/Under the Covers/Author journal spreads")]
    public static void AuthorJournalSpreads()
    {
        if (EditorApplication.isPlaying) throw new System.InvalidOperationException("Exit Play Mode before authoring.");
        Edit(Runtime + "MetaViews.prefab", root =>
        {
            var views = root.GetComponent<MetaMenuView>();
            JournalFrame(views.records);
            JournalFrame(views.leaderboard);
            CampaignSpread(views);
            BoardSpread(views);
        });
        AssetDatabase.SaveAssets();
    }

    private static void JournalFrame(UiPageView page)
    {
        FreeFooter(page);
        var frame = Descendant(page,"ScreenFrame");
        var adaptive = page.GetComponent<UiAdaptivePage>();
        adaptive.normalMaximum = 1320;
        PlaceRegion(page,frame,new Rect(0,.015f,1,.97f));
        PlaceRegion(page,Descendant(page,"Header"),new Rect(.03f,.225f,.24f,.38f),new Rect(.035f,0,.93f,.14f));
        PlaceRegion(page,page.title,new Rect(0,0,1,.54f),new Rect(0,0,1,1));
        PlaceRegion(page,page.description,new Rect(.01f,.53f,.98f,.47f));
        page.description.text = page.name == "RecordsPanel" ? "Saved on this device" : "Standard mode\nFastest first";
        UnderTheCoversSlice.SetType(page.description,false,24,TextAlignmentOptions.TopLeft,21);
        if (!adaptive.normalOnly.Contains(page.description.gameObject))
            adaptive.normalOnly = adaptive.normalOnly.Append(page.description.gameObject).ToArray();
        page.description.gameObject.SetActive(true);
        UnderTheCoversSlice.SetType(page.title,true,48,TextAlignmentOptions.MidlineLeft,32);
        var tabs = page.GetComponentInChildren<UiSectionTabs>(true);
        tabs.transform.SetParent(frame,false);
        PlaceRegion(page,tabs,new Rect(.295f,.012f,.685f,.18f),new Rect(.025f,.145f,.95f,.175f));
        PlaceRegion(page,Descendant(page,"HandRuledHeader"),new Rect(.057f,.421f,.17f,.006f),new Rect(.06f,.327f,.88f,.006f));
        PlaceRegion(page,page.content,new Rect(.282f,.22f,.689f,.58f),new Rect(.04f,.334f,.92f,.458f));
        PlaceRegion(page,page.back.transform.parent,new Rect(.035f,.815f,.93f,.18f));
        PlaceRegion(page,page.back,new Rect(0,0,.22f,1));
        var folio = Descendant(page,page.name == "RecordsPanel" ? "NotebookFolio" : "LeaderboardLedger");
        PlaceRegion(page,folio,new Rect(.249f,-.16f,.755f,1.0f),new Rect(.01f,-.10f,.98f,.95f));
        foreach (var section in tabs.sections)
            PlaceRegion(page,section.transform,new Rect(0,0,1,1));
    }

    private static void CampaignSpread(MetaMenuView views)
    {
        var page = views.records;
        var adaptive = page.GetComponent<UiAdaptivePage>();
        for (int i=0; i<views.campaignViews.Length; i++)
        {
            var entry = views.campaignViews[i];
            var number = views.campaignEntries[i];
            var illustration = Descendant(entry,"ArchiveIllustration").GetComponent<Image>();
            PlaceRegion(page,entry,new Rect(.02f,i/3f,.96f,.325f),new Rect(.025f,0,.95f,1));
            PlaceRegion(page,illustration,new Rect(.002f,0,.116f,.91f),new Rect(0,.08f,.24f,.80f));
            adaptive.normalOnly = adaptive.normalOnly.Where(item => item != illustration.gameObject).ToArray();
            illustration.gameObject.SetActive(true);
            PlaceRegion(page,number,new Rect(.14f,.015f,.38f,.41f),new Rect(.27f,0,.72f,.26f));
            PlaceRegion(page,entry.chapterTitle,new Rect(.14f,.40f,.55f,.54f),new Rect(.27f,.26f,.72f,.29f));
            PlaceRegion(page,entry.stateIcon,new Rect(.69f,.075f,.040f,.34f),new Rect(.27f,.59f,.045f,.23f));
            PlaceRegion(page,entry.state,new Rect(.738f,0,.26f,.48f),new Rect(.325f,.54f,.25f,.34f));
            PlaceRegion(page,entry.best,new Rect(.738f,.46f,.26f,.48f),new Rect(.59f,.54f,.40f,.34f));
            UnderTheCoversSlice.SetType(number,false,22,TextAlignmentOptions.MidlineLeft,22);
            UnderTheCoversSlice.SetType(entry.chapterTitle,true,34,TextAlignmentOptions.MidlineLeft,29);
            UnderTheCoversSlice.SetType(entry.state,false,25,TextAlignmentOptions.MidlineLeft,21);
            UnderTheCoversSlice.SetType(entry.best,false,25,TextAlignmentOptions.MidlineLeft,21);
            if (entry.transform.Find("EntryRule") == null)
                Layer(entry.transform,"EntryRule","TabRule",new Rect(.13f,.972f,.86f,.015f),0).color = new Color(1,.84f,.66f,.62f);
        }
        adaptive.illustratedLabels = views.campaignViews.SelectMany(e => new[]{e.chapterTitle,e.best}).ToArray();
        var pager = page.GetComponentInChildren<UiEntryPager>(true);
        // Keep the pager inside Campaign so changing tab dismisses its controls.
        PlaceRegion(page,pager,new Rect(.32f,1.04f,.68f,.30f),new Rect(.32f,1.055f,.68f,.36f));
        var history = Descendant(page,"HistoryList");
        PlaceRegion(page,history,new Rect(.03f,0,.94f,.99f));
        views.emptyHistoryArtwork = EmptyEntry(page,views.recordRows,"EmptyHistoryInk","Your first night", "Finish a night to record its time and outcome.", out _,out _);
        PlaceRegion(page,views.achievements,new Rect(.03f,0,.94f,.16f),new Rect(.015f,0,.97f,.25f));
        for (int i=0; i<views.badgeStamps.Length; i++)
        {
            var stamp = views.badgeStamps[i];
            var card = stamp.transform.parent;
            PlaceRegion(page,card,new Rect(.03f+i*.49f,.22f,.46f,.69f),new Rect(.015f,.26f+i*.37f,.97f,.36f));
            PlaceRegion(page,stamp,new Rect(0,.04f,.36f,.85f),new Rect(0,.02f,.13f,.96f));
            var title = Descendant(card,"BadgeTitle").GetComponent<TMP_Text>();
            PlaceRegion(page,title,new Rect(.39f,.13f,.61f,.31f),new Rect(.14f,0,.34f,1));
            PlaceRegion(page,views.badgeStates[i],new Rect(.39f,.43f,.61f,.50f),new Rect(.50f,0,.50f,1));
            UnderTheCoversSlice.SetType(title,true,32,TextAlignmentOptions.Center,23);
        }
    }

    private static void BoardSpread(MetaMenuView views)
    {
        var page = views.leaderboard;
        var rank = Descendant(page,"RankingsPage");
        var tabs = Descendant(rank,"NightTabs");
        var group = tabs.GetComponent<HorizontalLayoutGroup>();
        if (group != null) Object.DestroyImmediate(group);
        PlaceRegion(page,tabs,new Rect(0,.01f,.20f,.98f),new Rect(0,0,.24f,1));
        for (int i=0; i<views.nightTabs.Length; i++)
        {
            var button = views.nightTabs[i];
            PlaceRegion(page,button,new Rect(.01f,i/3f,.98f,.325f));
            button.transform.Find("ActionSlip").gameObject.SetActive(false);
        }
        PlaceRegion(page,Descendant(rank,"RankingRegion"),new Rect(.235f,0,.765f,1),new Rect(.26f,0,.74f,1));
        views.emptyRankArtwork = EmptyEntry(page,views.boardRows,"EmptyRankInk","Night 1 rankings","Refresh to read the times for this night.",out views.rankEmptyTitle,out views.rankEmptyDetail);
        ScrollMessage(views.boardRows,page.status);
        var submissions = Descendant(page,"SubmissionsPage");
        PlaceRegion(page,Descendant(submissions,"SubmissionRegion"),new Rect(.035f,0,.93f,.99f));
        views.emptySubmissionArtwork = EmptyEntry(page,views.pendingRows,"EmptySubmissionInk","No times submitted","Finish a night to add a public time.",out _,out _);
        if (views.submissionStatus == null)
            views.submissionStatus = UiFactory.Text(views.pendingRows.parent,"SubmissionStatus","",25);
        ScrollMessage(views.pendingRows,views.submissionStatus);
        views.boardTabs = page.GetComponentInChildren<UiSectionTabs>(true);
        foreach (var action in new[]{views.refresh,views.submit})
        {
            action.transform.SetParent(action == views.refresh ? rank : submissions,false);
            PlaceRegion(page,action,new Rect(.70f,1.033f,.30f,.30f),new Rect(.65f,1.052f,.35f,.37f));
            action.transform.Find("ActionSlip").GetComponent<Image>().sprite = Sprite("SecondarySlip");
        }
        var account = Descendant(page,"AccountPage");
        PlaceRegion(page,account,new Rect(.06f,.06f,.88f,.88f),new Rect(.03f,0,.94f,1));
        // Scroll long service replies and nicknames independently of the field and submit action.
        var feedback = account.Find("GuestExplanation") as RectTransform;
        if (feedback == null)
        {
            var scroll = UiFactory.Scroll(account,"GuestExplanation",out var content);
            feedback = (RectTransform)scroll.transform;
            views.guest.transform.SetParent(content,false);
            var adaptive = page.GetComponent<UiAdaptivePage>();
            adaptive.regions = adaptive.regions.Where(rule => rule.rect != views.guest.rectTransform).ToArray();
            LedgerScrollbar(feedback);
        }
        PlaceRegion(page,feedback,new Rect(.02f,.08f,.96f,.43f),new Rect(.02f,0,.96f,.55f));
        var layout = page.GetComponent<UiAdaptivePage>();
        for (int i=0; i<layout.regions.Length; i++)
            if (layout.regions[i].rect == feedback)
            {
                layout.regions[i].movesForKeyboard = true;
                layout.regions[i].keyboard = new Vector4(.03f,.54f,.94f,.44f);
            }
        UnderTheCoversSlice.SetType(views.guest,false,30,TextAlignmentOptions.MidlineLeft,23);
        PlaceRegion(page,views.nickname,new Rect(.02f,.54f,.53f,.36f));
        PlaceRegion(page,views.register,new Rect(.60f,.54f,.38f,.36f));
        PlaceRegion(page,views.deleteGuest,new Rect(.02f,.54f,.48f,.36f));
    }

    // Static empty pages live in the same scroll layout as populated rows and feedback.
    private static GameObject EmptyEntry(UiPageView page,RectTransform rows,string markName,string title,string detail,out TMP_Text heading,out TMP_Text copy)
    {
        var parent = rows.parent;
        var mark = Descendant(page,markName).GetComponent<Image>();
        var spread = parent.Find("EmptyEntry") as RectTransform;
        if (spread == null)
        {
            spread = UiFactory.Row(parent,"EmptyEntry",26);
            spread.SetSiblingIndex(rows.GetSiblingIndex());
            var group = spread.GetComponent<HorizontalLayoutGroup>();
            group.padding = new RectOffset(18,18,20,16);
            group.childAlignment = TextAnchor.MiddleLeft;
            mark.transform.SetParent(spread,false);
            UiFactory.Layout(mark.gameObject,116,110);
            var captions = UiFactory.Stack(spread,"Inscription",0,5);
            UiFactory.Layout(captions.gameObject,-1,0,1);
            UiFactory.Text(captions,"Heading",title,34,true);
            UiFactory.Text(captions,"Detail",detail,26);
        }
        var layout = spread.GetComponent<HorizontalLayoutGroup>();
        layout.childForceExpandWidth = false;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.padding = new RectOffset(25,20,30,25);
        heading = Descendant(spread,"Heading").GetComponent<TMP_Text>();
        copy = Descendant(spread,"Detail").GetComponent<TMP_Text>();
        heading.color = UiTheme.Production.lamplight;
        mark.color = new Color(.93f,.80f,.64f,.85f);
        return spread.gameObject;
    }

    private static void ScrollMessage(RectTransform rows,TMP_Text message)
    {
        message.transform.SetParent(rows.parent,false);
        message.transform.SetAsFirstSibling();
        UnderTheCoversSlice.SetType(message,false,25,TextAlignmentOptions.MidlineLeft,22);
        message.color = UiTheme.Production.lamplight;
        message.gameObject.SetActive(false);
    }
}
