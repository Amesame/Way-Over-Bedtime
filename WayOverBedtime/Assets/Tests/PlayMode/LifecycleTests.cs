using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class LifecycleTests
{
    [UnityTest]
    public IEnumerator LifecyclePause_ShowsPausePanelAndFreezesRun()
    {
        SceneManager.LoadScene("GameScene");
        yield return null;
        yield return null;

        var guidance = Object.FindFirstObjectByType<NightBriefingPresenter>();
        guidance.CloseHelp(); guidance.briefing.primary.onClick.Invoke();
        while (NightController.Instance.Phase == WayOverBedtime.Core.NightPhase.Preparation) yield return null;
        NightController.Instance.SetPhase(WayOverBedtime.Core.NightPhase.Recheck);
        LifecycleGuard guard = Object.FindFirstObjectByType<LifecycleGuard>();
        Assert.IsNotNull(guard, "LifecycleGuard is missing from GameScene");

        guard.PauseForLifecycle();
        yield return null;

        Assert.IsTrue(NightController.Instance.IsPaused);
        GameUiBinder binder = Object.FindFirstObjectByType<GameUiBinder>();
        Assert.IsNotNull(binder, "GameUiBinder is missing from the Canvas");
        Assert.IsTrue(binder.IsPauseVisible);
        Assert.AreEqual(0f, Time.timeScale);

        binder.Resume();
        yield return null;

        Assert.AreEqual(WayOverBedtime.Core.NightPhase.Preparation, NightController.Instance.Phase);
        Assert.AreEqual(0f, Time.timeScale);
        while (NightController.Instance.Phase == WayOverBedtime.Core.NightPhase.Preparation) yield return null;
        Assert.AreEqual(WayOverBedtime.Core.NightPhase.Recheck, NightController.Instance.Phase);
        Assert.AreEqual(1f, Time.timeScale);
    }
}
