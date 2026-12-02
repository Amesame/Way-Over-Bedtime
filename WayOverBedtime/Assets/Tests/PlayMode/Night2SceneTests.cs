using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WayOverBedtime.Core;

public class Night2SceneTests
{
    [UnityTest]
    public IEnumerator Night2Scene_HasJumpingPandaHostAndView()
    {
        SceneManager.LoadScene("Night2Scene");
        yield return null;
        yield return null;

        NightController night = Object.FindFirstObjectByType<NightController>();
        Assert.IsNotNull(night);
        Assert.AreEqual(MinigameId.JumpingPanda, night.Minigame);

        JumpingPandaHost host = Object.FindFirstObjectByType<JumpingPandaHost>();
        Assert.IsNotNull(host, "JumpingPandaHost is missing");
        Assert.IsNotNull(host.Model);
        Assert.IsFalse(host.Won);

        // The reveal animation keeps the phone under a presentation root; the screen content is
        // asserted through the visual rather than a fixed scene path.
        var visual = Object.FindFirstObjectByType<PlayerVisualScript>();
        Assert.IsNotNull(visual, "PlayerVisual is missing");
        var screen = visual.transform.Find("Screen");
        Assert.IsNotNull(screen, "Screen is missing");
        Assert.IsNotNull(screen.Find("JumpTrack"));
        Assert.IsNotNull(screen.Find("JumpPanda"));
        Assert.IsNotNull(screen.Find("JumpObstacle"));
    }

    [UnityTest]
    public IEnumerator ClearedObstacle_ContinuesToLeftEdgeBeforeDespawning()
    {
        SceneManager.LoadScene("Night2Scene");
        yield return null;
        yield return null;
        var guidance = Object.FindFirstObjectByType<NightBriefingPresenter>();
        guidance.CloseHelp();
        guidance.briefing.primary.onClick.Invoke();
        while (NightController.Instance.Phase == NightPhase.Preparation) yield return null;

        PlayerScript player = PlayerScript.Instance;
        JumpingPandaHost host = JumpingPandaHost.Instance;
        player.SetEyesOpenValue(1f);
        player.PullPhoneOut();
        float deadline = Time.realtimeSinceStartup + 3f;
        while (!player.IsPhoneOn() && Time.realtimeSinceStartup < deadline) yield return null;

        // Advance to just before first obstacle and jump over it
        while (host.Model.SimulationTime < 1.6f) yield return null;
        Assert.IsTrue(host.TryJump());
        while (host.Model.Score < 1) yield return null;

        // Shortly after passing the panda, the cleared obstacle should still be visible moving left
        yield return new WaitForSeconds(0.25f);
        Assert.IsNotNull(host.ExitingObstacle);
        Assert.IsTrue(host.ExitingObstacle.enabled, "Cleared obstacle must remain visible past the panda");
        float pandaX = GameObject.Find("MainGame/Player/PlayerVisual/Screen/JumpPanda").transform.localPosition.x;
        Assert.Less(host.ExitingObstacle.transform.localPosition.x, pandaX, "Cleared obstacle must travel past the panda toward the left edge");

        // Once it passes the left edge of the phone screen, it should despawn
        yield return new WaitForSeconds(0.85f);
        Assert.IsFalse(host.ExitingObstacle.enabled, "Cleared obstacle must despawn after leaving the phone screen");
    }
}
