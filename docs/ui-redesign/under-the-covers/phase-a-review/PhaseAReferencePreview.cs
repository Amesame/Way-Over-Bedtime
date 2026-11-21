using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using WayOverBedtime.Core;
using WayOverBedtime.Data;

public static class PhaseAReferencePreview
{
    // Optional observers let the delivery review reuse the same scenes and isolated data.
    public static Func<string,Awaitable> Inspect;
    public static bool MenusOnly;
    public static Func<Awaitable> InspectMenus, InspectResults;
    public static Func<string,Awaitable> ObserveOpening;
    static string Output = (Environment.GetEnvironmentVariable("WOB_REVIEW_OUTPUT") ?? Path.Combine(Path.GetTempPath(),"wob-phase-a-review")) + Path.DirectorySeparatorChar;
    public static void Run()
    {
        Directory.CreateDirectory(Output);
        EditorSceneManager.OpenScene("Assets/Scenes/TitleScene.unity");
        LocalStore.EditorRootOverride = Path.Combine(Path.GetTempPath(),"wob-expansion-"+Guid.NewGuid().ToString("N"));
        new LocalStore().SavePreferences(new PreferencesData{textScale=1,tutorialSeen=true,reducedMotion=false});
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
        int exitCode = 0;
        try
        {
            GuestSession.Clear();
            await Settled();
            if (InspectMenus != null) await InspectMenus();
            if (MenusOnly) return;
            await Journals();
            await Play();
            foreach (var result in new[] {(1,DefeatCause.Mother),(2,DefeatCause.Father),(3,DefeatCause.Shadow),
                     (2,DefeatCause.Obstacle),(3,DefeatCause.Obstacle),(1,DefeatCause.None),(2,DefeatCause.None),(3,DefeatCause.None)})
            {
                bool victory=result.Item2==DefeatCause.None;
                UiSessionContext.Result=new RunUiSummary { night=result.Item1, victory=victory,defeatCause=result.Item2,
                    elapsedMs=victory?228000:16200,objectiveProgress=victory?(result.Item1==1?60:result.Item1==2?100:50):18,saveOutcome=SaveStatus.Saved };
                SceneManager.LoadScene(victory?"WinScene":"DeathScene");
                if (ObserveOpening != null)
                {
                    await Awaitable.NextFrameAsync();
                    await ObserveOpening(victory ? "win-opening" : "defeat-opening");
                }
                await Settled();
                await Frame((victory?"win-":"defeat-")+result.Item1+"-"+result.Item2);
            }
            if (InspectResults != null) await InspectResults();
        }
        catch (Exception ex) { Debug.LogException(ex); exitCode = 1; }
        finally
        {
            GuestSession.Clear();
            EditorApplication.Exit(exitCode);
        }
    }

