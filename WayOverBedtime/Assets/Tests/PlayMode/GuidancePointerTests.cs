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
            yield return new WaitForSecondsRealtime(.5f);
            yield return Tap(Object.FindFirstObjectByType<MetaMenuController>().view.play, true);
            yield return Tap(Object.FindFirstObjectByType<MetaMenuController>().view.chapterActions[0], true);
            yield return new WaitForSecondsRealtime(.8f);
            var guide = Object.FindFirstObjectByType<NightBriefingPresenter>();
            Assert.IsFalse(guide.help.gameObject.activeInHierarchy);
            Assert.IsTrue(guide.briefing.gameObject.activeInHierarchy);
            Assert.IsTrue(guide.briefing.GetComponent<NightBriefingView>().practice.gameObject.activeInHierarchy);
            store.LoadPreferences(out var prefs);
            Assert.IsFalse(prefs.tutorialSeen);
            yield return Tap(guide.briefing.secondary, true);
            yield return Tap(guide.help.primary, true);
            Assert.AreEqual("Pretend to be asleep", guide.help.title.text);
            yield return Tap(guide.musicExamples[1], true);
            var audio = guide.GetComponent<AudioSource>();
            Assert.AreSame(guide.motifs[1], audio.clip);
            yield return Tap(guide.musicExamples[1], true);
            Assert.IsFalse(audio.isPlaying);
            yield return Tap(guide.musicExamples[2], true);
            Assert.AreSame(guide.motifs[2], audio.clip);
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
            yield return new WaitForSecondsRealtime(.5f);
            var menu = Object.FindFirstObjectByType<MetaMenuController>();
            yield return Tap(menu.view.play, true);
            for (int night = 1; night <= 3; night++)
            {
                menu = Object.FindFirstObjectByType<MetaMenuController>();
                Assert.IsTrue(menu.ChooseNightVisible);
                yield return Tap(menu.view.chapterActions[night - 1], true);
                yield return new WaitForSecondsRealtime(.7f);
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
                yield return new WaitForSecondsRealtime(.7f);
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
            yield return new WaitForSecondsRealtime(.4f);
            var result = Object.FindFirstObjectByType<RunResultPresenter>();
            yield return Tap(result.help);
            while (UiSceneTransition.IsLoading) yield return null;
            Assert.AreEqual("GameScene", SceneManager.GetActiveScene().name);
            Assert.AreEqual(RunMode.Practice, NightController.Instance.Mode);
            Assert.IsNull(UiSessionContext.PracticeFocus, "Practice consumes its launch context when the scene loads.");
        }
        finally { UiSessionContext.Result = prior; }
    }
}
