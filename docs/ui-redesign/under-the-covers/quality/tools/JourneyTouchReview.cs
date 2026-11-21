using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using WayOverBedtime.Data;
using Phase = UnityEngine.InputSystem.TouchPhase;

public static partial class JourneyReview
{
    private static Touchscreen touch;
    private static int contact;
    private static string configuration;
    private static async Awaitable TabletResultTouches()
    {
        configuration = "1024x768-160-200";
        window.GetType().GetProperty("selectedSizeIndex").SetValue(window,indexTablet);
        UiRoot.EditorDpiOverride = 160;
        UiRoot.EditorSafeAreaOverride = null;
        await Settle();
        Check(Screen.width == 1024 && Screen.height == 768,"Tablet Game View");
        var store = new LocalStore();
        store.SavePreferences(new PreferencesData { textScale=2, tutorialSeen=true });
        touch = InputSystem.AddDevice<Touchscreen>();
        var input = InputSystem.settings;
        var previous = input.editorInputBehaviorInPlayMode;
        input.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        try
        {
            await ReadEnlargedResult(store);
            var run = new RunUiSummary { runId="tablet-retry", night=1, elapsedMs=125400, victory=true,
                objectiveProgress=60, submissionEligible=true, saveOutcome=SaveStatus.Failed };
            async Awaitable<RunResultPresenter> OpenWin()
            {
                UiSessionContext.Result = run;
                SceneManager.LoadScene("WinScene");
                await Settle();
                return UnityEngine.Object.FindFirstObjectByType<RunResultPresenter>();
            }
            var result = await OpenWin();
            await TapControl(result.retrySave,.85f,.5f);
            store.LoadProgress(out var progress);
            Check(run.saveOutcome == SaveStatus.Saved && progress.recentResults.Count(row => row.runId==run.runId)==1 &&
                !result.retrySave.gameObject.activeInHierarchy,"Retry Save records the run once and releases the button");
            await TapControl(result.submit);
            await Arrive("TitleScene");
            Check(UnityEngine.Object.FindFirstObjectByType<MetaMenuController>().LeaderboardVisible,"Submit time opened Leaderboard");
            result = await OpenWin();
            await TapControl(result.replay);
            await Arrive("GameScene");
            result = await OpenWin();
            await TapControl(result.choose);
            await Arrive("TitleScene");
            Check(UnityEngine.Object.FindFirstObjectByType<MetaMenuController>().ChooseNightVisible,"Nights opened chapter selection");
            result = await OpenWin();
            await TapControl(result.view.primary);
            await Arrive("Night2Scene");
        }
        finally
        {
            input.editorInputBehaviorInPlayMode = previous;
            InputSystem.RemoveDevice(touch);
        }
    }

    private static async Awaitable HudEdgeTouches()
    {
        touch = InputSystem.AddDevice<Touchscreen>();
        var settings = InputSystem.settings;
        var routing = settings.editorInputBehaviorInPlayMode;
        settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        try
        {
            foreach (bool startDense in new[]{true, false})
            {
                SetHudViewport(startDense);
                await Settle();
                SceneManager.LoadScene("Night3Scene");
                await Settle();
                var guide = UnityEngine.Object.FindFirstObjectByType<NightBriefingPresenter>();
                await TapControl(guide.briefing.primary);
                for (int step = 0; step < 2; step++)
                {
                    bool dense = step == 0 ? startDense : !startDense;
                    configuration = (step == 0 ? "fresh-" : "resized-") + (dense ? "576-full320" : "720-full160");
                    SetHudViewport(dense);
                    await Elapse(3.3f);
                    Check(Screen.height == (dense ? 576 : 720) && Screen.width == 1280, "Actual Game View size");
                    var binder = UnityEngine.Object.FindFirstObjectByType<GameUiBinder>();
                    var light = UnityEngine.Object.FindFirstObjectByType<FlashlightButton>();
                    await PressHudEdge(light, true);
                    await PressHudEdge(binder.pauseAction, false);
                    Check(binder.IsPauseVisible && NightController.Instance.IsPaused, "Pause edge opened Pause");
                    await TapControl(binder.pause.primary);
                    Check(!binder.IsPauseVisible && NightController.Instance.IsResumingRun &&
                        NightController.Instance.Phase == WayOverBedtime.Core.NightPhase.Preparation, "Resume entered its countdown");
                }
            }
        }
        finally
        {
            settings.editorInputBehaviorInPlayMode = routing;
            InputSystem.RemoveDevice(touch);
        }
    }

