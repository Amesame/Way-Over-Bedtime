using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using WayOverBedtime.Data;
using WayOverBedtime.Core;

/// <summary>Repeatable runtime presentation captures using in-memory fixtures; no network calls.</summary>
public static class UiCaptureSuite
{
    private static IEnumerator steps;
    private static double readyAt;
    private static string previousRoot;
    private static bool previousFocus;
    public static string Status { get; private set; }="Idle";
    public static void Begin()
    {
        if(!EditorApplication.isPlaying) throw new InvalidOperationException("Enter Play Mode before capturing runtime UI.");
        if(steps!=null) throw new InvalidOperationException("Capture suite is already running.");
        previousFocus=LifecycleGuard.IgnoreEditorCallbacks; LifecycleGuard.IgnoreEditorCallbacks=true;
        previousRoot=LocalStore.EditorRootOverride;
        LocalStore.EditorRootOverride=Path.Combine(Application.temporaryCachePath,"UI-capture-"+Guid.NewGuid());
        steps=Run(); readyAt=0; Status="Running";
        EditorApplication.update-=Tick; EditorApplication.update+=Tick;
    }
    private static void Tick()
    {
        if(EditorApplication.timeSinceStartup<readyAt) return;
        try
        {
            if(!steps.MoveNext()) { steps=null; EditorApplication.update-=Tick; LocalStore.EditorRootOverride=previousRoot; LifecycleGuard.IgnoreEditorCallbacks=previousFocus; Status="Complete"; Debug.Log("Runtime UI captures complete."); return; }
            readyAt=EditorApplication.timeSinceStartup+(steps.Current is float delay ? delay : .1f);
        }
        catch(Exception exception) { steps=null; EditorApplication.update-=Tick; LocalStore.EditorRootOverride=previousRoot; LifecycleGuard.IgnoreEditorCallbacks=previousFocus; Status="Failed: "+exception.Message; Debug.LogException(exception); }
    }
    private static void Capture(string name)
    {
        Canvas.ForceUpdateCanvases();
        if(Screen.width<1 || Screen.height<1) throw new InvalidOperationException("Choose a valid Game View resolution before capturing.");
        UiAuditCapture.Capture("r2-"+name+"-"+Screen.width+"x"+Screen.height,Screen.width,Screen.height);
    }
    private static IEnumerator Run()
    {
        SceneManager.LoadScene("TitleScene"); yield return .4f;
        var menu=UnityEngine.Object.FindFirstObjectByType<MetaMenuController>();
        // Preserve all account data: presentation fixtures are assigned only to this controller instance.
        var fixture=JsonUtility.FromJson<ProgressData>(File.ReadAllText(Path.GetFullPath(Path.Combine(Application.dataPath,"../../docs/ui-redesign/fixtures/schema-1-progress.json"))));
        var flags=BindingFlags.Instance|BindingFlags.NonPublic;
        Capture("home");
        menu.ShowChooseNight(); yield return .25f; Capture("choose-night");
        menu.ShowSettings(); yield return .25f; Capture("settings");
        menu.ShowRecords(); yield return .25f;
        typeof(MetaMenuController).GetField("progress",flags).SetValue(menu,fixture);
        typeof(MetaMenuController).GetMethod("RenderRecords",flags).Invoke(menu,null); yield return .25f;
        Capture("records");
        menu.ShowLeaderboard(); yield return .25f; Capture("leaderboard-empty");
        fixture.leaderboardCache=new LeaderboardCache { nightId=1,rulesVersion="standard-v4",fetchedAtUtc="2026-11-18T00:00:00Z",entries=new[]{new LeaderboardEntry { rank=1,nickname="Long_Player_Name",elapsedMs=78000 }} };
        typeof(MetaMenuController).GetField("progress",flags).SetValue(menu,fixture);
        typeof(MetaMenuController).GetMethod("RenderBoard",flags).Invoke(menu,null); yield return .25f; Capture("leaderboard-cached");
        menu.HidePanels();
        var guidance=menu.guidance; guidance.ShowHelp(null); yield return .25f;
        for(int page=0;page<3;page++)
        {
            Capture("help-page"+(page+1));
            if(page<2) { guidance.help.primary.onClick.Invoke(); yield return .25f; }
        }
        // Hide the Help view directly, so captures do not write tutorial preferences.
        guidance.help.Hide(); guidance.StopExamples();
        for(int night=1;night<=3;night++)
        {
            SceneManager.LoadScene(UiSessionContext.SceneForNight(night)); yield return .4f;
            guidance=UnityEngine.Object.FindFirstObjectByType<NightBriefingPresenter>(); guidance.help.Hide(); Capture("briefing-night"+night);
            guidance.briefing.primary.onClick.Invoke(); yield return 3.2f;
            if(night==1)
            {
                NightController.Instance.SetPaused(true); PlayerScript.Instance.SetEyesOpenValue(0);
                UnityEngine.Object.FindFirstObjectByType<GameUiBinder>().Resume(); yield return 2.1f;
                Capture("preparation-countdown"); yield return 1.1f; PlayerScript.Instance.SetEyesOpenValue(1);
            }
            PlayerScript.Instance.PullPhoneOut(); yield return .3f;
            Capture("gameplay-night"+night);
            if(night==3)
            {
                PlayerScript.Instance.PutPhoneAway(); yield return .25f; Capture("hidden-phone");
                PlayerScript.Instance.SetEyesOpenValue(0); yield return .1f; Capture("eyes-closed");
                UnityEngine.Object.FindFirstObjectByType<GameUiBinder>().ShowPause(); yield return .25f; Capture("pause");
            }
        }
        for(int variant=0;variant<8;variant++)
        {
            int night=variant<3 ? variant+1 : variant==3 ? 1 : variant==4 || variant==6 ? 2 : 3;
            UiSessionContext.Result=new RunUiSummary { runId="capture-fixture",night=night,minigame=(MinigameId)(night-1),victory=variant<3,
                defeatCause=variant<3 ? DefeatCause.None : variant==3 ? DefeatCause.Mother : variant==4 ? DefeatCause.Father : variant==5 ? DefeatCause.Shadow : DefeatCause.Obstacle,
                objectiveProgress=variant<3 ? (night==1 ? 60 : night==2 ? 100 : 50) : 7,elapsedMs=variant<3 ? 246000 : 42000,saveOutcome=SaveStatus.Saved,submissionEligible=variant<3,awardedBadges=variant==0 ? new[]{"First Night"} : Array.Empty<string>() };
            SceneManager.LoadScene(variant<3 ? "WinScene" : "DeathScene"); yield return .4f;
            Capture("result-variant"+variant);
        }
        UiSessionContext.Result.saveOutcome=SaveStatus.Failed; UiSessionContext.Result.saveError="Fixture: storage unavailable.";
        SceneManager.LoadScene("DeathScene"); yield return .4f; Capture("result-unsaved");
        UnityEngine.Object.FindFirstObjectByType<RunResultPresenter>().Primary(); yield return .25f; Capture("leave-without-saving");
        UiSessionContext.Result=null;
        SceneManager.LoadScene("TitleScene"); yield return .4f;
    }
}
