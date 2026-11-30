using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WayOverBedtime.Core;
using WayOverBedtime.Data;

public sealed class PracticeJourneyTests : UiPointerFixture
{
    [UnityTest] public IEnumerator GuidedThreatsCompleteWithoutCampaignWritesAndKeepFatherRecheck()
    {
        var store = new LocalStore(); store.LoadProgress(out var progress); store.SaveProgress(progress);
        string before = File.ReadAllText(store.ProgressPath);
        UiSessionContext.NextMode = RunMode.Practice;
        UiSessionContext.PracticeFocus = null;
        SceneManager.LoadScene("Night3Scene"); yield return null; yield return null;
        float deadline = Time.realtimeSinceStartup + 8;
        while (NightController.Instance.IsPaused && Time.realtimeSinceStartup < deadline) yield return null;
        Object.FindFirstObjectByType<MobileGestureManager>().enabled = false;
        var practice = PracticeController.Instance; var lesson = practice.Lesson;
        lesson.Observe(true, false, 0); lesson.Observe(false, false, 0);
        lesson.Observe(false, true, 0); lesson.Observe(true, false, lesson.Goal);
        var threat = ThreatDirector.Instance;
        var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        foreach (string field in new[] { "leadInSeconds", "inspectionSeconds", "fakeDepartureSeconds", "recheckSeconds" })
            typeof(ThreatDirector).GetField(field, flags).SetValue(threat, .1f);
        typeof(ThreatDirector).GetField("shadowDefenceSeconds", flags).SetValue(threat, .5f);
        typeof(ThreatDirector).GetField("shadowHoldSeconds", flags).SetValue(threat, .1f);
        var player = PlayerScript.Instance; player.PutPhoneAway(); player.SetEyesOpenValue(0);
        Assert.IsTrue(threat.BeginPracticeEncounter(ThreatKind.Mother));
        deadline = Time.realtimeSinceStartup + 4;
        while (!practice.sheet.gameObject.activeSelf && Time.realtimeSinceStartup < deadline) yield return null;
        Assert.AreEqual(PracticeStep.Father, lesson.Step);
        yield return Tap(practice.sheet.primary, true);
        bool sawRecheck = false; deadline = Time.realtimeSinceStartup + 8;
        while (!practice.sheet.gameObject.activeSelf && Time.realtimeSinceStartup < deadline)
        { sawRecheck |= NightController.Instance.Phase == NightPhase.Recheck; yield return null; }
        Assert.IsTrue(sawRecheck);
        Assert.AreEqual(PracticeStep.Shadow, lesson.Step);
        player.SetEyesOpenValue(1);
        yield return Tap(practice.sheet.primary, true);
        player.SetFlashlightHeld(true);
        deadline = Time.realtimeSinceStartup + 8;
        while (!practice.sheet.gameObject.activeSelf && Time.realtimeSinceStartup < deadline) yield return null;
        Assert.IsTrue(lesson.Complete);
        Assert.AreEqual(0, lesson.Attempts);
        store.LoadPreferences(out var preferences);
        CollectionAssert.Contains(preferences.practiceCompletedNightIds, 3);
        Assert.AreEqual(before, File.ReadAllText(store.ProgressPath));
        yield return Tap(practice.sheet.back, true);
        while (UiSceneTransition.IsLoading) yield return null;
    }
    [UnityTest] public IEnumerator PracticeButtonOpensAnUnrankedLessonAndRetryNeverWritesCampaignResults()
    {
        UiSessionContext.NextMode = RunMode.Standard;
        var store = new LocalStore();
        store.LoadProgress(out var progress); store.SaveProgress(progress);
        string original = File.ReadAllText(store.ProgressPath);
        SceneManager.LoadScene("Night2Scene"); yield return null; yield return null;
        var guidance = Object.FindFirstObjectByType<NightBriefingPresenter>();
        guidance.CloseHelp();
        var practiceButton = guidance.briefing.GetComponent<NightBriefingView>().practice;
        yield return Tap(practiceButton, true);
        while (UiSceneTransition.IsLoading) yield return null;
        yield return null;
        Assert.AreEqual(RunMode.Practice, NightController.Instance.Mode);
        float deadline = Time.realtimeSinceStartup + 8;
        while (NightController.Instance.IsPaused && Time.realtimeSinceStartup < deadline) yield return null;
        Assert.AreEqual(NightPhase.Playing, NightController.Instance.Phase);
        var practice = PracticeController.Instance;
        Assert.IsNotNull(practice.Lesson);
        Assert.IsFalse(ThreatDirector.Instance.IsEncounterActive);
        practice.Mistake(DefeatCause.Obstacle);
        Assert.IsTrue(practice.sheet.gameObject.activeInHierarchy);
        Assert.AreEqual(NightPhase.Paused, NightController.Instance.Phase);
        Assert.AreEqual(original, File.ReadAllText(store.ProgressPath));
        yield return Tap(practice.sheet.back, true);
        while (UiSceneTransition.IsLoading) yield return null;
        Assert.AreEqual("TitleScene", SceneManager.GetActiveScene().name);
        Assert.AreEqual(original, File.ReadAllText(store.ProgressPath));
    }
    [UnityTest] public IEnumerator StandardStartsWithoutPracticeCoachingOrAnAutomaticHelpModal()
    {
        UiSessionContext.NextMode = RunMode.Standard;
        SceneManager.LoadScene("GameScene"); yield return null; yield return null;
        Assert.AreEqual(RunMode.Standard, NightController.Instance.Mode);
        var practice = Object.FindFirstObjectByType<PracticeController>();
        Assert.IsFalse(practice.hint.transform.parent.gameObject.activeSelf);
        Assert.IsFalse(practice.coaching.gameObject.activeSelf);
        Assert.IsFalse(Object.FindFirstObjectByType<NightBriefingPresenter>().help.gameObject.activeInHierarchy);
    }
}
