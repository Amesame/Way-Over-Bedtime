using System;
using System.IO;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using WayOverBedtime.Data;

// Copy into Assets/Editor in the review project. Screens are staged here for visual inspection.
// GuidancePointerTests exercises the shipping controls through the Input System.
public static partial class JourneyReview
{
    private static string output;
    private static EditorWindow window;
    private static int index720, index576, index480, indexTablet;

    public static void Run()
    {
        output = Environment.GetEnvironmentVariable("WOB_REVIEW_OUTPUT");
        Directory.CreateDirectory(output);
        LocalStore.EditorRootOverride = Path.Combine(Path.GetTempPath(), "wob-journey-" + Guid.NewGuid().ToString("N"));
        new LocalStore().SavePreferences(new PreferencesData { tutorialSeen = true, textScale = 1 });
        EditorSceneManager.OpenScene("Assets/Scenes/TitleScene.unity");
        EditorSettings.enterPlayModeOptionsEnabled = true;
        EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;
        var assembly = typeof(EditorWindow).Assembly;
        var sizesType = assembly.GetType("UnityEditor.GameViewSizes");
        var sizes = typeof(ScriptableSingleton<>).MakeGenericType(sizesType).GetProperty("instance").GetValue(null);
        var group = sizesType.GetProperty("currentGroup", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).GetValue(sizes);
        window = EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));
        int AddSize(int height,int width=1280)
        {
            var type = group.GetType();
            int index = (int)type.GetMethod("GetBuiltinCount").Invoke(group, null) +
                        (int)type.GetMethod("GetCustomCount").Invoke(group, null);
            var size = Activator.CreateInstance(assembly.GetType("UnityEditor.GameViewSize"),
                Enum.Parse(assembly.GetType("UnityEditor.GameViewSizeType"), "FixedResolution"), width, height, "Journey " + height);
            type.GetMethod("AddCustomSize").Invoke(group, new[] { size });
            return index;
        }
        index720 = AddSize(720);
        index576 = AddSize(576);
        if (Environment.GetEnvironmentVariable("WOB_REVIEW_FAMILY") == "startup") index480 = AddSize(480,640);
        if (Environment.GetEnvironmentVariable("WOB_REVIEW_FAMILY") == "result-touch") indexTablet = AddSize(768,1024);
        window.GetType().GetProperty("selectedSizeIndex").SetValue(window, index720);
        window.Focus();
        EditorApplication.playModeStateChanged += Entered;
        EditorApplication.isPlaying = true;
    }

    private static async void Entered(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredPlayMode) return;
        try
        {
            if (Environment.GetEnvironmentVariable("WOB_REVIEW_FAMILY") == "result-touch")
            {
                await TabletResultTouches();
                EditorApplication.Exit(0);
                return;
            }
            if (Environment.GetEnvironmentVariable("WOB_REVIEW_FAMILY") == "hud")
            {
                await HudEdgeTouches();
                EditorApplication.Exit(0);
                return;
            }
            if (Environment.GetEnvironmentVariable("WOB_REVIEW_FAMILY") == "startup")
            {
                await StartupTouches();
                EditorApplication.Exit(0);
                return;
            }
            foreach (var config in new[] { (720,160,0), (576,240,65), (576,320,0) })
            {
                if (Environment.GetEnvironmentVariable("WOB_REVIEW_FAMILY") == "touch" &&
                    int.TryParse(Environment.GetEnvironmentVariable("WOB_TOUCH_DPI"),out int dpi) && dpi != config.Item2) continue;
                SceneManager.LoadScene("TitleScene");
                window.GetType().GetProperty("selectedSizeIndex").SetValue(window, config.Item1 == 720 ? index720 : index576);
                UiRoot.EditorDpiOverride = config.Item2;
                UiRoot.EditorSafeAreaOverride = new Rect(config.Item3, 0, 1280-config.Item3, config.Item1);
                await Settle();
                if (Screen.width != 1280 || Screen.height != config.Item1) throw new Exception($"Expected 1280x{config.Item1}. Game View rendered {Screen.width}x{Screen.height}.");
                var prefix = config.Item1 + "-" + config.Item2 + "-" + config.Item3 + "-";
                var menu = UnityEngine.Object.FindFirstObjectByType<MetaMenuController>();
                if (Environment.GetEnvironmentVariable("WOB_REVIEW_FAMILY") == "touch")
                {
                    await TouchJourney(prefix, menu, config.Item2);
                    continue;
                }
                if (Environment.GetEnvironmentVariable("WOB_REVIEW_FAMILY") == "type")
                {
                    if (config.Item2 == 240) await MatchedTypeStudy();
                    continue;
                }
                if (Environment.GetEnvironmentVariable("WOB_REVIEW_FAMILY") == "results")
                {
                    await Results(prefix, config.Item2 == 160);
                    continue;
                }
                if (Environment.GetEnvironmentVariable("WOB_REVIEW_FAMILY") == "gameplay")
                {
                    if (config.Item2 != 320) await Gameplay(prefix, config.Item2 == 160);
                    continue;
                }
                if (Environment.GetEnvironmentVariable("WOB_REVIEW_FAMILY") == "journals")
                {
                    await Journals(prefix, menu, config.Item2 == 240);
                    continue;
                }
                menu.ShowChooseNight();
                await Capture(prefix + "chapters");
                var guide = menu.guidance;
                guide.OpenHelpFrom(menu.view.chooseNight);
                for (int i = 0; i < 3; i++)
                {
                    await Capture(prefix + "lesson" + (i+1));
                    if (i == 1 && config.Item2 == 240) await TypeSpecimens(guide);
                    guide.help.primary.onClick.Invoke();
                }
                foreach (var scene in new[] {"GameScene", "Night2Scene", "Night3Scene"})
                {
                    SceneManager.LoadScene(scene);
                    await Capture(prefix + scene);
                }
            }
            EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }

    private static async Awaitable Results(string prefix, bool all)
    {
        var causes = new[] { WayOverBedtime.Core.DefeatCause.Mother, WayOverBedtime.Core.DefeatCause.Father,
            WayOverBedtime.Core.DefeatCause.Shadow, WayOverBedtime.Core.DefeatCause.Obstacle,
            WayOverBedtime.Core.DefeatCause.Obstacle };
        int[] nights = { 1, 2, 3, 2, 3 };
        for (int i=0; i<(all ? causes.Length : 1); i++)
        {
            UiSessionContext.Result = new RunUiSummary { night=nights[i], defeatCause=causes[i],
                objectiveProgress=33, elapsedMs=91650, saveOutcome=SaveStatus.Saved };
            SceneManager.LoadScene("DeathScene");
            await Capture(prefix + causes[i] + nights[i]);
        }
        for (int night=1; night<=3; night++)
        {
            UiSessionContext.Result = new RunUiSummary { night=night, victory=true, elapsedMs=122370,
                newlyUnlockedNight=night<3 ? night+1 : 0, submissionEligible=true,
                awardedBadges=night==1 ? new[]{"First Night"} : night==3 ? new[]{"Wide Awake"} : Array.Empty<string>(),
                objectiveProgress=night==1 ? 60 : night==2 ? 100 : 50, saveOutcome=SaveStatus.Saved };
            SceneManager.LoadScene("WinScene");
            await Capture(prefix + "clear" + night);
        }
        if (!all) return;
        foreach (var status in new[]{SaveStatus.Failed,SaveStatus.FutureSchemaPreserved})
        {
            UiSessionContext.Result = new RunUiSummary { night=1, victory=true, saveOutcome=status };
            SceneManager.LoadScene("WinScene");
            await Capture(prefix + status);
        }
        UiSessionContext.Result = null;
        SceneManager.LoadScene("WinScene");
        await Capture(prefix + "empty");
    }

    private static async Awaitable Gameplay(string prefix,bool compare)
    {
        foreach (string name in new[]{"GameScene","Night2Scene","Night3Scene"})
        {
            SceneManager.LoadScene(name);
            await Settle();
            var guide = UnityEngine.Object.FindFirstObjectByType<NightBriefingPresenter>();
            guide.briefing.primary.onClick.Invoke();
            await Capture(prefix+name+"-prepare");
            while (NightController.Instance.Phase == WayOverBedtime.Core.NightPhase.Preparation)
                await Awaitable.NextFrameAsync();
            PlayerScript.Instance.PullPhoneOut();
            await Capture(prefix+name+"-phone");
            if (compare && name == "GameScene")
            {
                // Freeze the world at one pose; change one render layer per frame.
                Time.timeScale = 0;
                var spill = UnityEngine.Object.FindFirstObjectByType<PhoneLightBinding>();
                var spillArt = spill.GetComponent<SpriteRenderer>();
                var spot = GameObject.Find("Spot Light 2D").GetComponent<UnityEngine.Rendering.Universal.Light2D>();
                var glass = UnityEngine.Object.FindFirstObjectByType<PhoneScreenSurface>();
                var bezel = glass.GetComponentInParent<PlayerVisualScript>().GetComponent<SpriteRenderer>();
                await Capture(prefix+"light-base");
                spill.enabled = false;
                spillArt.enabled = false;
                await Capture(prefix+"light-no-spill");
                spillArt.enabled = true;
                spill.enabled = true;
                spot.enabled = false;
                await Capture(prefix+"light-no-spot");
                spot.enabled = true;
                bezel.enabled = false;
                await Capture(prefix+"light-no-bezel");
                bezel.enabled = true;
                var unlit = new Material(Shader.Find("Sprites/Default"));
                var layers = glass.GetComponentsInChildren<SpriteRenderer>().Where(r=>r.enabled).ToArray();
                var original = layers.Select(r=>r.sharedMaterial).ToArray();
                foreach (var layer in layers) layer.sharedMaterial=unlit;
                await Capture(prefix+"light-unlit-glass");
                for(int i=0;i<layers.Length;i++) layers[i].sharedMaterial=original[i];
                UnityEngine.Object.Destroy(unlit);
                Time.timeScale = 1;
            }
            PlayerScript.Instance.PutPhoneAway();
            await Capture(prefix+name+"-hidden");
            var binder = UnityEngine.Object.FindFirstObjectByType<GameUiBinder>();
            binder.ShowPause();
            await Capture(prefix+name+"-pause");
            binder.Resume();
            await Capture(prefix+name+"-resume");
        }
    }

    private static async Awaitable Journals(string prefix,MetaMenuController menu,bool extended)
    {
        var store = new LocalStore();
        store.SaveProgress(new ProgressData());
        GuestSession.Clear();
        var v = menu.view;
        menu.ShowRecords();
        var records = v.records.GetComponentInChildren<UiSectionTabs>(true);
        records.Select(0);
        await Capture(prefix+"campaign");
        records.Select(1);
        await Capture(prefix+"history-empty");
        menu.ShowLeaderboard();
        var board = v.boardTabs;
        board.Select(0);
        await Capture(prefix+"unfetched");
        board.Select(1);
        await Capture(prefix+"guest");
        v.nickname.text = "x";
        v.register.onClick.Invoke();
        await Capture(prefix+"invalid");
        if (extended)
        {
            UiRoot.EditorKeyboardHeight = 240;
            await Capture(prefix+"keyboard");
            UiRoot.EditorKeyboardHeight = null;
        }
        board.Select(2);
        await Capture(prefix+"submissions-empty");
        var offered = new RunSubmission {runId="journal-offer",nightId=2,elapsedMs=165000};
        var pending = new RunSubmission {runId="journal-pending",nightId=1,elapsedMs=175000};
        var saved = new ProgressData {unlockedNight=3,completedNightIds=new[]{1,2},badgeIds=new[]{"First Night"},
            recentResults=new[]{new RunRecord {nightId=2,outcome="Victory",elapsedActiveMs=165000},
                new RunRecord {nightId=3,outcome="Defeat",failureCause="Shadow",elapsedActiveMs=42000}},
            lastVictory=offered,pendingSubmissions=new[]{new PendingSubmission {submission=pending}},
            bestTimes=new[]{new NightBest {nightId=1,rulesVersion="standard-v4",elapsedMs=175000}},
            leaderboardCache=new LeaderboardCache {nightId=1,fetchedAtUtc="2026-11-19T11:00:00Z",
                entries=new[]{new LeaderboardEntry {rank=1,nickname="UnderTheCovers16",elapsedMs=125400},
                new LeaderboardEntry {rank=2,nickname="QuietRoom",elapsedMs=148000}}}};
        store.SaveProgress(saved);
        GuestSession.Save(new GuestSessionData {guestId="fixture",nickname="UnderTheCovers16",bearerToken="review-only"});
        menu.ShowRecords();
        records.Select(0);
        await Capture(prefix+"campaign-progress");
        records.Select(1);
        await Capture(prefix+"history");
        records.Select(2);
        await Capture(prefix+"badges");
        menu.ShowLeaderboard();
        board.Select(0);
        await Capture(prefix+"rankings");
        board.Select(2);
        await Capture(prefix+"submissions");
        if (extended)
        {
            UiRoot.Apply(new PreferencesData {textScale=2});
            menu.ShowRecords();
            records.Select(0);
            await Capture(prefix+"campaign-200");
            records.Select(2);
            await Capture(prefix+"badges-200");
            menu.ShowLeaderboard();
            board.Select(0);
            await Capture(prefix+"rankings-200");
            board.Select(1);
            await Capture(prefix+"guest-200");
            UiRoot.Apply(new PreferencesData());
        }
    }

    // Review-only TTF files live in Assets/ReviewFonts in the disposable project.
    private static async Awaitable TypeSpecimens(NightBriefingPresenter guide)
    {
        var original = UiTheme.Production.headingFont;
        var labels = guide.help.GetComponentsInChildren<TMP_Text>().Where(label => label.font == original).ToArray();
        foreach (string name in new[] { "BedroomPencil-Regular", "BedroomPencil-Proof", "AmaticSC-Bold", "RoadRage-Regular" })
        {
            var font = original;
            if (name != "BedroomPencil-Regular")
            {
                var source = AssetDatabase.LoadAssetAtPath<Font>("Assets/ReviewFonts/" + name + ".ttf");
                if (source == null) throw new FileNotFoundException(name);
                font = TMP_FontAsset.CreateFontAsset(source, 64, 8, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA,
                    1024, 1024, AtlasPopulationMode.Dynamic, false);
            }
            foreach (var label in labels)
            {
                label.font = font;
                label.fontSharedMaterial = font.material;
            }
            await Capture("specimen-" + name);
            foreach (var label in labels)
                File.AppendAllText(Path.Combine(output,"type.tsv"),
                    $"{name}\t{label.text}\t{label.fontSize:F1}\t{label.preferredWidth:F1}\t{label.textBounds.size.y:F1}\n");
        }
        foreach (var label in labels)
        {
            label.font = original;
            label.fontSharedMaterial = original.material;
        }
    }

    private static async Awaitable Settle()
    {
        for (int i = 0; i < 4; i++) await Awaitable.NextFrameAsync();
        float until = Time.realtimeSinceStartup + .5f;
        do { await Awaitable.NextFrameAsync(); } while (Time.realtimeSinceStartup < until);
    }

    private static async Awaitable Capture(string name)
    {
        await Settle();
        await Awaitable.EndOfFrameAsync();
        var frame = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(Path.Combine(output, name + ".jpg"), frame.EncodeToJPG(94));
        UnityEngine.Object.Destroy(frame);
        var root = UnityEngine.Object.FindFirstObjectByType<UiRoot>();
        File.AppendAllText(Path.Combine(output,"geometry.tsv"), $"{name}\t{Screen.width}x{Screen.height}\t{UiRoot.ScreenSafeArea}\t{root.safeArea.rect.size}\t{UiRoot.TextScale}\t{string.Join(" | ", UiLayoutAudit.Validate())}\n");
    }
}
