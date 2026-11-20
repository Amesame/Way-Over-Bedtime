using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WayOverBedtime.Core;
using WayOverBedtime.Data;

public sealed class ResultNavigationTests
{
    [UnityTest] public IEnumerator NextNightAndRetryKeepTheirLabeledDestinations()
    {
        for(int i=0;i<4;i++)
        {
            int night=i<2 ? i+1 : i;
            bool victory=i<2;
            UiSessionContext.Result=new RunUiSummary { runId="navigation-fixture",night=night,minigame=(MinigameId)(night-1),
                objectiveProgress=7,victory=victory,defeatCause=victory ? DefeatCause.None : DefeatCause.Obstacle,saveOutcome=SaveStatus.Saved };
            SceneManager.LoadScene(victory ? "WinScene" : "DeathScene"); yield return null; yield return null;
            var result=Object.FindFirstObjectByType<RunResultPresenter>();
            Assert.IsNotNull(result.objective);
            StringAssert.StartsWith("7 / ",result.objective.text);
            result.Primary();
            Assert.IsTrue(UiSceneTransition.IsLoading);
            Assert.IsFalse(UiSceneTransition.Load("TitleScene"),"A second transition must be rejected.");
            while(UiSceneTransition.IsLoading) yield return null;
            Assert.AreEqual(UiSessionContext.SceneForNight(victory ? night+1 : night),SceneManager.GetActiveScene().name);
            Assert.AreEqual(NightPhase.Menu,NightController.Instance.Phase);
        }
        UiSessionContext.Result=null;
    }
    [UnityTest] public IEnumerator UnsavedResultDialogCoversAndRestoresTheResult()
    {
        UiSessionContext.Result=new RunUiSummary {night=3,victory=true,saveOutcome=SaveStatus.Failed,objectiveProgress=7};
        SceneManager.LoadScene("WinScene"); yield return null; yield return null;
        var result=Object.FindFirstObjectByType<RunResultPresenter>(); result.Primary();
        yield return new WaitForSecondsRealtime(.2f);
        var group=result.view.GetComponent<PaperPage>().Content; Assert.IsNotNull(group);
        Assert.AreEqual(0,group.alpha); Assert.IsFalse(group.blocksRaycasts); Assert.IsFalse(group.interactable);
        var dialogs=Object.FindObjectsByType<UiPageView>(FindObjectsSortMode.None);
        var dialog=System.Array.Find(dialogs,x=>x.name.StartsWith("Confirmation")); Assert.IsNotNull(dialog);
        dialog.back.onClick.Invoke(); yield return null;
        Assert.AreEqual(1,group.alpha); Assert.IsTrue(group.blocksRaycasts); Assert.IsTrue(group.interactable);
        Assert.IsNotNull(UiSessionContext.Result,"Cancel must retain the unsaved run");
        UiSessionContext.Result=null;
        SceneManager.LoadScene("WinScene"); yield return null; yield return null;
        result=Object.FindFirstObjectByType<RunResultPresenter>();
        Assert.IsTrue(result.emptyState.activeInHierarchy);
        Assert.IsFalse(result.composition.activeInHierarchy);
    }
}