    private static void SetHudViewport(bool dense)
    {
        UiRoot.EditorDpiOverride = dense ? 320 : 160;
        UiRoot.EditorSafeAreaOverride = null;
        window.GetType().GetProperty("selectedSizeIndex").SetValue(window, dense ? index576 : index720);
    }

    private static async Awaitable PressHudEdge(Component target, bool hold)
    {
        var rect = (RectTransform)target.transform;
        var top = ScreenPoint(rect, .5f, 1);
        float height = top.y - ScreenPoint(rect, .5f, 0).y;
        float minimum = 48 * UiRoot.PixelsPerDp;
        Check(height + .01f >= minimum, target.name + " height " + height + " px, minimum " + minimum);
        var point = top + Vector2.down * (height - 2);
        var events = EventSystem.current;
        var hits = new List<RaycastResult>();
        events.RaycastAll(new PointerEventData(events) {position = point}, hits);
        Check(hits.Count > 0 && hits[0].gameObject.GetComponentInParent(target.GetType()) == target,
            target.name + " at " + point + " hit " + (hits.Count > 0 ? hits[0].gameObject.name : "nothing"));
        ++contact;
        QueueTouch(point, Phase.Began);
        await Awaitable.NextFrameAsync();
        await Awaitable.NextFrameAsync();
        if (hold) Check(PlayerScript.Instance.IsFlashlightHeld, "Flashlight acquired on down");
        QueueTouch(point, Phase.Ended);
        await Awaitable.NextFrameAsync();
        await Awaitable.NextFrameAsync();
        if (hold) Check(!PlayerScript.Instance.IsFlashlightHeld, "Flashlight released on up");
    }
    private static async Awaitable StartupTouches()
    {
        touch = InputSystem.AddDevice<Touchscreen>();
        var input = InputSystem.settings;
        var original = input.editorInputBehaviorInPlayMode;
        input.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        try
        {
            foreach (var config in new[]{(index480,160,0),(index720,160,0),(index576,240,65),(index576,320,0)})
            {
                window.GetType().GetProperty("selectedSizeIndex").SetValue(window,config.Item1);
                await Settle();
                UiRoot.EditorDpiOverride = config.Item2;
                UiRoot.EditorSafeAreaOverride = new Rect(config.Item3,0,Screen.width-config.Item3,Screen.height);
                foreach (bool help in new[]{false,true})
                {
                    configuration = Screen.width+"x"+Screen.height+"-"+config.Item2+"-"+(help ? "help" : "nights");
                    var loaded = new AwaitableCompletionSource<int>();
                    void OnLoad(Scene scene, LoadSceneMode mode)
                    {
                        SceneManager.sceneLoaded -= OnLoad;
                        var view = UnityEngine.Object.FindFirstObjectByType<MetaMenuController>().view;
                        var target = help ? view.helpAction : view.choose;
                        File.AppendAllText(Path.Combine(output,"startup.tsv"),configuration+"\tloaded\t"+Time.frameCount+"\tdepth "+target.targetGraphic.depth+"\n");
                        loaded.SetResult(Time.frameCount);
                    }
                    UiSessionContext.TitleDestination = null;
                    SceneManager.sceneLoaded += OnLoad;
                    SceneManager.LoadScene("TitleScene");
                    int first = await loaded.Awaitable;
                    await Awaitable.EndOfFrameAsync();
                    var menu = UnityEngine.Object.FindFirstObjectByType<MetaMenuController>();
                    var action = help ? menu.view.helpAction : menu.view.choose;
                    File.AppendAllText(Path.Combine(output,"startup.tsv"),configuration+"\trendered\t"+Time.frameCount+
                        "\tframes since load "+(Time.frameCount-first)+" depth "+action.targetGraphic.depth+"\n");
                    await TapControl(action);
                    if (help)
                    {
                        Check(menu.guidance.help.gameObject.activeInHierarchy,"First Home Help touch opened the lesson");
                        await TapControl(menu.guidance.help.primary);
                        Check(menu.guidance.help.title.text.Contains("asleep"),"First lesson advances to the parents");
                    }
                    else
                    {
                        Check(menu.ChooseNightVisible,"First Home Nights touch opened the chapters");
                        await TapControl(menu.view.chooseNight.back);
                        Check(menu.view.home.gameObject.activeInHierarchy,"The chapter return action restored Home");
                    }
                }
            }
        }
        finally
        {
            input.editorInputBehaviorInPlayMode = original;
            InputSystem.RemoveDevice(touch);
        }
    }

