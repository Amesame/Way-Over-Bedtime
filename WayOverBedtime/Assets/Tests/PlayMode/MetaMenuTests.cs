using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using TMPro;

public class MetaMenuTests
{
    [UnityTest]
    public IEnumerator FreshProgressCanPlayEveryNightWithoutCompletingAnother()
    {
        string previousRoot = WayOverBedtime.Data.LocalStore.EditorRootOverride;
        string root = System.IO.Path.Combine(Application.temporaryCachePath, "free-nights-" + System.Guid.NewGuid());
        WayOverBedtime.Data.LocalStore.EditorRootOverride = root;
        try
        {
            var store = new WayOverBedtime.Data.LocalStore();
            store.SavePreferences(new WayOverBedtime.Data.PreferencesData { tutorialSeen = true, reducedMotion = true });
            for (int night = 1; night <= 3; night++)
            {
                UiSessionContext.TitleDestination = null;
                SceneManager.LoadScene("TitleScene");
                yield return new WaitForSecondsRealtime(.4f);
                var menu = Object.FindFirstObjectByType<MetaMenuController>();
                Assert.IsNull(Find(menu.view.home.transform, "PlayNightButton"));
                menu.view.choose.onClick.Invoke();
                yield return new WaitForSecondsRealtime(.2f);
                for (int i = 0; i < 3; i++)
                {
                    Assert.IsTrue(menu.view.chapterActions[i].interactable);
                    Assert.AreEqual("Play night", menu.view.chapterStatus[i].text);
                    Assert.AreEqual("No best yet", menu.view.chapterBests[i].text);
                }
                menu.ShowRecords();
                foreach (var entry in menu.view.campaignViews) Assert.AreEqual("Available", entry.state.text);
                menu.ShowChooseNight();
                menu.view.chapterActions[night - 1].onClick.Invoke();
                float deadline = Time.realtimeSinceStartup + 15f;
                while (UiSceneTransition.IsLoading && Time.realtimeSinceStartup < deadline) yield return null;
                Assert.IsFalse(UiSceneTransition.IsLoading, "Timed out loading night " + night);
                yield return null;
                Assert.AreEqual(UiSessionContext.SceneForNight(night), SceneManager.GetActiveScene().name);
                Assert.IsTrue(Object.FindFirstObjectByType<NightBriefingPresenter>().briefing.gameObject.activeInHierarchy);
                store.LoadProgress(out var progress);
                Assert.IsEmpty(progress.completedNightIds);
                Assert.IsEmpty(progress.bestTimes);
                Assert.AreEqual(1, progress.unlockedNight);
            }
        }
        finally
        {
            WayOverBedtime.Data.LocalStore.EditorRootOverride = previousRoot;
            UiSessionContext.TitleDestination = null;
            if (System.IO.Directory.Exists(root)) System.IO.Directory.Delete(root, true);
        }
    }

    [UnityTest]
    public IEnumerator TitleSceneBuildsSettingsAndRecordsPanels()
    {
        SceneManager.LoadScene("TitleScene");
        yield return null;
        yield return null;

        MetaMenuController menu = Object.FindFirstObjectByType<MetaMenuController>();
        Assert.IsNotNull(menu);
        Assert.IsNotNull(Find(menu.transform, "SettingsButton"));
        Assert.IsNotNull(Find(menu.transform, "RecordsButton"));
        Assert.IsNotNull(Find(menu.transform, "ChooseNightButton"));

        menu.ShowChooseNight();
        Assert.IsTrue(menu.ChooseNightVisible);
        Button nightOne = Find(menu.transform, "Night1Button")?.GetComponent<Button>();
        Button nightTwo = Find(menu.transform, "Night2Button")?.GetComponent<Button>();
        Assert.IsNotNull(nightOne);
        Assert.IsNotNull(nightTwo);
        Assert.IsTrue(nightOne.interactable);

        menu.ShowSettings();
        Assert.IsTrue(menu.SettingsVisible);
        Assert.IsTrue(menu.EffectsVolume >= 0f && menu.EffectsVolume <= 1f);
        TMP_Text settingsNote = Find(menu.transform, "SettingsNote")?.GetComponent<TMP_Text>();
        Assert.IsNotNull(settingsNote);
        StringAssert.Contains("Sound is required", settingsNote.text);

        menu.ShowRecords();
        Assert.IsTrue(menu.RecordsVisible);
        Assert.IsFalse(menu.SettingsVisible);
        Assert.AreEqual(3,menu.view.campaignEntries.Length);
        StringAssert.Contains("NIGHT 01",menu.view.campaignEntries[0].text);
        menu.view.records.GetComponentInChildren<UiSectionTabs>(true).Select(2);
        Assert.IsTrue(menu.view.achievements.gameObject.activeInHierarchy);

        menu.HidePanels();
        Assert.IsFalse(menu.SettingsVisible);
        Assert.IsFalse(menu.RecordsVisible);

        menu.ShowLeaderboard();
        Assert.IsTrue(menu.LeaderboardVisible);
        Assert.IsNotNull(Find(menu.transform, "NicknameInput"));
        Assert.IsNotNull(Find(menu.transform, "RegisterButton"));
        Assert.IsNotNull(Find(menu.transform, "RefreshButton"));
        Assert.IsNotNull(Find(menu.transform, "SubmitButton"));
        Assert.IsNotNull(Find(menu.transform, "DeleteButton"));
        menu.HidePanels();
    }

    [UnityTest]
    public IEnumerator GameplaySettingsPausesAndResumesRun()
    {
        SceneManager.LoadScene("GameScene");
        yield return null;
        yield return null;

        NightController night = NightController.Instance;
        MetaMenuController menu = Object.FindFirstObjectByType<MetaMenuController>();
        Assert.IsNotNull(night);
        Assert.IsNotNull(menu);
        Assert.IsNull(Find(menu.transform, "GameplaySettingsButton"));
        var guidance = Object.FindFirstObjectByType<NightBriefingPresenter>();
        guidance.CloseHelp(); guidance.briefing.primary.onClick.Invoke();
        while (NightController.Instance.Phase == WayOverBedtime.Core.NightPhase.Preparation) yield return null;

        menu.ShowSettings();
        Assert.IsTrue(menu.SettingsVisible);
        Assert.IsTrue(night.IsPaused);
        Assert.AreEqual(0f, Time.timeScale);

        menu.HidePanels();
        Assert.IsFalse(menu.SettingsVisible);
        Assert.IsTrue(night.IsPaused);
        Assert.IsTrue(Object.FindFirstObjectByType<GameUiBinder>().IsPauseVisible);
        Assert.AreEqual(0f, Time.timeScale);
    }

    private static Transform Find(Transform root, string name)
    {
        if (root.name == name)
        {
            return root;
        }

        for (int i = 0; i < root.childCount; i++)
        {
            Transform found = Find(root.GetChild(i), name);
            if (found != null)
            {
                return found;
            }
        }

        return null;
    }
}
