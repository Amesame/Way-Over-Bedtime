using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class UiResolutionAudit
{
    [Serializable] public class Result { public string screen; public int width,height,requestedWidth,requestedHeight; public string[] defects; }
    [Serializable] class Report
    {
        public string status="Running",startedUtc=DateTime.UtcNow.ToString("o"),finishedUtc;
        public float textScale,dpiOverride;
        public int expectedCount;
        public List<Result> results=new List<Result>();
    }
    public static float FontScale=1;
    public static bool DensityMode;
    public static void BeginDensity() { DensityMode=true; FontScale=1; UiRoot.EditorDpiOverride=480; Begin(); }
    static string previousRoot;
    static bool previousFocus;
    static readonly Queue<float> remainingScales=new Queue<float>();
    public static void BeginAll()
    {
        if(run!=null) throw new InvalidOperationException("An audit is already running");
        DensityMode=false; UiRoot.EditorDpiOverride=0;
        remainingScales.Clear(); remainingScales.Enqueue(1); remainingScales.Enqueue(1.5f); remainingScales.Enqueue(2);
        FontScale=remainingScales.Dequeue(); Begin();
    }
    static IEnumerator run;
    static double ready;
    static object group;
    static EditorWindow window;
    static int original;
    static readonly List<int> added=new List<int>();
    static Report report;
    public static string Status {get;private set;}="Idle";
    public static void Begin()
    {
        if(run!=null || !EditorApplication.isPlaying) throw new InvalidOperationException("Audit needs an idle Play Mode editor");
        report=new Report {textScale=FontScale,dpiOverride=UiRoot.EditorDpiOverride,expectedCount=DensityMode ? 36 : 180}; previousFocus=LifecycleGuard.IgnoreEditorCallbacks; LifecycleGuard.IgnoreEditorCallbacks=true;
        previousRoot=WayOverBedtime.Data.LocalStore.EditorRootOverride;
        WayOverBedtime.Data.LocalStore.EditorRootOverride=Path.Combine(Application.temporaryCachePath,"UI-resolution-"+Guid.NewGuid());
        new WayOverBedtime.Data.LocalStore().SavePreferences(new WayOverBedtime.Data.PreferencesData {textScale=FontScale,reducedMotion=true});
        var asm=typeof(EditorWindow).Assembly; var type=asm.GetType("UnityEditor.GameViewSizes");
        var singleton=typeof(ScriptableSingleton<>).MakeGenericType(type).GetProperty("instance").GetValue(null);
        group=type.GetProperty("currentGroup",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).GetValue(singleton);
        window=EditorWindow.GetWindow(asm.GetType("UnityEditor.GameView"));
        original=(int)window.GetType().GetProperty("selectedSizeIndex").GetValue(window);
        run=Run(); Status="Running"; EditorApplication.update+=Tick;
    }
    static void Tick()
    {
        if(EditorApplication.timeSinceStartup<ready)return;
        try
        {
            if(!Mathf.Approximately(UiRoot.TextScale,FontScale)) UiRoot.Apply(new WayOverBedtime.Data.PreferencesData {textScale=FontScale,reducedMotion=true});
            if(!run.MoveNext()) { Finish("Complete"); return; }
            ready=EditorApplication.timeSinceStartup+(float)run.Current;
        }
        catch(Exception e) { Debug.LogException(e); Finish("Failed: "+e.Message); }
    }
    static void Finish(string status)
    {
        window.GetType().GetProperty("selectedSizeIndex").SetValue(window,original);
        for(int i=added.Count-1;i>=0;i--) group.GetType().GetMethod("RemoveCustomSize").Invoke(group,new object[]{added[i]});
        added.Clear(); EditorApplication.update-=Tick;run=null;Status=status;LifecycleGuard.IgnoreEditorCallbacks=previousFocus;
        WayOverBedtime.Data.LocalStore.EditorRootOverride=previousRoot;
        report.status=status; report.finishedUtc=DateTime.UtcNow.ToString("o");
        File.WriteAllText(Path.GetFullPath(Path.Combine(Application.dataPath,"../../docs/ui-redesign/revision-2/layout-results-"+(DensityMode ? "dpi480" : (FontScale*100).ToString("0"))+".json")),JsonUtility.ToJson(report,true));
        if(DensityMode) { UiRoot.EditorDpiOverride=0; DensityMode=false; UiRoot.Apply(new WayOverBedtime.Data.PreferencesData()); }
        if(status=="Complete" && remainingScales.Count>0) EditorApplication.delayCall+=()=> { FontScale=remainingScales.Dequeue(); Begin(); };
    }
    static void Resolution(int w,int h)
    {
        var asm=typeof(EditorWindow).Assembly;
        int count=(int)group.GetType().GetMethod("GetBuiltinCount").Invoke(group,null)+(int)group.GetType().GetMethod("GetCustomCount").Invoke(group,null);
        object value=Activator.CreateInstance(asm.GetType("UnityEditor.GameViewSize"),Enum.Parse(asm.GetType("UnityEditor.GameViewSizeType"),"FixedResolution"),w,h,"UI audit "+w+"x"+h);
        group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{value}); added.Add(count);
        window.GetType().GetProperty("selectedSizeIndex").SetValue(window,count); window.Focus();
    }
    static IEnumerator Run()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("TitleScene"); yield return .4f;
        int[,] sizes=DensityMode ? new int[,]{{2400,1080}} : new int[,]{{1280,720},{1440,720},{1560,720},{1600,720},{1024,768}};
        var menu=UnityEngine.Object.FindFirstObjectByType<MetaMenuController>();
        for(int i=0;i<sizes.GetLength(0);i++)
        {
            Resolution(sizes[i,0],sizes[i,1]); yield return .4f;
            Action[] actions={menu.HidePanels,menu.ShowChooseNight,
                ()=>{menu.ShowSettings();menu.view.settings.GetComponentInChildren<UiSectionTabs>(true).Select(0);},
                ()=>{menu.ShowSettings();menu.view.settings.GetComponentInChildren<UiSectionTabs>(true).Select(1);},
                ()=>{menu.ShowRecords();menu.view.records.GetComponentInChildren<UiSectionTabs>(true).Select(0);},
                ()=>{menu.ShowRecords();menu.view.records.GetComponentInChildren<UiSectionTabs>(true).Select(1);},
                ()=>{menu.ShowRecords();menu.view.records.GetComponentInChildren<UiSectionTabs>(true).Select(2);},
                ()=>{menu.ShowLeaderboard();menu.view.leaderboard.GetComponentInChildren<UiSectionTabs>(true).Select(0);},
                ()=>{menu.ShowLeaderboard();menu.view.leaderboard.GetComponentInChildren<UiSectionTabs>(true).Select(1);},
                ()=>{menu.ShowLeaderboard();menu.view.leaderboard.GetComponentInChildren<UiSectionTabs>(true).Select(2);},
                ()=>{menu.ShowLeaderboard();
                    var flags=BindingFlags.Instance|BindingFlags.NonPublic;
                    typeof(MetaMenuController).GetField("guestSession",flags).SetValue(menu,new WayOverBedtime.Data.GuestSessionData{nickname="Long_Player_Name",bearerToken="layout-fixture-never-sent"});
                    typeof(MetaMenuController).GetMethod("RenderBoard",flags).Invoke(menu,null);
                    menu.view.leaderboard.GetComponentInChildren<UiSectionTabs>(true).Select(1);}};
            string[] names={"home","chapters","settings","settings-display","records","records-history","achievements","leaderboard","leaderboard-account","leaderboard-submissions","leaderboard-registered"};
            for(int j=0;j<actions.Length;j++)
            {
                actions[j](); yield return .3f;
                Record(names[j],sizes[i,0],sizes[i,1]);
            }
            var fixture=JsonUtility.FromJson<WayOverBedtime.Data.ProgressData>(File.ReadAllText(Path.GetFullPath(Path.Combine(Application.dataPath,"../../docs/ui-redesign/fixtures/schema-1-progress.json"))));
            var fixtureFlags=BindingFlags.Instance|BindingFlags.NonPublic;
            menu.ShowRecords(); typeof(MetaMenuController).GetField("progress",fixtureFlags).SetValue(menu,fixture);
            typeof(MetaMenuController).GetMethod("RenderRecords",fixtureFlags).Invoke(menu,null);
            menu.view.records.GetComponentInChildren<UiSectionTabs>(true).Select(0); yield return .3f; Record("records-returning",sizes[i,0],sizes[i,1]);
            menu.view.records.GetComponentInChildren<UiSectionTabs>(true).Select(2); yield return .3f; Record("achievements-earned",sizes[i,0],sizes[i,1]);
            menu.ShowLeaderboard(); fixture.leaderboardCache=new WayOverBedtime.Data.LeaderboardCache {nightId=1,rulesVersion="standard-v4",fetchedAtUtc="2026-11-18T00:00:00Z",entries=new[]{new WayOverBedtime.Data.LeaderboardEntry {rank=1,nickname="Long_Player_Name",elapsedMs=78000}}};
            typeof(MetaMenuController).GetField("progress",fixtureFlags).SetValue(menu,fixture);
            typeof(MetaMenuController).GetMethod("RenderBoard",fixtureFlags).Invoke(menu,null);
            menu.view.leaderboard.GetComponentInChildren<UiSectionTabs>(true).Select(0); yield return .3f; Record("leaderboard-populated",sizes[i,0],sizes[i,1]);
            typeof(MetaMenuController).GetMethod("SetBusy",fixtureFlags).Invoke(menu,new object[]{true});
            typeof(MetaMenuController).GetMethod("SetStatus",fixtureFlags).Invoke(menu,new object[]{"Finding tonight’s fastest players"});
            yield return .3f; Record("leaderboard-loading",sizes[i,0],sizes[i,1]);
            typeof(MetaMenuController).GetMethod("SetBusy",fixtureFlags).Invoke(menu,new object[]{false});
            typeof(MetaMenuController).GetMethod("SetStatus",fixtureFlags).Invoke(menu,new object[]{"Connection unavailable. Your saved progress is safe. Try Refresh when you’re online."});
            yield return .3f; Record("leaderboard-error",sizes[i,0],sizes[i,1]);
            var feedback=(UiPageView)typeof(MetaMenuController).GetField("boardFeedback",fixtureFlags).GetValue(menu); UnityEngine.Object.Destroy(feedback.gameObject); yield return .1f;
        }
        menu.HidePanels();
        // Help, briefings, Pause, and all result content variants use the same live Game View sizes.
        var help=menu.guidance; help.ShowHelp(null); yield return .3f;
        for(int page=0;page<3;page++)
        {
            for(int i=0;i<sizes.GetLength(0);i++)
            {
                Resolution(sizes[i,0],sizes[i,1]); yield return .25f;
                Record("help"+page,sizes[i,0],sizes[i,1]);
            }
            if(page<2) help.help.primary.onClick.Invoke();
        }
        help.help.Hide();
        for(int night=1;night<=3;night++)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(UiSessionContext.SceneForNight(night)); yield return .4f;
            help=UnityEngine.Object.FindFirstObjectByType<NightBriefingPresenter>(); help.help.Hide();
            for(int i=0;i<sizes.GetLength(0);i++) { Resolution(sizes[i,0],sizes[i,1]); yield return .25f; Record("briefing"+night,sizes[i,0],sizes[i,1]); }
            if(night==1)
            {
                help.briefing.primary.onClick.Invoke(); yield return 3.2f;
                var binder=UnityEngine.Object.FindFirstObjectByType<GameUiBinder>(); binder.ShowPause(); yield return .3f;
                for(int i=0;i<sizes.GetLength(0);i++) { Resolution(sizes[i,0],sizes[i,1]); yield return .25f; Record("pause",sizes[i,0],sizes[i,1]); }
                UiDialog.Confirm(binder.pause.transform.parent,"End this night?","Your unfinished run will be discarded. Saved progress stays on this device.","End night",()=>{}); yield return .3f;
                for(int i=0;i<sizes.GetLength(0);i++) { Resolution(sizes[i,0],sizes[i,1]); yield return .25f; Record("confirmation",sizes[i,0],sizes[i,1]); }
            }
        }
        for(int variant=0;variant<11;variant++)
        {
            int night=variant<3 ? variant+1 : variant==3 ? 1 : variant==4 || variant==6 ? 2 : 3;
            UiSessionContext.Result=new RunUiSummary { runId="layout-fixture",night=night,minigame=(WayOverBedtime.Core.MinigameId)(night-1),victory=variant<3,
                defeatCause=variant<3 ? WayOverBedtime.Core.DefeatCause.None : variant==3 ? WayOverBedtime.Core.DefeatCause.Mother : variant==4 ? WayOverBedtime.Core.DefeatCause.Father : variant==5 ? WayOverBedtime.Core.DefeatCause.Shadow : WayOverBedtime.Core.DefeatCause.Obstacle,
                objectiveProgress=variant<3 ? (night==1 ? 60 : night==2 ? 100 : 50) : 7,elapsedMs=246000,saveOutcome=WayOverBedtime.Data.SaveStatus.Saved };
            if(variant==8 || variant==9) { UiSessionContext.Result.victory=true; UiSessionContext.Result.objectiveProgress=50; UiSessionContext.Result.saveOutcome=variant==8 ? WayOverBedtime.Data.SaveStatus.Failed : WayOverBedtime.Data.SaveStatus.FutureSchemaPreserved; }
            if(variant==10) UiSessionContext.Result=null;
            UnityEngine.SceneManagement.SceneManager.LoadScene(variant<3 || variant==8 || variant==9 ? "WinScene" : "DeathScene"); yield return .4f;
            for(int i=0;i<sizes.GetLength(0);i++) { Resolution(sizes[i,0],sizes[i,1]); yield return .25f; Record("result"+variant,sizes[i,0],sizes[i,1]); }
            if(variant==8)
            {
                UnityEngine.Object.FindFirstObjectByType<RunResultPresenter>().Primary(); yield return .3f;
                for(int i=0;i<sizes.GetLength(0);i++) { Resolution(sizes[i,0],sizes[i,1]); yield return .25f; Record("unsaved-confirmation",sizes[i,0],sizes[i,1]); }
            }
        }
        UiSessionContext.Result=null;
        UnityEngine.SceneManagement.SceneManager.LoadScene("TitleScene"); yield return .4f;
    }
    static void Record(string name,int width,int height)
    {
        var defects=new List<string>(UiLayoutAudit.Validate());
        if(Screen.width!=width || Screen.height!=height) defects.Add("Game View did not adopt requested size");
        report.results.Add(new Result{screen=name,width=Screen.width,height=Screen.height,requestedWidth=width,requestedHeight=height,defects=defects.ToArray()});
        UiAuditCapture.Capture("r2-runtime-text"+(FontScale*100).ToString("0")+"-"+name+"-"+width+"x"+height,width,height);
    }
}