    private static async Awaitable TouchJourney(string prefix, MetaMenuController menu, int dpi)
    {
        configuration = prefix;
        touch = InputSystem.AddDevice<Touchscreen>();
        var settings = InputSystem.settings;
        var routing = settings.editorInputBehaviorInPlayMode;
        settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        try
        {
            var store = new LocalStore();
            store.SaveProgress(new ProgressData { unlockedNight = 3, completedNightIds = new[]{1,2},
                leaderboardCache = new LeaderboardCache { nightId=1, fetchedAtUtc="2026-11-19T11:00:00Z",
                    entries=new[] {
                        new LeaderboardEntry { rank=1, nickname="UnderTheCovers16", elapsedMs=125400 },
                        new LeaderboardEntry { rank=2, nickname="QuietRoom", elapsedMs=148000 },
                        new LeaderboardEntry { rank=3, nickname="MoonRake", elapsedMs=163800 }
                    } } });
            var v = menu.view;
            await Capture(prefix+"home");
            if (dpi == 320) await VerifyHeightChange(v.home);
            await TapControl(v.choose, .93f, .50f);
            Check(menu.ChooseNightVisible,"Opened chapter spread");
            await TapControl(v.chapterActions[2], .94f, .9f);
            await Arrive("Night3Scene");
            Check(SceneManager.GetActiveScene().name == "Night3Scene", "Entered Night 3");
            var guide = UnityEngine.Object.FindFirstObjectByType<NightBriefingPresenter>();
            var reader = guide.briefing.GetComponentInChildren<UiReadingPages>();
            if (reader != null && reader.next.gameObject.activeInHierarchy)
            {
                var before = reader.display.text;
                await TapControl(reader.next,.94f,.50f);
                Check(reader.display.text != before,"Reader advances");
                await TapControl(reader.previous,.06f,.5f);
                Check(reader.display.text == before,"Reader returns");
            }
            await TapControl(guide.briefing.secondary,.06f,.90f);
            Check(guide.help.gameObject.activeInHierarchy && !guide.briefing.gameObject.activeInHierarchy,"Help owns input");
            var forward = ScreenPoint((RectTransform)guide.help.primary.transform,.9f,.50f);
            var demo = guide.gestureDemo;
            var first = demo.firstContact.rectTransform.anchorMin;
            await Elapse(.35f);
            Check(first != demo.firstContact.rectTransform.anchorMin,"Swipe demonstration moves");
            await TapControl(guide.musicExamples[0]);
            Check(guide.playingMarks[0].isActiveAndEnabled && guide.GetComponent<AudioSource>().clip==guide.motifs[0],"Normal example matches its playing control");
            await TapControl(guide.musicExamples[0]);
            Check(!guide.playingMarks[0].isActiveAndEnabled,"Normal example stops");
            await Capture(prefix+"swipe");
            await TapControl(guide.help.primary,.90f,.50f);
            Check(guide.help.title.text.Contains("asleep"),"Parents page");
            Check(Vector2.Distance(forward,ScreenPoint((RectTransform)guide.help.primary.transform,.9f,.50f)) < 1,"Next position unchanged");
            await TapControl(guide.musicExamples[1],.05f,.5f);
            Check(guide.playingMarks[1].isActiveAndEnabled && guide.GetComponent<AudioSource>().clip==guide.motifs[1],"Mother playing stroke and clip");
            await Capture(prefix+"mother-playing");
            await TapControl(guide.musicExamples[2],.96f,.5f);
            Check(!guide.playingMarks[1].isActiveAndEnabled && guide.playingMarks[2].isActiveAndEnabled,"Switches to Father");
            await TapControl(guide.musicExamples[2],.96f,.5f);
            Check(!guide.playingMarks[2].isActiveAndEnabled,"Stops Father");
            await TapControl(guide.help.primary,.9f,.5f);
            Check(guide.help.primary.GetComponentInChildren<TMP_Text>().text=="Finish","Reached Shadow");
            float start = demo.firstContact.fillAmount;
            await Elapse(.65f);
            Check(demo.firstContact.fillAmount > start+.12f,"Flashlight hold accumulates");
            await TapControl(guide.musicExamples[3]);
            Check(guide.playingMarks[3].isActiveAndEnabled && guide.GetComponent<AudioSource>().clip==guide.motifs[3],"Shadow example matches its playing control");
            await TapControl(guide.musicExamples[3]);
            Check(!guide.playingMarks[3].isActiveAndEnabled,"Shadow example stops");
            await Capture(prefix+"flashlight-hold");
            UiRoot.Apply(new PreferencesData { tutorialSeen = true, reducedMotion = true, textScale = 2 });
            await Settle();
            Check(Mathf.Approximately(1,demo.firstContact.fillAmount),"Reduced motion holds final contact");
            var scroll = guide.help.description.GetComponentInParent<ScrollRect>();
            if (scroll != null && scroll.content.rect.height > scroll.viewport.rect.height+2)
            {
                Check(scroll.verticalScrollbar && scroll.verticalScrollbar.gameObject.activeInHierarchy,"Folded tab marks remaining lesson instructions");
                for (int swipe = 0; swipe < 8 && scroll.verticalNormalizedPosition > .015f; swipe++)
                    await Drag(scroll.viewport,.78f,.13f,.78f,.92f);
                Check(scroll.verticalNormalizedPosition <= .015f,"Finger scroll reaches the final Shadow instruction");
            }
            await Capture(prefix+"large-quiet");
            await TapControl(guide.help.primary,.91f,.5f);
            Check(guide.briefing.gameObject.activeInHierarchy,"Finish returns to briefing");
            if (dpi == 320)
            {
                reader = guide.briefing.GetComponentInChildren<UiReadingPages>();
                Check(reader && reader.display.text.Contains("50"),"Enlarged first page includes the lane objective");
                await TapUnavailablePage(reader.previous, reader);
                await Capture(prefix+"briefing-first-instruction");
                var copy = new List<string> {reader.display.text};
                while (reader.next.interactable)
                {
                    Check(copy.Count < 20,"Reader has a finite next page");
                    await TapControl(reader.next);
                    copy.Add(reader.display.text);
                }
                string Normalize(string value) => string.Join(" ",value.Split((char[])null,System.StringSplitOptions.RemoveEmptyEntries));
                Check(Normalize(string.Join(" ",copy)) == Normalize(string.Join(" ",reader.sources.Select(source => source.text))),
                    "Touch reached every briefing instruction in order, including Sound required");
                await TapUnavailablePage(reader.next, reader);
                await Capture(prefix+"briefing-final-instruction");
            }
            await TapControl(guide.briefing.secondary,.94f,.50f);
            Check(guide.help.title.text.Contains("forbidden"),"Reopening starts on phone lesson");
            await TapControl(guide.help.back,.06f,.5f);
            await TapControl(guide.briefing.back,.06f,.5f);
            await Arrive("TitleScene");
            menu=UnityEngine.Object.FindFirstObjectByType<MetaMenuController>();
            Check(menu && menu.ChooseNightVisible,"Back returns to chapter selection");
            if (dpi == 160) return;
            v=menu.view;
            await TapControl(v.chooseNight.back);
            await TapControl(v.settingsAction);
            await Settle();
            await SliderEnds(v.music);
            await SliderEnds(v.effects);
            await TapControl(v.settings.GetComponentInChildren<UiSectionTabs>().buttons[1]);
            await Drag((RectTransform)v.textScale.transform,.03f,.5f,.99f,.5f);
            await Settle();
            Check(v.textScale.value > .99f && v.textScaleValue.text=="200%","Live text size reaches 200%");
            await TapControl(v.reducedMotion);
            store.LoadPreferences(out var prefs);
            Check(prefs.reducedMotion && prefs.textScale > 1.99f,"Display preferences saved");
            await Capture(prefix+"settings-large");
            if (dpi == 320)
            {
                await VerifyHeightChange(v.settings);
                await DenseJournalJourney(v);
            }
            var rail = (RectTransform)v.textScale.handleRect.parent;
            await Drag(ScreenPoint(v.textScale.handleRect,.5f,.5f),ScreenPoint(rail,0,.5f));
            await Settle();
            Check(v.textScaleValue.text == "100%","Drag thumb to the start of the rail: "+v.textScaleValue.text);
            // A grip away from the center keeps its initial offset in uGUI. Carry the
            // contact to the outside of the paper thumb at each end of its travel.
            var halfThumb = Vector2.Distance(ScreenPoint(v.textScale.handleRect,0,.5f),ScreenPoint(v.textScale.handleRect,.5f,.5f));
            await Drag(ScreenPoint(v.textScale.handleRect,.17f,.5f),ScreenPoint(rail,1,.5f)+Vector2.right*halfThumb);
            await Settle();
            Check(v.textScaleValue.text == "200%","Off-center grip reaches the far endpoint");
            await Drag(ScreenPoint(v.textScale.handleRect,.83f,.5f),ScreenPoint(rail,0,.5f)-Vector2.right*halfThumb);
            await Settle();
            Check(v.textScaleValue.text == "100%","Off-center grip reaches the near endpoint");
            await TapControl(v.settings.back);
            Check(v.home.gameObject.activeInHierarchy && !v.settings.gameObject.activeInHierarchy,"Home restored");
            if (dpi == 320) await ReadEnlargedResult(store);
            // Each configuration starts with the same isolated normal-motion preference.
            store.SavePreferences(new PreferencesData { tutorialSeen=true });
        }
        finally
        {
            settings.editorInputBehaviorInPlayMode = routing;
            InputSystem.RemoveDevice(touch);
        }
    }

