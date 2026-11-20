using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class UiResponsiveTests
{
    [UnityTest] public IEnumerator EnlargedChaptersPageWithoutChangingUnlocks()
    {
        SceneManager.LoadScene("TitleScene"); yield return null; yield return null;
        var menu=Object.FindFirstObjectByType<MetaMenuController>();
        UiRoot.Apply(new WayOverBedtime.Data.PreferencesData {textScale=2}); menu.ShowChooseNight();
        yield return null; yield return null;
        var pager=menu.view.chooseNight.GetComponentInChildren<UiEntryPager>(true);
        Assert.AreEqual(1,pager.entries.Count(x=>x.activeSelf));
        Assert.IsTrue(menu.view.chapterActions[0].gameObject.activeInHierarchy);
        pager.next.onClick.Invoke(); yield return null;
        Assert.IsFalse(menu.view.chapterActions[0].gameObject.activeInHierarchy);
        Assert.IsTrue(menu.view.chapterActions[1].gameObject.activeInHierarchy);
        Assert.IsFalse(menu.view.chapterActions[1].interactable,"Pagination must not unlock a night");
        UiRoot.Apply(new WayOverBedtime.Data.PreferencesData()); yield return null; yield return null;
        Assert.AreEqual(3,pager.entries.Count(x=>x.activeSelf));
    }
    [UnityTest] public IEnumerator GuestValidationIsVisibleFromTheGuestTab()
    {
        SceneManager.LoadScene("TitleScene"); yield return null; yield return null;
        var menu=Object.FindFirstObjectByType<MetaMenuController>(); menu.ShowLeaderboard();
        menu.view.leaderboard.GetComponentInChildren<UiSectionTabs>(true).Select(1);
        Assert.IsTrue(menu.view.nickname.gameObject.activeInHierarchy, "An unregistered guest can edit the nickname");
        menu.view.nickname.text="x"; menu.view.register.onClick.Invoke(); yield return null;
        var dialog=Object.FindObjectsByType<UiPageView>(FindObjectsSortMode.None).Single(x=>x.name.StartsWith("Confirmation"));
        StringAssert.Contains("3–16",dialog.description.text);
        Assert.IsTrue(UiInputGate.HasModal);
        yield return new WaitForSecondsRealtime(.2f);
        var content = menu.view.leaderboard.GetComponent<PaperPage>().Content;
        Assert.AreEqual(0,content.alpha);
        Assert.IsFalse(content.blocksRaycasts);
        Assert.IsFalse(content.interactable);
        dialog.primary.onClick.Invoke(); yield return null;
        Assert.IsTrue(menu.view.nickname.gameObject.activeInHierarchy);
        Assert.IsTrue(dialog==null);
        Assert.AreEqual(1,content.alpha);
        Assert.IsTrue(content.blocksRaycasts);
        Assert.IsTrue(content.interactable);
        Assert.IsTrue(UiInputGate.HasModal,"The underlying leaderboard still owns input");
        menu.HidePanels(); yield return null;
        Assert.IsFalse(UiInputGate.HasModal);
    }
}
