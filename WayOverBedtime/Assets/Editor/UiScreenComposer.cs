using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Author fixed screen regions after building view references. Only data regions scroll.</summary>
public static class UiScreenComposer
{
    static void RemoveLayout(Transform root)
    {
        foreach(var c in root.GetComponents<LayoutGroup>()) Object.DestroyImmediate(c);
        foreach(var c in root.GetComponents<ContentSizeFitter>()) Object.DestroyImmediate(c);
    }
    static RectTransform Box(Transform parent,string name,float x,float y,float w,float h)
    { var rect=UiFactory.Rect(parent,name); Place(rect,x,y,w,h); return rect; }
    static void Place(Component target,float x,float y,float w,float h)
    {
        var rect=target.transform as RectTransform;
        rect.anchorMin=new Vector2(x,y); rect.anchorMax=new Vector2(x+w,y+h); rect.offsetMin=rect.offsetMax=Vector2.zero;
    }
    static void Move(Component item,Transform parent,float x,float y,float w,float h)
    { item.transform.SetParent(parent,false); Place(item,x,y,w,h); }
    static void Center(TMP_Text text) { text.alignment=TextAlignmentOptions.Center; }
    static void FixedText(TMP_Text text,int size)
    { text.fontSize=size; var metric=text.GetComponent<UiText>(); if(metric!=null) metric.baseSize=size; }
    static Transform Find(Transform root,string name) => root.GetComponentsInChildren<Transform>(true).FirstOrDefault(x=>x.name==name);
    public static void Compose(GameObject root)
    {
        foreach(var page in root.GetComponentsInChildren<UiPageView>(true))
        {
            if(Find(page.transform,"ScreenFrame")!=null) continue;
            ComposePage(page);
            UiAdaptiveComposer.Configure(page);
        }
    }
    static RectTransform Tabs(Transform parent,string[] names,GameObject[] sections)
    {
        var row=Box(parent,"SectionTabs",0,.85f,1,.15f);
        var tabs=row.gameObject.AddComponent<UiSectionTabs>(); tabs.sections=sections;
        tabs.buttons=names.Select((name,i)=>
        { var button=UiFactory.Button(row,"Tab"+i,name); Place(button,(float)i/names.Length,0,1f/names.Length,.95f); return button; }).ToArray();
        tabs.indicators=new Image[names.Length];
        for(int i=0;i<sections.Length;i++)
        {
            sections[i].SetActive(i==0);
            tabs.indicators[i]=UiFactory.Fill(tabs.buttons[i].transform,"Selection",UiTheme.Current.lamplight);
            Place(tabs.indicators[i],.2f,0,.6f,.035f); tabs.indicators[i].gameObject.SetActive(i==0);
        }
        return row;
    }
    static RectTransform DataRegion(Transform parent,string name)
    {
        var region=Box(parent,name,0,0,1,.85f);
        UiFactory.Scroll(region,"ListScroll",out var content);
        return content;
    }
    static void ComposePage(UiPageView page)
    {
        var old=page.content;
        var frame=Box(page.transform,"ScreenFrame",.5f,.06f,0,.88f);
        frame.pivot=new Vector2(.5f,.5f); frame.gameObject.AddComponent<UiContentWidth>();
        var header=Box(frame,"Header",0,.83f,1,.17f);
        var body=Box(frame,"Body",0,.19f,1,.62f);
        var footer=Box(frame,"Actions",0,0,1,.16f);
        var children=old.Cast<Transform>().ToArray();
        foreach(var child in children) child.SetParent(body,false);
        // Titles may have been nested in the old result composition.
        Move(page.title,header,0,.45f,1,.55f); Center(page.title); FixedText(page.title,38);
        Move(page.description,header,.1f,0,.8f,.42f); Center(page.description); FixedText(page.description,24);
        Move(page.status,body,0,0,1,.12f); FixedText(page.status,22);
        if(page.name=="NightBriefing" || page.name=="ResultShell")
        {
            page.kicker=UiFactory.Text(header,"NightNumber","NIGHT 01",20);
            page.kicker.color=UiTheme.Current.lamplight; Center(page.kicker); Place(page.kicker,0,.72f,1,.28f);
            Place(page.title,0,.1f,1,.62f);
        }
        var inset=Find(page.transform,"PageInset"); if(inset!=null) Object.DestroyImmediate(inset.gameObject);
        page.content=body;
        foreach(var rule in body.GetComponentsInChildren<Image>(true).Where(x=>x.name=="LamplightRule").ToArray()) Object.DestroyImmediate(rule.gameObject);
        RemoveLayout(body);
        var actions=body.GetComponentsInChildren<Button>(true).Where(x=>x==page.primary || x==page.secondary || x==page.back ||
            new[]{"Replay","ChooseNight","RetrySave","Help","Submit","Settings","Retry"}.Contains(x.name)).ToArray();
        foreach(var action in actions) action.transform.SetParent(footer,false);
        var grid=footer.gameObject.AddComponent<GridLayoutGroup>(); grid.cellSize=new Vector2(240,58); grid.spacing=new Vector2(16,8);
        grid.constraint=GridLayoutGroup.Constraint.FixedColumnCount; grid.constraintCount=3; grid.childAlignment=TextAnchor.MiddleCenter;
        var image=page.GetComponent<Image>(); image.sprite=null; image.color=new Color(.055f,.05f,.043f,1);
        switch(page.name)
        {
            case "Home": Home(page,frame,body,footer); break;
            case "Pause": case "Confirmation":
                frame.GetComponent<UiContentWidth>().maximum=page.name=="Pause" ? 540 : 680;
                Place(frame,.5f,.13f,0,.74f); grid.constraintCount=2;
                image.color=new Color(.02f,.018f,.015f,.85f);
                if(page.name=="Pause")
                {
                    page.description.text=""; Move(page.title,frame,.1f,.8f,.8f,.12f);
                    Move(page.primary,frame,.2f,.59f,.6f,.13f); Place(footer,0,.15f,1,.31f);
                    var restart=Find(page.transform,"Retry").GetComponent<Button>(); restart.GetComponentInChildren<TMP_Text>().text="Restart";
                    page.back.GetComponentInChildren<TMP_Text>().color=UiTheme.Current.error;
                }
                else Move(page.description,body,.06f,.3f,.88f,.65f);
                break;
            case "ChooseNightPanel": Chapters(body); break;
            case "SettingsPanel": Settings(page,body); break;
            case "RecordsPanel": Records(page,body); break;
            case "LeaderboardPanel": Board(page,body); break;
            case "Help": Help(page,body); break;
            case "NightBriefing":
                var columns=Find(body,"BriefingColumns"); Move(columns,body,0,.13f,1,.87f);
                Move(page.description,Find(columns,"Objective"),0,.58f,1,.42f);
                RemoveLayout(columns); var sides=columns.Cast<Transform>().ToArray();
                for(int i=0;i<sides.Length;i++) Place(sides[i],i*.52f,0,.48f,1);
                foreach(var side in sides) { var group=side.GetComponent<VerticalLayoutGroup>(); if(group!=null) group.spacing=12; }
                var controls=columns.GetComponentsInChildren<TMP_Text>(true).First(x=>x.name=="Controls"); FixedText(controls,26);
                break;
            case "ResultShell":
                var composition=Find(body,"ResultComposition");
                var result=page.GetComponent<RunResultPresenter>(); result.composition=composition.gameObject;
                var empty=Box(body,"EmptyResult",0,0,1,1); result.emptyState=empty.gameObject; empty.gameObject.SetActive(false);
                var emptyText=UiFactory.Text(empty,"EmptyMessage","No night has been played yet\nChoose a night to begin",28);
                Place(emptyText,.1f,.1f,.8f,.8f); Center(emptyText);
                RemoveLayout(composition); Place(composition,0,.14f,1,.86f);
                var summary=Find(composition,"Summary"); var art=Find(composition,"Artwork");
                Place(summary,0,0,.49f,1); Place(art,.54f,0,.46f,1);
                Move(page.description,summary,0,.42f,.63f,.58f);
                var objective=UiFactory.Text(summary,"ObjectiveProgress","",24);
                Place(objective,.68f,.42f,.32f,.58f);
                page.GetComponent<RunResultPresenter>().objective=objective; Move(page.status,summary,0,0,1,.37f);
                RemoveLayout(summary); page.description.alignment=TextAlignmentOptions.TopLeft;
                break;
            case "DefeatSequence":
                foreach(Transform child in body) if(child!=page.status.transform) Place(child,.2f,.08f,.6f,.84f);
                break;
            default: break;
        }
    }
    static void Home(UiPageView page,RectTransform frame,RectTransform body,RectTransform footer)
    {
        page.GetComponent<Image>().color=new Color(0,0,0,.28f);
        page.description.gameObject.SetActive(false); page.status.gameObject.SetActive(false);
        var logo=Find(body,"IllustratedTitle"); Move(logo,frame,.27f,.52f,.46f,.43f);
        var play=Find(body,"PlayNightButton"); var choose=Find(body,"ChooseNightButton");
        Move(play,frame,.35f,.36f,.3f,.09f); Move(choose,frame,.35f,.25f,.3f,.09f);
        var utility=Find(body,"Utilities"); RemoveLayout(utility); Move(utility,frame,.1f,.1f,.8f,.08f);
        var items=utility.GetComponentsInChildren<Button>(true);
        for(int i=0;i<items.Length;i++) Place(items[i],i*.25f,0,.25f,1);
        var sound=UiFactory.Text(frame,"SoundRequirement","Sound required",22); Center(sound); Place(sound,.3f,.01f,.4f,.06f);
        var soundIcon=UiFactory.Fill(sound.transform,"AudioRequired",UiTheme.Current.agedPaper);
        soundIcon.sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Artwork/UI/sound-on-v01.png"); soundIcon.preserveAspect=true;
        soundIcon.rectTransform.anchorMin=soundIcon.rectTransform.anchorMax=new Vector2(.26f,.5f); soundIcon.rectTransform.sizeDelta=new Vector2(24,24);
    }
    static void Chapters(RectTransform body)
    {
        var chapters=Find(body,"Chapters"); RemoveLayout(chapters); Place(chapters,0,.15f,1,.85f);
        int index=0;
        foreach(Transform card in chapters)
        {
            RemoveLayout(card); Place(card,index++/3f,0,1f/3,.99f);
            card.GetComponent<Image>().sprite=null; card.GetComponent<Image>().color=Color.clear;
            foreach(string name in new[]{"Objective","ThreatPortraits","Threats"}) Find(card,name)?.gameObject.SetActive(false);
            string[] names={"MinigameArt","Night","ChapterTitle","Minigame","State","Best"};
            float[] ys={.61f,.51f,.32f,.23f,.10f,.01f}; float[] hs={.36f,.09f,.19f,.09f,.12f,.11f};
            for(int i=0;i<names.Length;i++) { var item=Find(card,names[i]); Place(item,.07f,ys[i],.86f,hs[i]); var text=item.GetComponent<TMP_Text>(); if(text!=null) { FixedText(text,i==2 ? 27 : 22); Center(text); } }
            var button=card.GetComponentInChildren<Button>(true); Place(button,.12f,-.16f,.76f,.17f);
        }
    }
    static void Settings(UiPageView page,RectTransform body)
    {
        var audio=Box(body,"AudioSettings",.16f,.13f,.68f,.7f);
        var display=Box(body,"DisplaySettings",.16f,.13f,.68f,.7f);
        string[][] names={new[]{"MusicValue","MusicSlider","EffectsValue","EffectsSlider"},new[]{"TextScaleValue","TextScaleSlider","ReducedMotion","ReducedFlash"}};
        for(int tab=0;tab<2;tab++) for(int i=0;i<4;i++) Move(Find(body,names[tab][i]),tab==0 ? audio : display,0,.76f-i*.24f,1,.21f);
        string[] labelNames={"MusicValue","EffectsValue","TextScaleValue"};
        string[] labelWords={"Music volume","Effects volume","Text size"};
        for(int i=0;i<labelNames.Length;i++)
        {
            var value=Find(body,labelNames[i]).GetComponent<TMP_Text>(); value.alignment=TextAlignmentOptions.MidlineRight;
            var label=UiFactory.Text(value.transform.parent,labelNames[i]+"Caption",labelWords[i],26);
            var valueRect=value.rectTransform;
            label.rectTransform.anchorMin=valueRect.anchorMin; label.rectTransform.anchorMax=valueRect.anchorMax;
            label.rectTransform.offsetMin=Vector2.zero; label.rectTransform.offsetMax=Vector2.zero;
            label.alignment=TextAlignmentOptions.MidlineLeft;
        }
        foreach(string name in new[]{"ReducedMotion","ReducedFlash"})
        {
            var button=Find(body,name); var value=button.GetComponentInChildren<TMP_Text>(); value.alignment=TextAlignmentOptions.MidlineRight;
            var label=UiFactory.Text(button,"SettingCaption",name=="ReducedMotion" ? "Reduce motion" : "Reduce flashes",26);
            Place(label,.03f,0,.7f,1); label.alignment=TextAlignmentOptions.MidlineLeft;
        }
        Find(body,"SettingsNote")?.gameObject.SetActive(false);
        Tabs(body,new[]{"Audio","Display"},new[]{audio.gameObject,display.gameObject});
        page.description.text="Make yourself comfortable before the lights go out";
    }
    static void Help(UiPageView page,RectTransform body)
    {
        var reading=Box(body,"InstructionRegion",0,.04f,.58f,.94f);
        UiFactory.Scroll(reading,"InstructionScroll",out var content);
        page.description.transform.SetParent(content,false);
        page.description.alignment=TextAlignmentOptions.TopLeft;
        Move(Find(body,"GestureIllustration"),body,.64f,.2f,.34f,.75f);
        Move(Find(body,"PageCounter"),body,.83f,0,.15f,.12f);
        var footer=Find(page.transform,"Actions");
        foreach(var example in body.GetComponentsInChildren<Button>(true)) example.transform.SetParent(footer,false);
        Place(footer,0,0,1,.23f); Place(body,0,.26f,1,.55f);
    }
    static void Records(UiPageView page,RectTransform body)
    {
        var view=page.GetComponentInParent<MetaMenuView>();
        var overview=Box(body,"CampaignOverview",0,0,1,.85f);
        var history=Box(body,"RecentHistory",0,0,1,.85f);
        var awards=Box(body,"AchievementSection",0,0,1,.85f);
        var old=Find(body,"RecordRows"); var historyContent=DataRegion(history,"HistoryList");
        old.SetParent(historyContent,false); view.campaignEntries=new TMP_Text[3];
        view.campaignViews=new UiCampaignEntry[3];
        for(int i=0;i<3;i++)
        {
            var entry=Box(overview,"CampaignNight"+i,i/3f+.02f,.1f,.29f,.85f);
            var data=entry.gameObject.AddComponent<UiCampaignEntry>(); view.campaignViews[i]=data;
            var number=UiFactory.Text(entry,"NightNumber","NIGHT "+(i+1).ToString("00"),20);
            Place(number,0,.8f,1,.19f); Center(number); number.color=UiTheme.Current.lamplight; view.campaignEntries[i]=number;
            data.chapterTitle=UiFactory.Text(entry,"ChapterTitle","",26,true); Place(data.chapterTitle,0,.46f,1,.33f); Center(data.chapterTitle);
            data.state=UiFactory.Text(entry,"CompletionState","",22); Place(data.state,.15f,.23f,.85f,.22f); Center(data.state);
            data.best=UiFactory.Text(entry,"BestTime","",20); Place(data.best,0,0,1,.22f); Center(data.best); data.best.color=UiTheme.Current.agedPaper;
            data.stateIcon=UiFactory.Fill(entry,"StateIcon",Color.white); data.stateIcon.preserveAspect=true; Place(data.stateIcon,.02f,.26f,.09f,.16f);
            data.clearedIcon=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Artwork/UI/check-v01.png");
            data.availableIcon=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Artwork/UI/play-v01.png");
            data.lockedIcon=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Artwork/UI/lock-v01.png");
        }
        var heading=UiFactory.Text(awards,"AchievementHeading","Achievements",28,true); Place(heading,.1f,.65f,.8f,.25f); Center(heading);
        view.achievements=UiFactory.Text(awards,"Achievements","",24); Place(view.achievements,.1f,.05f,.8f,.55f); Center(view.achievements);
        Tabs(body,new[]{"Campaign","History","Badges"},new[]{overview.gameObject,history.gameObject,awards.gameObject});
    }
    static void Board(UiPageView page,RectTransform body)
    {
        var rank=Box(body,"RankingsPage",0,0,1,.85f); var account=Box(body,"AccountPage",.1f,0,.8f,.85f); var history=Box(body,"SubmissionsPage",0,0,1,.85f);
        var tabs=Find(body,"NightTabs"); Move(tabs,rank,0,.83f,1,.17f);
        var menu=page.GetComponentInParent<MetaMenuView>(); menu.nightSelection=new Image[3];
        for(int i=0;i<3;i++)
        {
            var marker=UiFactory.Fill(menu.nightTabs[i].transform,"SelectedNight",UiTheme.Current.lamplight);
            Place(marker,.35f,.02f,.3f,.035f); marker.gameObject.SetActive(i==0); menu.nightSelection[i]=marker;
        }
        var rows=Find(body,"BoardRows"); var list=Box(rank,"RankingRegion",0,.21f,1,.59f); UiFactory.Scroll(list,"RankingScroll",out var content); rows.SetParent(content,false);
        var pending=Find(body,"PendingRows"); var pendingContent=DataRegion(history,"SubmissionRegion"); pending.SetParent(pendingContent,false);
        string[] names={"NicknameInput","RegisterButton","GuestStatus","DeleteButton"};
        for(int i=0;i<names.Length;i++) { var item=Find(page.transform,names[i]); Move(item,account,.12f,.72f-i*.23f,.76f,.21f); }
        FixedText(Find(page.transform,"GuestStatus").GetComponent<TMP_Text>(),22);
        foreach(string name in new[]{"GuestHeading","BoardHeading"}) Find(body,name)?.gameObject.SetActive(false);
        foreach(string name in new[]{"RefreshButton","SubmitButton"}) Find(body,name).SetParent(Find(page.transform,"Actions"),false);
        Tabs(body,new[]{"Rankings","Your guest","Submissions"},new[]{rank.gameObject,account.gameObject,history.gameObject});
        Find(page.transform,"SubmitButton").GetComponentInChildren<TMP_Text>().text="Submit time";
        page.description.text="Standard mode   Fastest time wins";
        Move(page.status,rank,0,0,1,.19f);
    }
}