    private static async Awaitable ReadEnlargedResult(LocalStore store)
    {
        store.SavePreferences(new PreferencesData { textScale=2, tutorialSeen=true, reducedMotion=true });
        UiSessionContext.Result = new RunUiSummary { night=2, elapsedMs=91650, objectiveProgress=18,
            defeatCause=WayOverBedtime.Core.DefeatCause.Father, saveOutcome=SaveStatus.Saved };
        SceneManager.LoadScene("DeathScene");
        await Settle();
        var result = UnityEngine.Object.FindFirstObjectByType<RunResultPresenter>();
        var scroll = result.enlargedSummary.GetComponentInParent<ScrollRect>();
        bool overflows = scroll.content.rect.height > scroll.viewport.rect.height + 1;
        Check(scroll.verticalScrollbar.gameObject.activeInHierarchy == overflows,"Folded tab matches enlarged result overflow");
        if (overflows)
        {
            for (int i=0;i<5 && scroll.verticalNormalizedPosition>.01f;i++)
                await Drag(scroll.viewport,.75f,.12f,.75f,.92f);
            Check(scroll.verticalNormalizedPosition<.01f,"Finger scroll reaches the end of the result");
        }
        var last = result.enlargedSummary.textInfo.characterInfo[result.enlargedSummary.textInfo.characterCount-1];
        var end = scroll.viewport.InverseTransformPoint(result.enlargedSummary.transform.TransformPoint(last.bottomLeft));
        Check(result.enlargedSummary.text.EndsWith("recheck.") && scroll.viewport.rect.Contains(end),
            "Last Father hint is visible inside the reader");
        await Capture(configuration+"result-last-line");
        await TapControl(result.help);
        await TapControl(result.guidance.help.back);
        Check(result.view.gameObject.activeInHierarchy,"Help returned to the enlarged result");
        await TapControl(result.view.primary);
        await Arrive("Night2Scene");
    }