    static async Awaitable Journals()
    {
        var menu=UnityEngine.Object.FindFirstObjectByType<MetaMenuController>();
        var records=menu.view.records.GetComponentInChildren<UiSectionTabs>(true);
        var board=menu.view.leaderboard.GetComponentInChildren<UiSectionTabs>(true);
        await Frame("night-selection",menu.view.choose.onClick.Invoke);
        if (!menu.ChooseNightVisible || menu.view.chapterActions[1].interactable)
            throw new InvalidOperationException("Nights must open chapter selection with Night 2 locked on a fresh save.");
        menu.view.chooseNight.back.onClick.Invoke();
        if (!menu.view.home.gameObject.activeInHierarchy)
            throw new InvalidOperationException("Back from chapter selection must return to Home.");
        await Frame("history-empty",()=>{menu.ShowRecords(); records.Select(1);});
        await Frame("badges-locked",()=>records.Select(2));
        await Frame("rankings-empty",menu.ShowLeaderboard);
        await Frame("guest-form",()=>board.Select(1));
        menu.view.nickname.text="x";
        var safe=menu.GetComponentInParent<UiRoot>().safeArea;
        await Frame("guest-validation",()=>menu.view.register.onClick.Invoke());
        await Frame("submissions-empty",()=>{CloseNotice(safe); board.Select(2);});
        await Frame("offline-notice",()=>UiDialog.Notice(menu.transform,"Leaderboard","You’re offline. Saved times are still available."));
        CloseNotice(safe);
        await Frame("loading-notice",()=>UiDialog.Notice(menu.transform,"Connecting","Fetching tonight’s fastest times…",true));
        CloseNotice(safe);

        var pending=new RunSubmission { runId="preview-night-2",nightId=2,elapsedMs=245000 };
        var rejected=new RunSubmission { runId="preview-night-1",nightId=1,elapsedMs=77000 };
        var store=new LocalStore();
        var progress=new ProgressData
        {
            unlockedNight=3, completedNightIds=new[]{1,2}, badgeIds=new[]{"First Night"},
            bestTimes=new[]{new NightBest{nightId=1,rulesVersion="standard-v4",elapsedMs=125400}},
            recentResults=new[]{
                new RunRecord{nightId=2,outcome="Victory",failureCause="None",elapsedActiveMs=245000},
                new RunRecord{nightId=3,outcome="Defeat",failureCause="Shadow",elapsedActiveMs=42100},
                new RunRecord{nightId=1,outcome="Victory",failureCause="None",elapsedActiveMs=125400}},
            lastVictory=pending,
            pendingSubmissions=new[]{
                new PendingSubmission{submission=pending},
                new PendingSubmission{submission=rejected,status=PendingSubmission.Rejected,rejectionCode="preview-rejected"}},
            leaderboardCache=new LeaderboardCache{nightId=1,fetchedAtUtc="2026-11-19T11:00:00Z",entries=new[]{
                new LeaderboardEntry{rank=1,nickname="UnderTheCovers16",elapsedMs=125400},
                new LeaderboardEntry{rank=2,nickname="QuietRoom",elapsedMs=131100},
                new LeaderboardEntry{rank=3,nickname="MoonRake",elapsedMs=144000}}}
        };
        store.SaveProgress(progress);
        await Frame("night-selection-progress",menu.ShowChooseNight);
        if (!menu.view.chapterActions[2].interactable)
            throw new InvalidOperationException("The saved campaign must make Night 3 available.");
        GuestSession.Save(new GuestSessionData{nickname="QuietRoom",bearerToken="local-preview",deletionId="local-preview"});
        await Frame("campaign-populated",()=>{menu.ShowRecords(); records.Select(0);});
        await Frame("history-populated",()=>records.Select(1));
        await Frame("badges-earned",()=>records.Select(2));
        await Frame("rankings-populated",()=>{menu.ShowLeaderboard(); board.Select(0);});
        await Frame("guest-registered",()=>board.Select(1));
        await Frame("submissions-populated",()=>board.Select(2));
        await Frame("help-phone",()=>menu.guidance.ShowHelp(null));
        await Frame("help-threats",()=>menu.guidance.help.primary.onClick.Invoke());
        await Frame("help-shadow",()=>menu.guidance.help.primary.onClick.Invoke());
        menu.guidance.CloseHelp();

        void CloseNotice(Transform parent)
        {
            var cover=parent.GetComponentInChildren<UiDialogCover>();
            if(cover!=null) UnityEngine.Object.Destroy(cover.gameObject);
        }
    }

