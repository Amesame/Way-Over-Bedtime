using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using WayOverBedtime.Core;
using WayOverBedtime.Data;
using Object = UnityEngine.Object;

/// <summary>Native Game View evidence using isolated saves; never uploads or alters player progress.</summary>
public static class VisualPolishV2Review
{
    public static string Status { get; private set; } = "Idle";
    private static string output, priorStorage;
    private static EnterPlayModeOptions priorOptions;
    private static bool priorOptionsEnabled;
    [MenuItem("Tools/Way Over Bedtime/Visual Polish V2/Capture review")]
    public static void Run()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode before capturing review.");
        output = Path.GetFullPath(Path.Combine(Application.dataPath, "../../docs/visual-polish-v2/integration-evidence"));
        Directory.CreateDirectory(output);
        priorStorage = LocalStore.EditorRootOverride;
        LocalStore.EditorRootOverride = Path.Combine(Path.GetTempPath(), "wob-v2-review-" + Guid.NewGuid().ToString("N"));
        new LocalStore().SavePreferences(new PreferencesData { tutorialSeen = true, reducedMotion = true });
        priorOptionsEnabled = EditorSettings.enterPlayModeOptionsEnabled; priorOptions = EditorSettings.enterPlayModeOptions;
        EditorSettings.enterPlayModeOptionsEnabled = true; EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;
        SetSize(1280, 720);
        EditorSceneManager.OpenScene("Assets/Scenes/TitleScene.unity");
        EditorApplication.playModeStateChanged += Changed;
        Status = "Starting"; EditorApplication.isPlaying = true;
    }
    public static void SetSize(int width, int height)
    {
        var assembly = typeof(EditorWindow).Assembly;
        var sizesType = assembly.GetType("UnityEditor.GameViewSizes");
        var sizes = typeof(ScriptableSingleton<>).MakeGenericType(sizesType).GetProperty("instance").GetValue(null);
        var group = sizesType.GetProperty("currentGroup", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).GetValue(sizes);
        int count = (int)group.GetType().GetMethod("GetBuiltinCount").Invoke(group, null) + (int)group.GetType().GetMethod("GetCustomCount").Invoke(group, null);
        string label = "Artwork V2 " + width + "x" + height;
        int index = -1;
        for (int i = 0; i < count; i++)
        {
            var item = group.GetType().GetMethod("GetGameViewSize").Invoke(group, new object[] { i });
            var type = item.GetType();
            if ((int)type.GetProperty("width").GetValue(item) == width && (int)type.GetProperty("height").GetValue(item) == height) { index = i; break; }
        }
        if (index < 0)
        {
            var item = Activator.CreateInstance(assembly.GetType("UnityEditor.GameViewSize"), Enum.Parse(assembly.GetType("UnityEditor.GameViewSizeType"), "FixedResolution"), width, height, label);
            group.GetType().GetMethod("AddCustomSize").Invoke(group, new[] { item }); index = count;
        }
        var window = EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));
        window.GetType().GetProperty("selectedSizeIndex").SetValue(window, index); window.Focus();
        UiRoot.EditorDpiOverride = 160;
    }
    private static async void Changed(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredEditMode)
        {
            LocalStore.EditorRootOverride = priorStorage; UiRoot.EditorDpiOverride = 0;
            UiRoot.EditorSafeAreaOverride = null;
            EditorSettings.enterPlayModeOptionsEnabled = priorOptionsEnabled; EditorSettings.enterPlayModeOptions = priorOptions;
            EditorApplication.playModeStateChanged -= Changed;
            return;
        }
        if (state != PlayModeStateChange.EnteredPlayMode) return;
        try
        {
            await Settle(); await Frame("home");
            var menu = Object.FindFirstObjectByType<MetaMenuController>();
            menu.ShowChooseNight(); await Frame("night-selection");
            menu.HidePanels(); menu.ShowSettings(); await Frame("settings");
            menu.HidePanels(); menu.ShowRecords(); await Frame("records");
            menu.HidePanels(); menu.ShowLeaderboard(); await Frame("rankings");
            menu.HidePanels(); menu.guidance.OpenHelpFrom(menu.view.home); await Frame("help-phone");
            for (int night = 1; night <= 3; night++)
            {
                SceneManager.LoadScene(UiSessionContext.SceneForNight(night)); await Settle();
                var guidance = Object.FindFirstObjectByType<NightBriefingPresenter>();
                await Frame("night-" + night + "-briefing");
                UiRoot.Apply(new PreferencesData { tutorialSeen = true, textScale = 2, reducedMotion = true });
                await Frame("night-" + night + "-briefing-large");
                UiRoot.Apply(new PreferencesData { tutorialSeen = true, reducedMotion = true });
                guidance.briefing.primary.onClick.Invoke(); await Settle(3.2f);
                PlayerScript.Instance.PullPhoneOut(); await Settle(.15f);
                NightController.Instance.SetPaused(true); Object.FindFirstObjectByType<GameUiBinder>().preparation.gameObject.SetActive(false);
                await Frame("night-" + night + "-phone");
                NightController.Instance.SetPaused(false);
                while (NightController.Instance.IsPaused) await Awaitable.NextFrameAsync();
                NightController.Instance.ReportEnemyFailure(night == 1 ? DefeatCause.Mother : night == 2 ? DefeatCause.Father : DefeatCause.Shadow);
                await Frame("night-" + night + "-terminal");
            }
            foreach (var cause in new[] { DefeatCause.None, DefeatCause.Mother, DefeatCause.Father, DefeatCause.Shadow, DefeatCause.Obstacle })
            {
                int night = cause == DefeatCause.Mother || cause == DefeatCause.None ? 1 : cause == DefeatCause.Father ? 2 : 3;
                UiSessionContext.Result = new RunUiSummary { runId = "review-" + cause, night = night, victory = cause == DefeatCause.None,
                    defeatCause = cause, elapsedMs = 125000, objectiveProgress = 12, saveOutcome = SaveStatus.Saved };
                SceneManager.LoadScene(cause == DefeatCause.None ? "WinScene" : "DeathScene"); await Settle();
                await Frame("result-" + cause);
                UiRoot.Apply(new PreferencesData { tutorialSeen = true, textScale = 2, reducedMotion = true });
                await Frame("result-" + cause + "-large");
            }
            UiSessionContext.NextMode = RunMode.Practice;
            SceneManager.LoadScene("Night3Scene"); await Settle();
            while (NightController.Instance.Phase == NightPhase.Preparation || NightController.Instance.Phase == NightPhase.Menu) await Awaitable.NextFrameAsync();
            await Frame("practice-opening");
            Status = "Complete";
            File.WriteAllText(Path.Combine(output, "review-status.txt"), "Native Unity Game View captures. Isolated local data; no HTTP submissions.\n");
        }
        catch (Exception exception) { Status = "Failed: " + exception.Message; Debug.LogException(exception); }
        finally { UiSessionContext.Result = null; UiSessionContext.NextMode = RunMode.Standard; EditorApplication.isPlaying = false; }
    }
    private static async Awaitable Settle(float seconds = .35f)
    {
        float until = Time.realtimeSinceStartup + seconds;
        do { await Awaitable.NextFrameAsync(); } while (Time.realtimeSinceStartup < until);
    }
    private static async Awaitable Frame(string name)
    {
        Status = name; await Settle(); await Awaitable.EndOfFrameAsync();
        var texture = ScreenCapture.CaptureScreenshotAsTexture();
        try { File.WriteAllBytes(Path.Combine(output, name + ".png"), texture.EncodeToPNG()); }
        finally { Object.Destroy(texture); }
    }
}