    // Exercise the actual Game View resize in both directions while the page stays open.
    private static async Awaitable VerifyHeightChange(UiPageView page)
    {
        var adaptive = page.GetComponent<UiAdaptivePage>();
        foreach (bool shortView in new[]{false,true})
        {
            int height = shortView ? 576 : 720;
            UiRoot.EditorSafeAreaOverride = new Rect(0,0,1280,height);
            window.GetType().GetProperty("selectedSizeIndex").SetValue(window,shortView ? index576 : index720);
            await Settle();
            Check(Screen.height == height,page.name+" rendered at "+height);
            foreach (var rule in adaptive.shortLandscape)
            {
                var active = shortView ? rule : adaptive.regions.Last(item => item.rect == rule.rect);
                var bounds = adaptive.Large ? active.large : active.normal;
                var minimum = new Vector2(bounds.x,bounds.y);
                var maximum = minimum + new Vector2(bounds.z,bounds.w);
                if (Vector2.Distance(rule.rect.anchorMin,minimum) > .001f ||
                    Vector2.Distance(rule.rect.anchorMax,maximum) > .001f)
                    Check(false,page.name+"/"+rule.rect.name+" did not restore at "+height);
            }
            Check(adaptive.shortLandscape.Length>0,page.name+" restored "+adaptive.shortLandscape.Length+" authored regions at "+height);
        }
    }

