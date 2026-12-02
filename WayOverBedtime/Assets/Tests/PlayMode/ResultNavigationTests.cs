using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WayOverBedtime.Core;
using WayOverBedtime.Data;

public sealed class ResultNavigationTests : UiPointerFixture
{
    [UnityTest] public IEnumerator SimultaneousConfirmationCommitsOnceAndRestoresInput()
    {
        SceneManager.LoadScene("TitleScene");
        yield return null;
        yield return null;
        var menu = Object.FindFirstObjectByType<MetaMenuController>();
        int decisions = 0;
        UiDialog.Confirm(menu.transform,"Confirm action?","This operation changes a record.","Confirm",() => decisions++);
        var dialog = Object.FindFirstObjectByType<UiDialogCover>().GetComponent<UiPageView>();
        yield return new WaitForSecondsRealtime(.3f);
        yield return TwoFingerTap(dialog.primary);
        Assert.AreEqual(1,decisions);
        Assert.IsNull(Object.FindFirstObjectByType<UiDialogCover>());
        yield return Tap(menu.view.helpAction,true);
        Assert.IsTrue(menu.guidance.help.gameObject.activeInHierarchy);
    }

#if UNITY_EDITOR
    [UnityTest] public IEnumerator RetrySaveAfterWriteFailureAndDiscardWithNewerSchema()
    {
        var previousRoot = LocalStore.EditorRootOverride;
        var previousRun = UiSessionContext.Result;
        var root = System.IO.Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid().ToString("N"));
        LocalStore.EditorRootOverride = root;
        try
        {
            var store = new LocalStore();
            var run = new RunUiSummary {runId="recovered-result",night=1,victory=true,objectiveProgress=60};
            UiSessionContext.Result = run;
            string obstruction = store.ProgressPath + ".tmp";
            System.IO.Directory.CreateDirectory(obstruction);
            Assert.AreEqual(SaveStatus.Failed,RunResultStore.Save(run));
            SceneManager.LoadScene("WinScene");
            yield return null;
            yield return null;
            yield return new WaitForSecondsRealtime(.3f);
            var result = Object.FindFirstObjectByType<RunResultPresenter>();
            Assert.AreEqual("Progress not saved",result.view.status.text);
            System.IO.Directory.Delete(obstruction);
            yield return Tap(result.retrySave,true);
            Assert.AreEqual(SaveStatus.Saved,run.saveOutcome);
            store.LoadProgress(out var recovered);
            CollectionAssert.AreEqual(new[]{1},recovered.completedNightIds);
            Assert.AreEqual(1,recovered.recentResults.Length);
            Assert.IsFalse(result.retrySave.gameObject.activeInHierarchy);
            string future = "{\"schemaVersion\":999}";
            System.IO.File.WriteAllText(store.ProgressPath,future);
            Assert.AreEqual(SaveStatus.FutureSchemaPreserved,RunResultStore.Save(run));
            SceneManager.LoadScene("WinScene");
            yield return null;
            yield return null;
            yield return new WaitForSecondsRealtime(.3f);
            result=Object.FindFirstObjectByType<RunResultPresenter>();
            Assert.AreEqual("Newer save preserved",result.view.status.text);
            yield return Tap(result.view.primary,true);
            var dialog=Object.FindFirstObjectByType<UiDialogCover>().GetComponent<UiPageView>();
            yield return Tap(dialog.primary,true);
            while (UiSceneTransition.IsLoading) yield return null;
            Assert.AreEqual("TitleScene",SceneManager.GetActiveScene().name);
            Assert.IsNull(UiSessionContext.Result);
            Assert.AreEqual(future,System.IO.File.ReadAllText(store.ProgressPath));
        }
        finally
        {
            LocalStore.EditorRootOverride = previousRoot;
            UiSessionContext.Result = previousRun;
            if (System.IO.Directory.Exists(root)) System.IO.Directory.Delete(root,true);
        }
    }
#endif
    [UnityTest] public IEnumerator NextUnclearedNightAndRetryKeepTheirLabeledDestinations()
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
            yield return new WaitForSecondsRealtime(.25f);
            yield return Tap(result.view.primary, true, settle: 0);
            Assert.IsTrue(UiSceneTransition.IsLoading);
            Assert.IsFalse(UiSceneTransition.Load("TitleScene"),"A second transition must be rejected.");
            while(UiSceneTransition.IsLoading) yield return null;
            int expectedNight = night;
            if (victory)
            {
                new LocalStore().LoadProgress(out var progress);
                for (int n = 1; n <= 3; n++)
                    if (System.Array.IndexOf(progress.completedNightIds ?? System.Array.Empty<int>(), n) < 0) { expectedNight = n; break; }
            }
            Assert.AreEqual(UiSessionContext.SceneForNight(expectedNight),SceneManager.GetActiveScene().name);
            Assert.AreEqual(NightPhase.Menu,NightController.Instance.Phase);
        }
        UiSessionContext.Result=null;
    }
    [UnityTest] public IEnumerator UnsavedResultDialogCoversAndRestoresTheResult()
    {
        UiSessionContext.Result=new RunUiSummary {night=3,victory=true,saveOutcome=SaveStatus.Failed,objectiveProgress=7};
        SceneManager.LoadScene("WinScene"); yield return null; yield return null;
        var result=Object.FindFirstObjectByType<RunResultPresenter>();
        yield return new WaitForSecondsRealtime(.25f);
        yield return Tap(result.view.primary, true);
        yield return new WaitForSecondsRealtime(.2f);
        var group=result.view.GetComponent<PaperPage>().Content; Assert.IsNotNull(group);
        Assert.AreEqual(0,group.alpha); Assert.IsFalse(group.blocksRaycasts); Assert.IsFalse(group.interactable);
        var dialogs=Object.FindObjectsByType<UiPageView>(FindObjectsSortMode.None);
        var dialog=System.Array.Find(dialogs,x=>x.name.StartsWith("Confirmation")); Assert.IsNotNull(dialog);
        yield return Tap(dialog.back, true);
        Assert.AreEqual(1,group.alpha); Assert.IsTrue(group.blocksRaycasts); Assert.IsTrue(group.interactable);
        Assert.IsNotNull(UiSessionContext.Result,"Cancel must retain the unsaved run");
        UiSessionContext.Result=null;
        SceneManager.LoadScene("WinScene"); yield return null; yield return null;
        result=Object.FindFirstObjectByType<RunResultPresenter>();
        Assert.IsTrue(result.emptyState.activeInHierarchy);
        Assert.IsFalse(result.composition.activeInHierarchy);
    }
}
