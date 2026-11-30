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
        Assert.IsTrue(nightTwo.interactable);
        Assert.IsTrue(menu.view.chapterActions[2].interactable);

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