    private static async Awaitable DenseJournalJourney(MetaMenuView view)
    {
        await TapControl(view.settings.back,.12f,.5f);
        await Settle();
        await TapControl(view.recordsAction,.93f,.45f);
        var pager = view.records.GetComponentInChildren<UiEntryPager>();
        await TapControl(pager.next);
        Check(pager.position.text == "2 / 3","Reached the second campaign entry");
        await TapControl(pager.previous);
        await TapControl(view.records.GetComponentInChildren<UiSectionTabs>().buttons[2]);
        Check(view.achievements.isActiveAndEnabled,"Opened achievement stamps");
        await VerifyHeightChange(view.records);
        await TapControl(view.records.back);
        await TapControl(view.leaderboardAction,.07f,.5f);
        await Settle();
        var ledger = view.boardRows.GetComponentInParent<ScrollRect>();
        var rows = view.boardRows.GetComponentsInChildren<PaperLedgerRow>();
        var first = rows[1].GetComponentsInChildren<TMP_Text>();
        Check(first.Any(label => label.text == "UnderTheCovers16") &&
            first.Any(label => label.text == "2:05") && first.All(label => InsideReader(label,ledger.viewport)),
            "First ranked player, rank and time fit the opening viewport");
        await Capture(configuration+"ranking-first-row");
        for (int i=0;i<6 && ledger.verticalNormalizedPosition>.01f;i++)
            await Drag(ledger.viewport,.67f,.12f,.67f,.93f);
        var updated = view.boardRows.Find("Timestamp").GetComponent<TMP_Text>();
        Check(updated.text.StartsWith("Updated ") && InsideReader(updated,ledger.viewport),
            "Finger scroll reaches the complete cache timestamp after the ranked times");
        await Capture(configuration+"ranking-updated");
        await TapControl(view.nightTabs[2],.5f,.16f);
        Check(!view.nightTabs[2].interactable,"Selected Night 3 rankings");
        await TapControl(view.boardTabs.buttons[1]);
        await TapControl(view.register);
        Check(view.guest.text.Contains("3") && view.guest.text.Contains("16"),"Guest form returns its length guidance");
        await VerifyHeightChange(view.leaderboard);
        await TapControl(view.boardTabs.buttons[2]);
        Check(view.boardTabs.sections[2].activeInHierarchy,"Reached submissions");
        await TapControl(view.leaderboard.back);
        await TapControl(view.helpAction,.88f,.5f);
        var guide = UnityEngine.Object.FindFirstObjectByType<NightBriefingPresenter>();
        await TapControl(guide.help.primary);
        await TapControl(guide.musicExamples[1],.96f,.5f);
        Check(guide.playingMarks[1].isActiveAndEnabled,"Enlarged Mother cue responds at its inner edge");
        await TapControl(guide.help.back);
        await TapControl(guide.help.back);
        await TapControl(view.settingsAction);
        await Settle();
        var tabs = view.settings.GetComponentInChildren<UiSectionTabs>();
        if (!tabs.sections[1].activeSelf) await TapControl(tabs.buttons[1]);
    }

    private static bool InsideReader(TMP_Text label, RectTransform viewport)
    {
        label.ForceMeshUpdate();
        var text = label.textInfo;
        if (text.characterCount == 0) return false;
        var bounds = viewport.rect;
        for (int i=0;i<text.characterCount;i++)
        {
            var glyph = text.characterInfo[i];
            if (!glyph.isVisible) continue;
            var lower = viewport.InverseTransformPoint(label.transform.TransformPoint(glyph.bottomLeft));
            var upper = viewport.InverseTransformPoint(label.transform.TransformPoint(glyph.topRight));
            if (lower.x < bounds.xMin-1 || lower.y < bounds.yMin-1 ||
                upper.x > bounds.xMax+1 || upper.y > bounds.yMax+1) return false;
        }
        return true;
    }

