using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class MinigameHostFreezeTests
{
    [UnityTest]
    public IEnumerator Night2HostFreezesWhilePhoneIsHidden()
    {
        SceneManager.LoadScene("Night2Scene");
        yield return null;
        yield return null;
        Object.FindFirstObjectByType<NightBriefingPresenter>().CloseHelp();
        var guidance = Object.FindFirstObjectByType<NightBriefingPresenter>();
        guidance.briefing.primary.onClick.Invoke();
        while (NightController.Instance.Phase == WayOverBedtime.Core.NightPhase.Preparation) yield return null;

        PlayerScript player = PlayerScript.Instance;
        JumpingPandaHost host = JumpingPandaHost.Instance;
        Assert.IsNotNull(player);
        Assert.IsNotNull(host);

        player.SetEyesOpenValue(1f);
        player.PullPhoneOut();
        yield return WaitForPhoneOn(player);
        yield return new WaitForSeconds(0.3f);

        float before = host.Model.SimulationTime;
        Assert.Greater(before, 0f);

        player.PutPhoneAway();
        yield return new WaitForSeconds(0.3f);
        Assert.AreEqual(before, host.Model.SimulationTime, 0.001f);

        player.PullPhoneOut();
        yield return WaitForPhoneOn(player);
        yield return new WaitForSeconds(0.3f);
        Assert.Greater(host.Model.SimulationTime, before);

        float beforeEyesClosed = host.Model.SimulationTime;
        player.SetEyesOpenValue(0f);
        yield return new WaitForSeconds(0.2f);
        Assert.Greater(host.Model.SimulationTime, beforeEyesClosed, "JumpingPanda should keep running when eyes are closed while phone is on");

        player.SetEyesOpenValue(1f);
        float beforeInspection = host.Model.SimulationTime;
        NightController.Instance.SetPhase(WayOverBedtime.Core.NightPhase.Inspection);
        yield return new WaitForSeconds(0.2f);
        Assert.Greater(host.Model.SimulationTime, beforeInspection, "JumpingPanda should keep running during enemy inspection while phone is on");
    }

    [UnityTest]
    public IEnumerator Night3HostFreezesWhilePhoneIsHidden()
    {
        SceneManager.LoadScene("Night3Scene");
        yield return null;
        yield return null;
        Object.FindFirstObjectByType<NightBriefingPresenter>().CloseHelp();
        var guidance = Object.FindFirstObjectByType<NightBriefingPresenter>();
        guidance.briefing.primary.onClick.Invoke();
        while (NightController.Instance.Phase == WayOverBedtime.Core.NightPhase.Preparation) yield return null;

        PlayerScript player = PlayerScript.Instance;
        LaneRunnerHost host = LaneRunnerHost.Instance;
        Assert.IsNotNull(player);
        Assert.IsNotNull(host);

        player.SetEyesOpenValue(1f);
        player.PullPhoneOut();
        yield return WaitForPhoneOn(player);
        yield return new WaitForSeconds(0.3f);

        float before = host.Model.SimulationTime;
        Assert.Greater(before, 0f);

        player.PutPhoneAway();
        yield return new WaitForSeconds(0.3f);
        Assert.AreEqual(before, host.Model.SimulationTime, 0.001f);

        player.PullPhoneOut();
        yield return WaitForPhoneOn(player);
        yield return new WaitForSeconds(0.3f);
        Assert.Greater(host.Model.SimulationTime, before);

        float beforeEyesClosed = host.Model.SimulationTime;
        player.SetEyesOpenValue(0f);
        yield return new WaitForSeconds(0.2f);
        Assert.Greater(host.Model.SimulationTime, beforeEyesClosed, "LaneRunner should keep running when eyes are closed while phone is on");

        player.SetEyesOpenValue(1f);
        float beforeInspection = host.Model.SimulationTime;
        NightController.Instance.SetPhase(WayOverBedtime.Core.NightPhase.Inspection);
        yield return new WaitForSeconds(0.2f);
        Assert.Greater(host.Model.SimulationTime, beforeInspection, "LaneRunner should keep running during enemy inspection while phone is on");
    }

    private static IEnumerator WaitForPhoneOn(PlayerScript player, float timeout = 3f)
    {
        float deadline = Time.realtimeSinceStartup + timeout;
        while (!player.IsPhoneOn() && Time.realtimeSinceStartup < deadline)
        {
            yield return null;
        }
    }
}
