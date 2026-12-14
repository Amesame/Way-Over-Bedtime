using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WayOverBedtime.Core;
using WayOverBedtime.Data;

public class GuidancePointerTests : UiPointerFixture
{
    [UnityTest] public IEnumerator FirstRunBriefingPauseAndManualHelp()
    {
        var store = new LocalStore();
        store.LoadPreferences(out var original);
        try
        {
            store.SavePreferences(new PreferencesData());
            SceneManager.LoadScene("TitleScene");
            yield return null;
            yield return new WaitForSecondsRealtime(.5f);
            var menu = Object.FindFirstObjectByType<MetaMenuController>();
            yield return Tap(menu.view.choose, true);
            yield return Tap(menu.view.chapterActions[0], true);
            yield return WaitForSceneTransition();
            var guide = Object.FindFirstObjectByType<NightBriefingPresenter>();
            Assert.IsTrue(guide.help.gameObject.activeInHierarchy);
            Assert.IsFalse(guide.briefing.gameObject.activeInHierarchy);
            yield return Tap(guide.help.back, true);
            Assert.IsTrue(guide.briefing.gameObject.activeInHierarchy);
            store.LoadPreferences(out var prefs);
            Assert.IsFalse(prefs.tutorialSeen);
            yield return Tap(guide.briefing.secondary, true);
            yield return Tap(guide.help.primary, true);
            Assert.AreEqual("Pretend to be asleep", guide.help.title.text);
            foreach (var example in guide.musicExamples)
                if (example != null) Assert.IsFalse(example.gameObject.activeInHierarchy);
            yield return Tap(guide.help.back, true);
            Assert.AreEqual("The forbidden phone", guide.help.title.text);
            yield return Tap(guide.help.primary, true);
            yield return Tap(guide.help.primary, true);
            Assert.AreEqual("Keep your eyes open", guide.help.title.text);
            yield return Tap(guide.help.primary, true);
            store.LoadPreferences(out prefs);
            Assert.IsTrue(prefs.tutorialSeen);
            Assert.AreEqual(NightPhase.Menu, NightController.Instance.Phase);
            yield return Tap(guide.briefing.primary, true);
            yield return new WaitForSecondsRealtime(3.2f);
            var binder = Object.FindFirstObjectByType<GameUiBinder>();
            yield return Tap(binder.pauseAction, true);
            yield return Tap(binder.helpAction, true);
            yield return Tap(guide.help.back, true);
            Assert.IsTrue(binder.IsPauseVisible);
            Assert.AreEqual(NightPhase.Paused, NightController.Instance.Phase);
            yield return Tap(binder.pause.primary, true);
            Assert.AreEqual(NightPhase.Preparation, NightController.Instance.Phase);
        }
        finally { store.SavePreferences(original); }
    }

    [UnityTest] public IEnumerator EveryChapterRestoresItsBriefingAndChapterSelection()
    {
        var store = new LocalStore();
        store.LoadProgress(out var priorProgress);
        store.LoadPreferences(out var priorPreferences);
        try
        {
            store.SaveProgress(new ProgressData { unlockedNight = 3, completedNightIds = new[] { 1, 2 } });
            store.SavePreferences(new PreferencesData { tutorialSeen = true });
            SceneManager.LoadScene("TitleScene");
            yield return null;
            yield return new WaitForSecondsRealtime(.5f);
            var menu = Object.FindFirstObjectByType<MetaMenuController>();
            yield return Tap(menu.view.choose, true);
            for (int night = 1; night <= 3; night++)
            {
                menu = Object.FindFirstObjectByType<MetaMenuController>();
                Assert.IsTrue(menu.ChooseNightVisible);
                yield return Tap(menu.view.chapterActions[night - 1], true);
                yield return WaitForSceneTransition();
                Assert.AreEqual(UiSessionContext.SceneForNight(night), SceneManager.GetActiveScene().name);
                var guide = Object.FindFirstObjectByType<NightBriefingPresenter>();
                yield return Tap(guide.briefing.secondary, true);
                yield return Tap(guide.help.primary, true);
                Assert.AreEqual("Pretend to be asleep", guide.help.title.text);
                yield return Tap(guide.help.back, true);
                yield return Tap(guide.help.back, true);
                Assert.IsTrue(guide.briefing.gameObject.activeInHierarchy);
                Assert.AreEqual(NightPhase.Menu, NightController.Instance.Phase);
                yield return Tap(guide.briefing.back, true);
                yield return WaitForSceneTransition();
            }
            Assert.IsTrue(Object.FindFirstObjectByType<MetaMenuController>().ChooseNightVisible);
        }
        finally
        {
            store.SaveProgress(priorProgress);
            store.SavePreferences(priorPreferences);
        }
    }

    [UnityTest] public IEnumerator HomeAndDefeatRestoreTheirOwningPage()
    {
        SceneManager.LoadScene("TitleScene");
        yield return null;
        yield return new WaitForSecondsRealtime(.4f);
        var menu = Object.FindFirstObjectByType<MetaMenuController>();
        yield return Tap(menu.view.helpAction);
        yield return Tap(menu.guidance.help.back);
        Assert.IsTrue(menu.view.home.gameObject.activeInHierarchy);
        var prior = UiSessionContext.Result;
        try
        {
            UiSessionContext.Result = new RunUiSummary { night = 1, defeatCause = DefeatCause.Mother, saveOutcome = SaveStatus.Saved };
            SceneManager.LoadScene("DeathScene");
            yield return null;
            yield return new WaitForSecondsRealtime(.4f);
            var result = Object.FindFirstObjectByType<RunResultPresenter>();
            yield return Tap(result.help);
            yield return Tap(result.guidance.help.back);
            Assert.IsTrue(result.view.gameObject.activeInHierarchy);
            yield return Tap(result.view.primary);
            yield return WaitForSceneTransition();
            Assert.AreEqual("GameScene", SceneManager.GetActiveScene().name);
        }
        finally { UiSessionContext.Result = prior; }
    }
}
