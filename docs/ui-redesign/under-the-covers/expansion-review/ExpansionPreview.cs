using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using WayOverBedtime.Core;
using WayOverBedtime.Data;

public static class ExpansionPreview
{
    static string Output = (Environment.GetEnvironmentVariable("WOB_REVIEW_OUTPUT") ?? Path.Combine(Path.GetTempPath(),"wob-expansion-review")) + Path.DirectorySeparatorChar;
    public static void Run()
    {
        Directory.CreateDirectory(Output);
        EditorSceneManager.OpenScene("Assets/Scenes/TitleScene.unity");
        LocalStore.EditorRootOverride = Path.Combine(Path.GetTempPath(),"wob-expansion-"+Guid.NewGuid().ToString("N"));
        new LocalStore().SavePreferences(new PreferencesData{textScale=1,tutorialSeen=true,reducedMotion=true});
        EditorSettings.enterPlayModeOptionsEnabled=true;
        EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;
        var a=typeof(EditorWindow).Assembly;
        var sizesType=a.GetType("UnityEditor.GameViewSizes");
        var sizes=typeof(ScriptableSingleton<>).MakeGenericType(sizesType).GetProperty("instance").GetValue(null);
        var group=sizesType.GetProperty("currentGroup",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic).GetValue(sizes);
        int idx=(int)group.GetType().GetMethod("GetBuiltinCount").Invoke(group,null)+(int)group.GetType().GetMethod("GetCustomCount").Invoke(group,null);
        var size=Activator.CreateInstance(a.GetType("UnityEditor.GameViewSize"),Enum.Parse(a.GetType("UnityEditor.GameViewSizeType"),"FixedResolution"),
            1280,720,"Expansion review");
        group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});
        var window=EditorWindow.GetWindow(a.GetType("UnityEditor.GameView"));
        window.GetType().GetProperty("selectedSizeIndex").SetValue(window,idx);
        window.Focus();
        UiRoot.EditorDpiOverride=160;
        EditorApplication.playModeStateChanged+=Changed;
        EditorApplication.isPlaying=true;
    }

    private static async void Changed(PlayModeStateChange state)
    {
        if (state!=PlayModeStateChange.EnteredPlayMode) return;
        try
        {
            await Settled();
            var menu=UnityEngine.Object.FindFirstObjectByType<MetaMenuController>();
            menu.ShowChooseNight(); await Frame("nights");
            await Frame("home",menu.HidePanels);
            await Frame("settings-audio",menu.ShowSettings);
            menu.view.settings.GetComponentInChildren<UiSectionTabs>().Select(1);
            await Frame("settings-display");
            await Frame("records",menu.ShowRecords);
            var recordTabs=menu.view.records.GetComponentInChildren<UiSectionTabs>();
            await Frame("history",()=>recordTabs.Select(1)); await Frame("badges",()=>recordTabs.Select(2));
            await Frame("rankings",menu.ShowLeaderboard);
            var leaderTabs=menu.view.leaderboard.GetComponentInChildren<UiSectionTabs>();
            await Frame("guest",()=>leaderTabs.Select(1)); await Frame("submissions",()=>leaderTabs.Select(2));
            await Frame("help",()=>menu.guidance.ShowHelp(null));
            foreach (var name in new[]{"GameScene","Night2Scene","Night3Scene"})
            {
                SceneManager.LoadScene(name); await Settled();
                await Frame(name+"-briefing");
                var guide=UnityEngine.Object.FindFirstObjectByType<NightBriefingPresenter>();
                guide.briefing.primary.onClick.Invoke();
                await Frame(name+"-countdown");
                float until = Time.realtimeSinceStartup + 3.5f;
                while (Time.realtimeSinceStartup < until) await Awaitable.NextFrameAsync();
                await Frame(name+"-hud");
                var binder=UnityEngine.Object.FindFirstObjectByType<GameUiBinder>();
                await Frame(name+"-pause",binder.ShowPause);
                await Frame(name+"-confirm",()=>binder.retryAction.onClick.Invoke());
            }
            foreach (var result in new[] {(1,DefeatCause.Mother),(2,DefeatCause.Father),(3,DefeatCause.Shadow),
                     (2,DefeatCause.Obstacle),(3,DefeatCause.Obstacle),(1,DefeatCause.None),(2,DefeatCause.None),(3,DefeatCause.None)})
            {
                bool victory=result.Item2==DefeatCause.None;
                UiSessionContext.Result=new RunUiSummary { night=result.Item1, victory=victory,defeatCause=result.Item2,
                    elapsedMs=16200,objectiveProgress=victory?60:0,saveOutcome=SaveStatus.Saved };
                SceneManager.LoadScene(victory?"WinScene":"DeathScene");
                await Settled();
                await Frame((victory?"win-":"defeat-")+result.Item1+"-"+result.Item2);
            }
            EditorApplication.Exit(0);
        }
        catch (Exception ex) {Debug.LogException(ex);EditorApplication.Exit(1);}
    }

    static async Awaitable Settled()
    {
        await Awaitable.NextFrameAsync();
        float until = Time.realtimeSinceStartup + .30f;
        while (Time.realtimeSinceStartup < until) await Awaitable.NextFrameAsync();
    }

    static async Awaitable Frame(string name, Action show = null)
    {
        show?.Invoke();
        await Settled();
        await Awaitable.EndOfFrameAsync();
        var image=ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(Output+name+".png",image.EncodeToPNG());
        UnityEngine.Object.Destroy(image);
        File.AppendAllText(Output+"frames.txt",$"{name}: {SceneManager.GetActiveScene().name}, {Screen.width}x{Screen.height}, text {UiRoot.TextScale}, safe={Screen.safeArea}\n");
        File.AppendAllLines(Output+"layout.txt",UiLayoutAudit.Validate().Select(error=>$"{name}: {error}"));
    }
}
