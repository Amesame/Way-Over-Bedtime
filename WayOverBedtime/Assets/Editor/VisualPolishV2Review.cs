using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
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
    private sealed class Profile
    {
        public int width, height, dpi;
        public string safe;
        public Rect SafeRect => parse(safe, width, height);
        private static Rect parse(string value, int w, int h)
        {
            if (string.IsNullOrEmpty(value)) return new Rect(0, 0, w, h);
            var parts = value.Split(',').Select(p => float.Parse(p, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            return new Rect(parts[0], parts[1], parts[2], parts[3]);
        }
    }

    // Device profile plus layout regressions at 16:9 and the user's short landscape ratio.
    private static readonly Profile[] Profiles =
    {
        new Profile { width = 2712, height = 1220, dpi = 460 },
        new Profile { width = 1280, height = 720, dpi = 160 },
        new Profile { width = 1280, height = 576, dpi = 160 }
    };

    public static string Status { get; private set; } = "Idle";
    private static string output, priorStorage, caseFolder;
    private static EnterPlayModeOptions priorOptions;
    private static bool priorOptionsEnabled;
    private static string priorScene;
    private static Profile profile;
    private static float textScale = 1f;
    private static readonly StringBuilder manifest = new StringBuilder();
    private static bool modalsOnly;

    [MenuItem("Tools/Way Over Bedtime/Visual Polish V2/Capture review")]
    public static void Run() => RunProfile(0, 1f);

    public static void RunModalProfile(int profileIndex)
    {
        RunProfile(profileIndex, 1f);
        modalsOnly = true;
    }

    /// <summary>Capture every layout group for one mandatory profile and one text scale.</summary>
    public static void RunProfile(int profileIndex, float textScale)
    {
        if (profileIndex < 0 || profileIndex >= Profiles.Length)
            throw new ArgumentOutOfRangeException(nameof(profileIndex), profileIndex, "Profile index runs from 0 to " + (Profiles.Length - 1) + ".");
        bool scaleAllowed = Mathf.Approximately(textScale, 1f) || Mathf.Approximately(textScale, 1.5f) || Mathf.Approximately(textScale, 2f);
        if (!scaleAllowed) throw new ArgumentOutOfRangeException(nameof(textScale), textScale, "Text scale must be 1, 1.5 or 2.");
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode before capturing review.");
        profile = Profiles[profileIndex];
        VisualPolishV2Review.textScale = textScale;
        modalsOnly = false;
        output = Path.GetFullPath(Path.Combine(Application.dataPath, "../../docs/visual-polish-v2/integration-evidence/panel-redesign"));
        caseFolder = Path.Combine(output, DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + "-" + profileIndex + "-" + (textScale * 100f).ToString("0"));
        Directory.CreateDirectory(caseFolder);
        manifest.Clear();
        manifest.AppendLine("state\trequested\tactual\tdpi\tsafe\ttextScale\tscene\tdefects\tpng");
        priorStorage = LocalStore.EditorRootOverride;
        LocalStore.EditorRootOverride = Path.Combine(Path.GetTempPath(), "wob-v2-review-" + Guid.NewGuid().ToString("N"));
        new LocalStore().SavePreferences(new PreferencesData { tutorialSeen = true, reducedMotion = true, textScale = textScale });
        priorOptionsEnabled = EditorSettings.enterPlayModeOptionsEnabled; priorOptions = EditorSettings.enterPlayModeOptions;
        EditorSettings.enterPlayModeOptionsEnabled = true; EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;
        priorScene = EditorSceneManager.GetActiveScene().path;
        SetSize(profile.width, profile.height);
        UiRoot.EditorDpiOverride = profile.dpi;
        UiRoot.EditorSafeAreaOverride = profile.SafeRect;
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
    }

    private static async void Changed(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredEditMode)
        {
            LocalStore.EditorRootOverride = priorStorage; UiRoot.EditorDpiOverride = 0;
            UiRoot.EditorSafeAreaOverride = null;
            EditorSettings.enterPlayModeOptionsEnabled = priorOptionsEnabled; EditorSettings.enterPlayModeOptions = priorOptions;
            EditorApplication.playModeStateChanged -= Changed;
            if (!string.IsNullOrEmpty(priorScene)) EditorSceneManager.OpenScene(priorScene);
            return;
        }
        if (state != PlayModeStateChange.EnteredPlayMode) return;
        try
        {
            await Inventory();
            Status = "Complete";
            File.WriteAllText(Path.Combine(caseFolder, "manifest.tsv"), manifest.ToString());
            File.WriteAllText(Path.Combine(caseFolder, "status.txt"),
                "Native Unity Game View captures. Isolated local data; no HTTP submissions.\n"
                + "Profile " + profile.width + "x" + profile.height + " at " + profile.dpi + " dpi, safe " + profile.safe + ", text scale " + textScale + ".\n");
        }
        catch (Exception exception)
        {
            Status = "Failed: " + exception.Message;
            File.WriteAllText(Path.Combine(caseFolder, "manifest.tsv"), manifest.ToString());
            File.WriteAllText(Path.Combine(caseFolder, "failed.txt"), exception.ToString());
            Debug.LogException(exception);
        }
        finally
        {
            UiSessionContext.Result = null; UiSessionContext.NextMode = RunMode.Standard;
            EditorApplication.isPlaying = false;
        }
    }

    private static async Awaitable Inventory()
    {
        if (modalsOnly)
        {
            await Settle();
            await CaptureDialogs(Object.FindFirstObjectByType<MetaMenuController>());
            return;
        }
        await Settle(); await Frame("home");
        var menu = Object.FindFirstObjectByType<MetaMenuController>();
        menu.ShowChooseNight(); await Frame("chapters");
        menu.HidePanels(); menu.ShowSettings(); await Frame("settings-audio");
        var settingsTabs = menu.view.settings.GetComponentInChildren<UiSectionTabs>(true);
        if (settingsTabs != null)
            for (int tab = 1; tab < settingsTabs.sections.Length; tab++)
            { settingsTabs.Select(tab); await Frame("settings-" + tab); }
        menu.HidePanels(); menu.ShowRecords(); await Frame("records");
        var recordsTabs = menu.view.records.GetComponentInChildren<UiSectionTabs>(true);
        if (recordsTabs != null)
            for (int tab = 1; tab < recordsTabs.sections.Length; tab++)
            { recordsTabs.Select(tab); await Frame("records-" + tab); }
        menu.HidePanels(); menu.ShowLeaderboard(); await Frame("leaderboard");
        // The guest tab carries the nickname field; the rankings tab alone cannot show its inset.
        var sections = menu.view.leaderboard.GetComponentInChildren<UiSectionTabs>(true);
        if (sections != null)
        {
            sections.Select(1); await Frame("leaderboard-guest");
            sections.Select(2); await Frame("leaderboard-submissions");
            sections.Select(0);
        }
        menu.HidePanels();
        menu.guidance.OpenHelpFrom(menu.view.home); await Frame("help-1");
        menu.guidance.help.primary.onClick.Invoke(); await Frame("help-2");
        menu.guidance.help.primary.onClick.Invoke(); await Frame("help-3");
        menu.guidance.help.back.onClick.Invoke(); await Frame("help-back");
        menu.guidance.CloseHelp(); await Frame("home-return");
        await CaptureDialogs(menu);
        for (int night = 1; night <= 3; night++)
        {
            await Load(UiSessionContext.SceneForNight(night), "night-" + night + "-load");
            var guidance = Object.FindFirstObjectByType<NightBriefingPresenter>();
            await Frame("night-" + night + "-briefing");
            guidance.briefing.primary.onClick.Invoke(); await Settle(3.4f);
            await Frame("night-" + night + "-hidden");
            PlayerScript.Instance.PullPhoneOut(); await WaitFor(() => PlayerScript.Instance.IsHoldingPhone(), .6f, "night-" + night + "-reveal");
            await Frame("night-" + night + "-revealed");
            PlayerScript.Instance.PutPhoneAway(); await Settle(.4f);
            PlayerScript.Instance.PullPhoneOut(); await Settle(.4f);
            // Pause through the same path the player uses, so the pause sheet is what is captured.
            var binder = Object.FindFirstObjectByType<GameUiBinder>();
            binder.ShowPause();
            binder.preparation.gameObject.SetActive(false);
            await Frame("night-" + night + "-paused");
            binder.Resume();
            // Resume runs a short preparation countdown before play returns.
            await Settle(4.5f);
            NightController.Instance.ReportEnemyFailure(night == 1 ? DefeatCause.Mother : night == 2 ? DefeatCause.Father : DefeatCause.Shadow);
            await Settle(.6f);
            await Frame("night-" + night + "-caught");
        }
        foreach (var cause in new[] { DefeatCause.None, DefeatCause.Obstacle })
        {
            UiSessionContext.Result = new RunUiSummary
            {
                runId = "review-" + cause, night = cause == DefeatCause.None ? 1 : 2, victory = cause == DefeatCause.None,
                defeatCause = cause, elapsedMs = 125000,
                objectiveProgress = cause == DefeatCause.None ? 60 : 12, saveOutcome = SaveStatus.Saved
            };
            await Load(cause == DefeatCause.None ? "WinScene" : "DeathScene", "result-" + cause + "-load");
            await Frame("result-" + cause);
        }
    }

    private static async Awaitable CaptureDialogs(MetaMenuController menu)
    {
        var notice = UiDialog.Notice(menu.transform, "Could not save", "Your progress is still on this device. Try saving again before leaving.");
        await Frame("notice-layout-fixture");
        notice.primary.onClick.Invoke(); await Settle();
        UiDialog.Confirm(menu.transform, "Delete guest?", "Remove your online guest and submitted scores? Local night records stay on this device.", "Delete", () => { });
        await Frame("confirmation-layout-fixture");
        var confirmation = Object.FindObjectsByType<UiPageView>(FindObjectsSortMode.None)
            .First(page => page.gameObject.activeInHierarchy && page.name.StartsWith("Confirmation"));
        confirmation.back.onClick.Invoke(); await Settle();
    }

    private static async Awaitable Load(string scene, string state)
    {
        SceneManager.LoadScene(scene);
        await Settle(.5f);
        await WaitFor(() => SceneManager.GetActiveScene().name == scene, 5f, state);
    }

    private static async Awaitable Settle(float seconds = .35f)
    {
        float until = Time.realtimeSinceStartup + seconds;
        do { await Awaitable.NextFrameAsync(); } while (Time.realtimeSinceStartup < until);
    }

    private static async Awaitable WaitFor(Func<bool> ready, float seconds, string state)
    {
        float until = Time.realtimeSinceStartup + seconds;
        while (!ready())
        {
            if (Time.realtimeSinceStartup > until) throw new TimeoutException("Layout did not settle: " + state);
            await Awaitable.NextFrameAsync();
        }
    }

    private static async Awaitable Frame(string name)
    {
        Status = name;
        if (Screen.width != profile.width || Screen.height != profile.height)
            throw new InvalidOperationException("Game View did not apply requested profile: " + Screen.width + "x" + Screen.height);
        await Settle();
        await Awaitable.EndOfFrameAsync();
        string[] defects;
        try { defects = UiLayoutAudit.Validate(); }
        catch (Exception exception) { defects = new[] { "audit threw: " + exception.Message }; }
        var texture = ScreenCapture.CaptureScreenshotAsTexture();
        try
        {
            string file = name + ".png";
            File.WriteAllBytes(Path.Combine(caseFolder, file), texture.EncodeToPNG());
            manifest.AppendLine(string.Join("\t", name, profile.width + "x" + profile.height,
                Screen.width + "x" + Screen.height, profile.dpi.ToString(), profile.safe ?? "full",
                textScale.ToString("0.##"), SceneManager.GetActiveScene().name, defects.Length.ToString(), file));
            foreach (var defect in defects) manifest.AppendLine("  ! " + defect);
        }
        finally { Object.Destroy(texture); }
    }
}
