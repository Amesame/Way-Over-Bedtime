using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Serializes alternate layouts instead of discovering view objects at runtime.</summary>
public static class UiAdaptiveComposer
{
    static Transform Find(Transform root,string name) => root.GetComponentsInChildren<Transform>(true).FirstOrDefault(x=>x.name==name);
    public static void Configure(UiPageView page)
    {
        var adaptive=page.gameObject.AddComponent<UiAdaptivePage>();
        var rules=new List<UiAdaptivePage.Region>(); var largeOnly=new List<GameObject>(); var normalOnly=new List<GameObject>();
        var frame=Find(page.transform,"ScreenFrame"); var body=Find(frame,"Body"); var footer=Find(frame,"Actions"); var header=Find(frame,"Header");
        adaptive.width=frame.GetComponent<UiContentWidth>(); adaptive.normalMaximum=adaptive.width.maximum;
        adaptive.footer=footer.GetComponent<GridLayoutGroup>();
        void Rule(Component target,float x,float y,float w,float h)
        {
            var rect=target.transform as RectTransform;
            rules.Add(new UiAdaptivePage.Region {rect=rect,normal=new Vector4(rect.anchorMin.x,rect.anchorMin.y,rect.anchorMax.x-rect.anchorMin.x,rect.anchorMax.y-rect.anchorMin.y),large=new Vector4(x,y,w,h)});
        }
        Rule(frame,.5f,.01f,0,.98f); Rule(header,0,.76f,1,.24f); Rule(body,0,.15f,1,.60f); Rule(footer,0,0,1,.14f);
        if(page.kicker==null) Rule(page.title,0,.1f,1,.9f);
        else { Rule(page.kicker,0,.64f,1,.36f); Rule(page.title,0,0,1,.64f); }
        if(page.description.transform.parent==header && page.description.gameObject.activeSelf) normalOnly.Add(page.description.gameObject);
        void Pager(Transform parent,GameObject[] entries,GameObject[] actions)
        {
            var rect=UiFactory.Rect(parent,"EntryNavigation"); UiFactory.Stretch(rect); rect.anchorMax=new Vector2(1,.23f);
            var pager=rect.gameObject.AddComponent<UiEntryPager>(); pager.page=adaptive; pager.entries=entries; pager.actions=actions;
            pager.previous=UiFactory.Button(rect,"PreviousEntry","Previous"); pager.next=UiFactory.Button(rect,"NextEntry","Next");
            pager.position=UiFactory.Text(rect,"Position","1 / 3",22); pager.position.alignment=TextAlignmentOptions.Center;
            Place(pager.previous,.02f,0,.35f,1); Place(pager.position,.39f,0,.22f,1); Place(pager.next,.63f,0,.35f,1);
        }
        switch(page.name)
        {
            case "Home":
                Rule(Find(frame,"IllustratedTitle"),.3f,.73f,.4f,.25f);
                Rule(Find(frame,"PlayNightButton"),.25f,.58f,.5f,.13f);
                Rule(Find(frame,"ChooseNightButton"),.25f,.43f,.5f,.13f);
                Rule(Find(frame,"Utilities"),0,.13f,1,.28f);
                var utility=Find(frame,"Utilities").GetComponentsInChildren<Button>(true);
                for(int i=0;i<utility.Length;i++) Rule(utility[i],i%2*.5f,i<2 ?.5f:0,.5f,.49f);
                Rule(Find(frame,"SoundRequirement"),.1f,0,.8f,.13f); break;
            case "Pause":
                Rule(page.title,0,.82f,1,.16f); Rule(page.primary,.2f,.63f,.6f,.15f); Rule(footer,0,.12f,1,.5f);
                break;
            case "Confirmation":
                Rule(page.description,.05f,.05f,.9f,.95f); break;
            case "ChooseNightPanel":
                var chapters=Find(body,"Chapters"); Rule(chapters,0,0,1,1);
                var cards=chapters.Cast<Transform>().ToArray();
                foreach(var card in cards)
                {
                    Rule(card,.05f,.45f,.9f,.55f);
                    foreach(string name in new[]{"MinigameArt","Minigame"}) normalOnly.Add(Find(card,name).gameObject);
                    Rule(Find(card,"Night"),0,.72f,1,.28f); Rule(Find(card,"ChapterTitle"),0,.35f,1,.37f);
                    Rule(Find(card,"State"),0,0,.5f,.35f); Rule(Find(card,"Best"),.5f,0,.5f,.35f);
                    Rule(card.GetComponentInChildren<Button>(true),.2f,-.81f,.6f,.4f);
                }
                Pager(body,cards.Select(x=>x.gameObject).ToArray(),null);
                var nav=Find(body,"EntryNavigation"); Rule(nav,0,.23f,1,.22f); break;
            case "RecordsPanel":
                var overview=Find(body,"CampaignOverview"); var entries=overview.GetComponentsInChildren<UiCampaignEntry>(true);
                foreach(var entry in entries)
                {
                    Rule(entry,.1f,.32f,.8f,.68f); Rule(Find(entry.transform,"NightNumber"),0,.72f,1,.28f);
                    Rule(entry.chapterTitle,0,.32f,1,.4f); Rule(entry.state,.08f,0,.42f,.32f);
                    Rule(entry.best,.52f,0,.48f,.32f); Rule(entry.stateIcon,0,.08f,.06f,.18f);
                }
                // The achievement region is a separate view, keeping every chapter readable at 200%.
                Pager(overview,entries.Select(x=>x.gameObject).ToArray(),null);
                Rule(Find(overview,"EntryNavigation"),0,0,1,.30f);
                break;
            case "SettingsPanel":
                foreach(string name in new[]{"AudioSettings","DisplaySettings"}) Rule(Find(body,name),.08f,0,.84f,.78f);
                foreach(string prefix in new[]{"Music","Effects","TextScale"})
                {
                    float x=prefix=="Effects" ? .52f : 0;
                    Rule(Find(body,prefix+"ValueCaption"),x,.70f,.48f,.30f);
                    Rule(Find(body,prefix+"Value"),x,.41f,.48f,.25f);
                    Rule(Find(body,prefix+"Slider"),x,.05f,.48f,.30f);
                }
                Rule(Find(body,"ReducedMotion"),.52f,.51f,.48f,.48f);
                Rule(Find(body,"ReducedFlash"),.52f,0,.48f,.48f);
                break;
            case "LeaderboardPanel":
                Rule(Find(body,"AccountPage"),0,0,1,.78f);
                Rule(Find(body,"NightTabs"),0,.70f,1,.30f);
                Rule(Find(body,"RankingRegion"),0,.22f,1,.49f);
                Rule(page.status,0,0,1,.22f);
                Rule(Find(body,"NicknameInput"),.1f,.7f,.8f,.3f);
                Rule(Find(body,"RegisterButton"),.1f,.38f,.8f,.3f);
                Rule(Find(body,"DeleteButton"),.1f,0,.8f,.3f);
                break;
            case "Help":
                Rule(footer,0,0,1,.29f); Rule(body,0,.3f,1,.45f);
                Rule(page.description.transform.parent.parent.parent,0,.05f,1,.95f);
                normalOnly.Add(Find(body,"GestureIllustration").gameObject); normalOnly.Add(Find(body,"PageCounter").gameObject);
                break;
            case "NightBriefing":
                var columns=Find(body,"BriefingColumns"); Rule(columns,0,0,1,1);
                normalOnly.Add(columns.gameObject); normalOnly.Add(page.status.gameObject);
                var reader=UiFactory.Rect(body,"EnlargedBriefing"); UiFactory.Stretch(reader); largeOnly.Add(reader.gameObject); reader.gameObject.SetActive(false);
                var reading=reader.gameObject.AddComponent<UiReadingPages>(); reading.sources=new[]{page.description,page.GetComponent<NightBriefingView>().controls};
                reading.display=UiFactory.Text(reader,"Instructions","",24); Place(reading.display,0,.25f,1,.75f);
                reading.previous=UiFactory.Button(reader,"PreviousInstruction","Previous"); Place(reading.previous,0,0,.35f,.23f);
                reading.next=UiFactory.Button(reader,"NextInstruction","Next"); Place(reading.next,.65f,0,.35f,.23f);
                reading.position=UiFactory.Text(reader,"InstructionPosition","",22); reading.position.alignment=TextAlignmentOptions.Center; Place(reading.position,.37f,0,.26f,.23f);
                break;
            case "ResultShell":
                Rule(footer,0,0,1,.28f); Rule(body,0,.28f,1,.48f);
                Rule(Find(body,"ResultComposition"),0,0,1,1); Rule(Find(body,"Summary"),0,0,1,1);
                normalOnly.Add(Find(body,"Artwork").gameObject);
                Rule(page.description,0,.58f,.63f,.42f); Rule(Find(body,"ObjectiveProgress"),.68f,.58f,.32f,.42f); Rule(page.status,0,0,1,.57f); break;
        }
        foreach(var tabs in body.GetComponentsInChildren<UiSectionTabs>(true))
        {
            Rule(tabs,0,.78f,1,.22f);
            foreach(var section in tabs.sections) { var rect=section.transform as RectTransform; Rule(rect,rect.anchorMin.x,0,rect.anchorMax.x-rect.anchorMin.x,.76f); }
        }
        adaptive.regions=rules.ToArray(); adaptive.largeOnly=largeOnly.ToArray(); adaptive.normalOnly=normalOnly.ToArray();
    }
    static void Place(Component item,float x,float y,float w,float h)
    { var rect=item.transform as RectTransform; rect.anchorMin=new Vector2(x,y); rect.anchorMax=new Vector2(x+w,y+h); rect.offsetMin=rect.offsetMax=Vector2.zero; }
}
