using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WayOverBedtime.Data;

public class SoundMixTests : UiPointerFixture
{
    [UnityTest]
    public IEnumerator SettingsMixFollowsThePlayerFromHomeThroughPause()
    {
        var store = new LocalStore();
        store.LoadPreferences(out var original);
        try
        {
            store.SavePreferences(new PreferencesData { musicVolume = .7f, effectsVolume = .6f });
            SceneManager.LoadScene("TitleScene");
            yield return new WaitForSecondsRealtime(.5f);
            var view = Object.FindFirstObjectByType<MetaMenuController>().view;
            yield return Tap(view.helpAction, true);
            var lesson = Object.FindFirstObjectByType<NightBriefingPresenter>().help;
            for (int page = 0; page < 3; page++) yield return Tap(lesson.primary, true);
            yield return Tap(view.settingsAction, true);
            var tabs = view.settings.GetComponentInChildren<UiSectionTabs>();
            yield return Tap(tabs.buttons[2], true);
            float[] levels = { .78f, .26f, .52f, .05f };
            for (int i = 0; i < levels.Length; i++)
            {
                yield return Tap(view.mixSliders[i], true, new Vector2(levels[i], .5f));
                Assert.AreEqual(levels[i], view.mixSliders[i].value, .08f);
                levels[i] = view.mixSliders[i].value;
                Assert.AreEqual(Mathf.RoundToInt(levels[i] * 100) + "%", view.mixValues[i].text);
                Assert.AreSame(view.mixClips[i], view.mixPreview.clip);
                Assert.AreEqual(levels[i] * (i == 0 ? .6f : .7f), view.mixPreview.volume, .001f);
            }
            yield return Tap(view.settings.back, true);
            Assert.IsFalse(view.mixPreview.isPlaying);
            store.LoadPreferences(out var saved);
            CollectionAssert.AreEqual(levels, saved.soundMix);
            Assert.IsTrue(saved.tutorialSeen);

            yield return Tap(view.play, true);
            yield return Tap(Object.FindFirstObjectByType<MetaMenuController>().view.chapterActions[0], true);
            yield return new WaitForSecondsRealtime(.7f);
            var guide = Object.FindFirstObjectByType<NightBriefingPresenter>();
            yield return Tap(guide.briefing.secondary, true);
            yield return Tap(guide.help.primary, true);
            yield return Tap(guide.musicExamples[1], true);
            Assert.AreEqual(levels[1] * .7f, guide.GetComponent<AudioSource>().volume, .001f);
            yield return Tap(guide.help.back, true);
            yield return Tap(guide.help.back, true);
            yield return Tap(guide.briefing.primary, true);
            yield return new WaitForSecondsRealtime(3.2f);
            var audio = AudioManagerScript.Instance;
            PlayerScript.Instance.PullPhoneOut();
            float phoneDeadline = Time.realtimeSinceStartup + 3f;
            while (!PlayerScript.Instance.IsPhoneOn() && Time.realtimeSinceStartup < phoneDeadline) yield return null;
            Assert.AreEqual(levels[0] * .6f, audio.PhoneSource.volume, .001f);
            for (int i = 1; i < levels.Length; i++)
            {
                audio.PlayEnemyMusic(guide.motifs[i]);
                Assert.AreEqual(levels[i] * .7f, audio.EnemySource.volume, .001f);
            }
            var binder = Object.FindFirstObjectByType<GameUiBinder>();
            yield return Tap(binder.pauseAction, true);
            yield return Tap(binder.settingsAction, true);
            view = Object.FindFirstObjectByType<MetaMenuController>().view;
            tabs = view.settings.GetComponentInChildren<UiSectionTabs>();
            yield return Tap(tabs.buttons[2], true);
            for (int i = 0; i < levels.Length; i++) Assert.AreEqual(levels[i], view.mixSliders[i].value, .001f);
            yield return Tap(view.mixSliders[3], true, new Vector2(.98f,.5f));
            Assert.AreEqual(view.mixSliders[3].value * .7f, audio.EnemySource.volume, .001f);
            Assert.IsFalse(audio.EnemySource.isPlaying);
            yield return Tap(view.settings.back, true);
            Assert.IsTrue(binder.IsPauseVisible);
        }
        finally { store.SavePreferences(original); }
    }
}
