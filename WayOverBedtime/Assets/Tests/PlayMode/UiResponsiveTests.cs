using System.Collections;
using System.Linq;
using System.IO;
using WayOverBedtime.Data;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class UiResponsiveTests : UiPointerFixture
{
    [UnityTest] public IEnumerator ChaptersKeepEveryNightPlayable()
    {
        SceneManager.LoadScene("TitleScene"); yield return null; yield return null;
        var menu=Object.FindFirstObjectByType<MetaMenuController>();
        // Text size is a fixed layout contract now; a stored larger value must not reshuffle the cards.
        UiRoot.Apply(new WayOverBedtime.Data.PreferencesData {textScale=2}); menu.ShowChooseNight();
        yield return null; yield return null;
        var pager=menu.view.chooseNight.GetComponentInChildren<UiEntryPager>(true);
        Assert.AreEqual(3,pager.entries.Count(x=>x.activeSelf),"Every night stays on screen.");
        foreach (var action in menu.view.chapterActions)
        {
            Assert.IsTrue(action.gameObject.activeInHierarchy, action.name);
            Assert.IsTrue(action.interactable, action.name);
        }
        foreach (var status in menu.view.chapterStatus) Assert.AreEqual("Play night", status.text);
        UiRoot.Apply(new WayOverBedtime.Data.PreferencesData());
    }
    [UnityTest] public IEnumerator GuestValidationIsVisibleFromTheGuestTab()
    {
        SceneManager.LoadScene("TitleScene");
        yield return new WaitForSecondsRealtime(.5f);
        var menu = Object.FindFirstObjectByType<MetaMenuController>();
        var v = menu.view;
        yield return Tap(v.leaderboardAction,true);
        Assert.IsTrue(v.refresh.gameObject.activeInHierarchy);
        yield return Tap(v.boardTabs.buttons[1],true);
        Assert.IsFalse(v.refresh.gameObject.activeInHierarchy);
        Assert.IsFalse(v.submit.gameObject.activeInHierarchy);
        // The guest form enables itself as soon as the board request settles; offline that is immediate.
        float ready = Time.realtimeSinceStartup + 4f;
        while (!v.nickname.interactable && Time.realtimeSinceStartup < ready) yield return null;
        yield return Tap(v.nickname,true);
        v.nickname.text = "x";
        yield return Tap(v.register,true);
        Assert.IsTrue(v.guest.gameObject.activeInHierarchy);
        StringAssert.Contains("3–16",v.guest.text);
        Assert.AreEqual("x",v.nickname.text);
        Assert.IsNull(Object.FindFirstObjectByType<UiDialogCover>());
        yield return Tap(v.boardTabs.buttons[2],true);
        Assert.IsTrue(v.boardTabs.sections[2].activeInHierarchy);
        yield return Tap(v.boardTabs.buttons[1],true);
        Assert.AreEqual("x",v.nickname.text);
        yield return Tap(v.leaderboard.back,true);
        Assert.IsTrue(v.home.gameObject.activeInHierarchy);
        Assert.IsFalse(UiInputGate.HasModal);
    }

    [UnityTest] public IEnumerator NewerCampaignNoticeRestoresRecordsAndPreservesTheSave()
    {
        var previous = LocalStore.EditorRootOverride;
        var root = Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid().ToString("N"));
        LocalStore.EditorRootOverride = root;
        try
        {
            Directory.CreateDirectory(root);
            var store = new LocalStore();
            const string future = "{\"schemaVersion\":999}";
            File.WriteAllText(store.ProgressPath,future);
            store.SavePreferences(new PreferencesData { tutorialSeen=true });
            SceneManager.LoadScene("TitleScene");
            yield return new WaitForSecondsRealtime(.5f);
            var view = Object.FindFirstObjectByType<MetaMenuController>().view;
            yield return Tap(view.recordsAction,true);
            var notice = Object.FindFirstObjectByType<UiDialogCover>().GetComponent<UiPageView>();
            Assert.IsTrue(notice.name.StartsWith("Notice"));
            StringAssert.Contains("Newer save",notice.description.text);
            Assert.IsFalse(view.records.GetComponent<PaperPage>().Content.blocksRaycasts);
            yield return Tap(notice.primary,true);
            Assert.IsTrue(notice == null);
            var tabs = view.records.GetComponentInChildren<UiSectionTabs>();
            yield return Tap(tabs.buttons[1],true);
            Assert.IsTrue(tabs.sections[1].activeInHierarchy);
            yield return Tap(view.records.back,true);
            Assert.IsTrue(view.home.gameObject.activeInHierarchy);
            Assert.AreEqual(future,File.ReadAllText(store.ProgressPath));
        }
        finally
        {
            LocalStore.EditorRootOverride = previous;
            if (Directory.Exists(root)) Directory.Delete(root,true);
        }
    }

    [UnityTest] public IEnumerator CancellingGuestDeletionRestoresTheFormAndInputOwner()
    {
        var original = WayOverBedtime.Data.GuestSession.Load();
        try
        {
            WayOverBedtime.Data.GuestSession.Save(new WayOverBedtime.Data.GuestSessionData
                {guestId="local-test", nickname="SleepyPanda", bearerToken="fixture"});
            SceneManager.LoadScene("TitleScene");
            yield return new WaitForSecondsRealtime(.5f);
            var v = Object.FindFirstObjectByType<MetaMenuController>().view;
            yield return Tap(v.leaderboardAction,true);
            yield return Tap(v.boardTabs.buttons[1],true);
            yield return Tap(v.deleteGuest,true);
            var dialog = Object.FindObjectsByType<UiPageView>(FindObjectsSortMode.None)
                .Single(page => page.name.StartsWith("Confirmation"));
            var content = v.leaderboard.GetComponent<PaperPage>().Content;
            Assert.AreEqual(0,content.alpha);
            Assert.IsFalse(content.blocksRaycasts);
            Assert.IsFalse(content.interactable);
            yield return Tap(dialog.back,true);
            Assert.IsTrue(dialog == null);
            Assert.AreEqual(1,content.alpha);
            Assert.IsTrue(content.blocksRaycasts && content.interactable && UiInputGate.HasModal);
            Assert.IsTrue(WayOverBedtime.Data.GuestSession.Load().IsRegistered);
            yield return Tap(v.leaderboard.back,true);
            Assert.IsFalse(UiInputGate.HasModal);
        }
        finally { WayOverBedtime.Data.GuestSession.Save(original); }
    }
}
