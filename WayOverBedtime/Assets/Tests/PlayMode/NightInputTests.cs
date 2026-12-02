using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WayOverBedtime.Core;

public class NightInputTests
{
    [UnityTest]
    public IEnumerator Night2InputDiagnostics()
    {
        yield return LoadAndRevealPhone("Night2Scene");
        NightController night = Object.FindFirstObjectByType<NightController>();
        PlayerScript player = PlayerScript.Instance;
        Assert.IsNotNull(player);
        Assert.AreEqual(NightPhase.Playing, night.Phase);
        Assert.IsTrue(night.CanAcceptMinigameTap);
        Assert.IsTrue(player.IsPhoneOn(), "phone not on");
        Assert.IsTrue(player.IsHoldingPhone(), "phone not held");
        Assert.Greater(player.GetEyesOpenValue(), 0.9f, "eyes not open");
        Assert.IsNotNull(player.PlayerVisual, "player visual missing");
        Bounds bounds = player.PlayerVisual.PhoneScreenBounds;
        Assert.Greater(bounds.size.sqrMagnitude, 0.0001f, "phone bounds empty: " + bounds.size);
        Assert.IsTrue(player.PlayerVisual.IsPointOnPhoneScreen(bounds.center), "phone point rejected");
        Assert.IsNotNull(Camera.main, "camera missing");
        Vector3 screen = Camera.main.WorldToScreenPoint(bounds.center);
        Assert.IsTrue(night.HandleTap(screen), "handle tap rejected");
    }

    [UnityTest]
    public IEnumerator Night2_TapStartsJumpingPandaJump()
    {
        yield return LoadAndRevealPhone("Night2Scene");

        NightController night = Object.FindFirstObjectByType<NightController>();
        JumpingPandaHost host = Object.FindFirstObjectByType<JumpingPandaHost>();
        Assert.IsNotNull(night);
        Assert.IsNotNull(host);

        Vector3 worldCenter = PlayerScript.Instance.PlayerVisual.PhoneScreenBounds.center;
        Vector3 screenPoint = Camera.main.WorldToScreenPoint(worldCenter);
        Assert.IsTrue(night.HandleTap(screenPoint));
        Assert.IsTrue(host.Model.IsJumping);
    }

    [UnityTest]
    public IEnumerator Night3_LaneTapsMoveAdjacentLane()
    {
        yield return LoadAndRevealPhone("Night3Scene");

        NightController night = Object.FindFirstObjectByType<NightController>();
        LaneRunnerHost host = Object.FindFirstObjectByType<LaneRunnerHost>();
        Assert.IsNotNull(night);
        Assert.IsNotNull(host);
        Assert.AreEqual(Lane.Centre, host.Model.CurrentLane);

        Bounds bounds = PlayerScript.Instance.PlayerVisual.PhoneScreenBounds;
        Vector3 left = Camera.main.WorldToScreenPoint(bounds.center - Vector3.right * bounds.extents.x * 0.25f);
        Vector3 right = Camera.main.WorldToScreenPoint(bounds.center + Vector3.right * bounds.extents.x * 0.25f);

        Assert.IsTrue(night.HandleTap(left));
        Assert.AreEqual(Lane.Left, host.Model.CurrentLane);
        Assert.IsFalse(night.HandleTap(left));
        Assert.AreEqual(Lane.Left, host.Model.CurrentLane);
        Assert.IsTrue(night.HandleTap(right));
        Assert.AreEqual(Lane.Centre, host.Model.CurrentLane);
    }

    private static IEnumerator LoadAndRevealPhone(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
        yield return null;
        yield return null;
        Object.FindFirstObjectByType<NightBriefingPresenter>().CloseHelp();
        var guidance = Object.FindFirstObjectByType<NightBriefingPresenter>();
        guidance.briefing.primary.onClick.Invoke();
        while (NightController.Instance.Phase == WayOverBedtime.Core.NightPhase.Preparation) yield return null;

        PlayerScript.Instance.SetEyesOpenValue(1f);
        PlayerScript.Instance.PullPhoneOut();
        float deadline = Time.realtimeSinceStartup + 3f;
        while (!PlayerScript.Instance.IsPhoneOn() && Time.realtimeSinceStartup < deadline) yield return null;
        Assert.AreEqual(NightPhase.Playing, NightController.Instance.Phase);
        Assert.IsFalse(UiInputGate.HasModal);
        Assert.IsTrue(PlayerScript.Instance.PlayerVisual.IsPointOnPhoneScreen(PlayerScript.Instance.PlayerVisual.PhoneScreenBounds.center));
    }
}