    private static async Awaitable SliderEnds(Slider slider)
    {
        var bounds = (RectTransform)slider.transform;
        await Drag(bounds,.51f,.5f,.002f,.5f);
        Check(slider.normalizedValue<.005f,slider.name+" minimum");
        // The minimum thumb extends past the rail endpoint. Preserve the grip
        // offset on drag, as uGUI does for physical contacts.
        var rail = (RectTransform)slider.handleRect.parent;
        var grip = ScreenPoint(bounds,.05f,.5f);
        var center = ScreenPoint(slider.handleRect,.5f,.5f);
        var end = ScreenPoint(rail,1,.5f);
        File.AppendAllText(Path.Combine(output,"touch.tsv"),configuration+"\tgrip\t"+slider.name+
            " offset "+(grip-center)+" rail end "+end+" former release "+ScreenPoint(bounds,.998f,.5f)+"\n");
        await Drag(center,end);
        Check(slider.normalizedValue>.995f,slider.name+" centered grip maximum "+slider.normalizedValue);
    }

    private static Vector2 ScreenPoint(RectTransform rect,float x,float y) =>
        RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(Rect.NormalizedToPoint(rect.rect,new Vector2(x,y))));

    private static async Awaitable TapUnavailablePage(Button button, UiReadingPages reader)
    {
        var before = reader.position.text;
        var point = ScreenPoint((RectTransform)button.transform, .5f, .5f);
        var hits = new List<RaycastResult>();
        var events = EventSystem.current;
        events.RaycastAll(new PointerEventData(events) {position = point}, hits);
        Check(hits.Count > 0 && hits[0].gameObject.GetComponentInParent<Button>() == button && !button.IsInteractable(),
            button.name + " receives the boundary hit");
        ++contact;
        QueueTouch(point, Phase.Began);
        await Awaitable.NextFrameAsync();
        await Awaitable.NextFrameAsync();
        QueueTouch(point, Phase.Ended);
        await Awaitable.NextFrameAsync();
        await Awaitable.NextFrameAsync();
        Check(reader.position.text == before, button.name + " boundary touch kept page " + before);
    }

    private static async Awaitable TapControl(Selectable control,float x=.5f,float y=.5f)
    {
        var point=ScreenPoint((RectTransform)control.transform,x,y);
        var events=EventSystem.current;
        var hits=new List<RaycastResult>();
        events.RaycastAll(new PointerEventData(events){position=point},hits);
        var hit=hits.FirstOrDefault().gameObject;
        Check(control.IsInteractable() && hit && hit.GetComponentInParent<Selectable>()==control,
            control.name+" "+point+" first hit "+(hit ? hit.name : "none"));
        ++contact;
        QueueTouch(point,Phase.Began);
        await Awaitable.NextFrameAsync();
        await Awaitable.NextFrameAsync();
        QueueTouch(point,Phase.Ended);
        await Awaitable.NextFrameAsync();
        await Awaitable.NextFrameAsync();
    }

    private static async Awaitable Drag(RectTransform rect,float x1,float y1,float x2,float y2)
    {
        await Drag(ScreenPoint(rect,x1,y1),ScreenPoint(rect,x2,y2));
    }

    private static async Awaitable Drag(Vector2 from, Vector2 to)
    {
        ++contact;
        QueueTouch(from,Phase.Began);
        await Awaitable.NextFrameAsync();
        for(int i=1;i<=8;i++)
        {
            QueueTouch(Vector2.Lerp(from,to,i/8f),Phase.Moved);
            await Awaitable.NextFrameAsync();
        }
        QueueTouch(to,Phase.Ended);
        await Awaitable.NextFrameAsync();
        await Awaitable.NextFrameAsync();
    }

    private static void QueueTouch(Vector2 point,Phase phase) => InputSystem.QueueStateEvent(touch,
        new TouchState { touchId=contact, position=point, phase=phase });

    private static async Awaitable Elapse(float seconds)
    {
        float until=Time.realtimeSinceStartup+seconds;
        do { await Awaitable.NextFrameAsync(); } while(Time.realtimeSinceStartup<until);
    }

    private static async Awaitable Arrive(string destination)
    {
        float until=Time.realtimeSinceStartup+12;
        while(Time.realtimeSinceStartup<until && (SceneManager.GetActiveScene().name!=destination || UiSceneTransition.IsLoading))
            await Awaitable.NextFrameAsync();
        Check(SceneManager.GetActiveScene().name==destination && !UiSceneTransition.IsLoading,"Curtain released at "+destination);
        await Awaitable.NextFrameAsync();
    }

    private static void Check(bool condition,string observation)
    {
        File.AppendAllText(Path.Combine(output,"touch.tsv"),configuration+"\t"+(condition ? "pass" : "FAIL")+"\t"+observation+"\n");
        if(!condition) throw new InvalidOperationException(observation);
    }
}
