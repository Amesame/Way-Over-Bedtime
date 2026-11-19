using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WayOverBedtime.Core;

public class FightPandaInputTests
{
    [UnityTest]
    public IEnumerator HiddenPhoneClosedEyesAndPauseBlockAttacks()
    {
        SceneManager.LoadScene("GameScene");
        yield return null;
        yield return null;
        Object.FindFirstObjectByType<NightBriefingPresenter>().CloseHelp();
        var guidance = Object.FindFirstObjectByType<NightBriefingPresenter>();
        guidance.briefing.primary.onClick.Invoke();
        while (NightController.Instance.Phase == WayOverBedtime.Core.NightPhase.Preparation) yield return null;

        NightController night = NightController.Instance;
        PlayerScript player = PlayerScript.Instance;
        Assert.IsNotNull(night);
        Assert.IsNotNull(player);

        player.SetEyesOpenValue(1f);
        player.PullPhoneOut();
        yield return null;
        yield return null;

        Assert.AreEqual(MinigameId.FightPanda, night.Minigame, "minigame");
        Assert.AreEqual(NightPhase.Playing, night.Phase, "phase");
        Assert.IsTrue(night.CanAcceptMinigameTap, "tap acceptance");
        Assert.IsTrue(player.IsPhoneOn(), "phone on");
        Assert.Greater(player.GetEyesOpenValue(), 0.1f, "eyes open");
        Assert.IsNotNull(player.PlayerVisual, "visual");
        Bounds phoneBounds = player.PlayerVisual.PhoneScreenBounds;
        Assert.Greater(phoneBounds.size.sqrMagnitude, 0.0001f, "phone bounds: " + phoneBounds.size);
        Assert.IsTrue(player.PlayerVisual.IsPointOnPhoneScreen(phoneBounds.center), "phone point");

        Vector3 screen = Camera.main.WorldToScreenPoint(phoneBounds.center);
        Assert.IsTrue(player.PlayerVisual.IsPointOnPhoneScreen(Camera.main.ScreenToWorldPoint(screen)), "camera round-trip");
        int health = player.ReturnPandaHealth();

        Assert.IsTrue(night.HandleTap(screen));
        Assert.AreEqual(health - 1, player.ReturnPandaHealth());

        player.PutPhoneAway();
        yield return null;
        Assert.IsFalse(night.HandleTap(screen));
        Assert.AreEqual(health - 1, player.ReturnPandaHealth());

        player.PullPhoneOut();
        player.SetEyesOpenValue(0f);
        yield return null;
        Assert.IsFalse(night.HandleTap(screen));
        Assert.AreEqual(health - 1, player.ReturnPandaHealth());

        player.SetEyesOpenValue(1f);
        yield return new WaitForSeconds(1.1f);
        yield return null;
        screen = Camera.main.WorldToScreenPoint(player.PlayerVisual.PhoneScreenBounds.center);
        Assert.IsTrue(night.HandleTap(screen));
        Assert.AreEqual(health - 2, player.ReturnPandaHealth());

        night.SetPaused(true);
        Assert.IsTrue(night.IsPaused);
        Assert.IsFalse(night.HandleTap(screen));
        night.SetPaused(false);
        Assert.AreEqual(NightPhase.Preparation, night.Phase);
        Assert.AreEqual(0f, Time.timeScale);
        while (NightController.Instance.Phase == WayOverBedtime.Core.NightPhase.Preparation) yield return null;
        Assert.AreEqual(NightPhase.Playing, night.Phase);
    }
}