    static async Awaitable Play()
    {
        var menu=UnityEngine.Object.FindFirstObjectByType<MetaMenuController>();
        menu.ShowChooseNight();
        menu.view.chapterActions[0].onClick.Invoke();
        bool covered=false;
        for (int i=0; i<90 && UiSceneTransition.IsLoading; i++)
        {
            await Awaitable.NextFrameAsync();
            var curtain=UnityEngine.Object.FindFirstObjectByType<UiSceneTransition>()?.GetComponentInChildren<CanvasGroup>();
            if (!covered && curtain!=null && curtain.alpha>.93f)
            {
                await Capture("scene-curtain");
                covered=true;
            }
        }
        float deadline=Time.realtimeSinceStartup+5;
        while (UiSceneTransition.IsLoading && Time.realtimeSinceStartup<deadline) await Awaitable.NextFrameAsync();
        if (!covered || UiSceneTransition.IsLoading || SceneManager.GetActiveScene().name!="GameScene")
            throw new InvalidOperationException("Title to Night 1 did not complete through the authored curtain.");

        foreach (var name in new[]{"GameScene","Night2Scene","Night3Scene"})
        {
            if(SceneManager.GetActiveScene().name!=name) SceneManager.LoadScene(name);
            await Settled();
            await Frame(name+"-briefing");
            var guide=UnityEngine.Object.FindFirstObjectByType<NightBriefingPresenter>();
            guide.briefing.primary.onClick.Invoke();
            await Frame(name+"-countdown");
            float until = Time.realtimeSinceStartup + 3.5f;
            while (Time.realtimeSinceStartup < until) await Awaitable.NextFrameAsync();
            if (name=="Night3Scene") await Frame("night-3-flashlight");
            await RaisePhoneForCapture(name);
            // Hold one playable pose while the visual observer reads multiple viewports.
            // Otherwise a slow capture lets the untended lane game lose mid-specimen.
            float clock = Time.timeScale;
            try
            {
                Time.timeScale = 0;
                await Frame(name+"-phone-hud");
            }
            finally { Time.timeScale = clock; }
            PlayerScript.Instance.PutPhoneAway();
            var binder=UnityEngine.Object.FindFirstObjectByType<GameUiBinder>();
            await Frame(name+"-pause",binder.ShowPause);
            if (name=="GameScene")
            {
                await Frame("game-confirm",()=>binder.retryAction.onClick.Invoke());
                var confirm=binder.transform.GetComponentInChildren<UiDialogCover>();
                confirm.GetComponent<UiPageView>().back.onClick.Invoke();
                await Frame("resume-countdown",binder.Resume);
            }
            var presenter=UnityEngine.Object.FindFirstObjectByType<DefeatPresentation>();
            await Frame(name+"-terminal",()=>presenter.Show(name=="GameScene"?DefeatCause.Mother:DefeatCause.Obstacle,NightController.Instance.NightId));
            if (name == "Night2Scene")
            {
                presenter.overlay.SetActive(false);
                await Frame("Night2Scene-Father-terminal", () => presenter.Show(DefeatCause.Father, 2));
            }
            if (name == "Night3Scene")
            {
                presenter.overlay.SetActive(false);
                await Frame("Night3Scene-Shadow-terminal", () => presenter.Show(DefeatCause.Shadow, 3));
            }
        }
    }

    static async Awaitable RaisePhoneForCapture(string scene)
    {
        var player = PlayerScript.Instance;
        var visual = player.PlayerVisual;
        player.PullPhoneOut();
        double deadline = Time.realtimeSinceStartupAsDouble + 3;
        while (Time.realtimeSinceStartupAsDouble < deadline)
        {
            await Awaitable.NextFrameAsync();
            if (Vector3.Distance(visual.transform.localPosition, visual.revealedPosition) > .001f)
                continue;
            var glass = visual.PhoneScreenBounds;
            var camera = Camera.main;
            if (camera == null || !visual.IsPointOnPhoneScreen(glass.center)) continue;
            var low = camera.WorldToViewportPoint(glass.min);
            var high = camera.WorldToViewportPoint(glass.max);
            if (low.z > 0 && low.x >= 0 && low.y >= 0 && high.x <= 1 && high.y <= 1)
                return;
        }
        throw new InvalidOperationException(scene + " did not present its powered phone glass in the camera.");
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
        if (ObserveOpening != null && show != null) await ObserveOpening(name);
        await Settled();
        await Capture(name);
    }

    static async Awaitable Capture(string name)
    {
        if (Inspect != null) { await Inspect(name); return; }
        await Awaitable.EndOfFrameAsync();
        var image=ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(Output+name+".png",image.EncodeToPNG());
        UnityEngine.Object.Destroy(image);
        File.AppendAllText(Output+"frames.txt",$"{name}: {SceneManager.GetActiveScene().name}, {Screen.width}x{Screen.height}, text {UiRoot.TextScale}, safe={Screen.safeArea}\n");
        File.AppendAllLines(Output+"layout.txt",UiLayoutAudit.Validate().Select(error=>$"{name}: {error}"));
    }
}
