using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WayOverBedtime.Core;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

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
        yield return WaitForPhoneOn(player);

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
        yield return WaitForPhoneOn(player);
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

    [UnityTest]
    public IEnumerator SwipeDownFromPhoneScreen_PutsPhoneAwayWithoutClosingEyes()
    {
        SceneManager.LoadScene("GameScene");
        yield return null;
        yield return null;
        var guidance=Object.FindFirstObjectByType<NightBriefingPresenter>();
        guidance.CloseHelp(); guidance.briefing.primary.onClick.Invoke();
        while(NightController.Instance.Phase==NightPhase.Preparation) yield return null;

        PlayerScript player = PlayerScript.Instance;
        MobileGestureManager gestures = Object.FindFirstObjectByType<MobileGestureManager>();
        Assert.IsNotNull(player);
        Assert.IsNotNull(gestures);

        player.SetEyesOpenValue(1f);
        player.PullPhoneOut();
        yield return WaitForPhoneOn(player);

        Assert.IsTrue(player.IsHoldingPhone(), "Phone should be held");
        Assert.IsTrue(player.IsPhoneOn(), "Phone should be on");

        Bounds phoneBounds = player.PlayerVisual.PhoneScreenBounds;
        Vector3 screenCenter = Camera.main.WorldToScreenPoint(phoneBounds.center);

        // Tap on phone to attack
        gestures.Dispatch(screenCenter, screenCenter, 0.1f);
        yield return null;

        // Swipe down starting from the phone screen where the user just attacked
        float pixelsPerDp = Screen.dpi > 0f ? Screen.dpi / 160f : Mathf.Max(1f, Screen.height / 1080f);
        float swipeTravel = 100f * pixelsPerDp;
        Vector2 start = new Vector2(screenCenter.x, screenCenter.y);
        Vector2 end = new Vector2(screenCenter.x, screenCenter.y - swipeTravel);

        gestures.Dispatch(start, end, 0.2f);
        yield return null;

        Assert.IsFalse(player.IsHoldingPhone(), "Phone should be put away after swiping down from phone screen");
        Assert.IsFalse(player.IsPhoneOn(), "Phone power should be off after swiping down");
        Assert.Greater(player.GetEyesOpenValue(), 0.9f, "Eyes must remain open after swiping down to hide phone");
    }

    [UnityTest]
    public IEnumerator RapidAttacks_ThenSwipeDown_PutsPhoneAwayWithoutClosingEyes()
    {
        SceneManager.LoadScene("GameScene");
        yield return null;
        yield return null;
        var guidance=Object.FindFirstObjectByType<NightBriefingPresenter>();
        guidance.CloseHelp(); guidance.briefing.primary.onClick.Invoke();
        while(NightController.Instance.Phase==NightPhase.Preparation) yield return null;

        PlayerScript player = PlayerScript.Instance;
        MobileGestureManager gestures = Object.FindFirstObjectByType<MobileGestureManager>();
        Assert.IsNotNull(player);
        Assert.IsNotNull(gestures);

        player.SetEyesOpenValue(1f);
        player.PullPhoneOut();
        yield return WaitForPhoneOn(player);

        Bounds phoneBounds = player.PlayerVisual.PhoneScreenBounds;
        Vector3 screenCenter = Camera.main.WorldToScreenPoint(phoneBounds.center);

        // Multiple rapid taps on the phone screen
        for (int i = 0; i < 3; i++)
        {
            gestures.Dispatch(screenCenter, screenCenter, 0.05f);
            yield return null;
        }

        // Verify eyes never closed during rapid attacks
        Assert.Greater(player.GetEyesOpenValue(), 0.9f, "Eyes must not close during rapid attacks");
        Assert.IsTrue(player.IsHoldingPhone(), "Phone still held during attacks");

        // Now swipe down immediately from the phone screen
        float pixelsPerDp = Screen.dpi > 0f ? Screen.dpi / 160f : Mathf.Max(1f, Screen.height / 1080f);
        float swipeTravel = 80f * pixelsPerDp;
        Vector2 start = new Vector2(screenCenter.x, screenCenter.y);
        Vector2 end = new Vector2(screenCenter.x, screenCenter.y - swipeTravel);

        gestures.Dispatch(start, end, 0.15f);
        yield return null;

        // Verify phone is put away and eyes stayed open
        Assert.IsFalse(player.IsHoldingPhone(), "Phone must be put away by swipe down");
        Assert.IsFalse(player.IsPhoneOn(), "Phone must be off");
        Assert.Greater(player.GetEyesOpenValue(), 0.9f, "Eyes must remain open after swiping down");
    }

    [UnityTest]
    public IEnumerator StuckDuplicateTouchId_DoesNotToggleEyesAndAllowsAttackTaps()
    {
        Touchscreen virtualScreen = InputSystem.AddDevice<Touchscreen>("TestTouchscreen");
        try
        {
            SceneManager.LoadScene("GameScene");
            yield return null;
            yield return null;
            var guidance=Object.FindFirstObjectByType<NightBriefingPresenter>();
            guidance.CloseHelp(); guidance.briefing.primary.onClick.Invoke();
            while(NightController.Instance.Phase==NightPhase.Preparation) yield return null;

            PlayerScript player = PlayerScript.Instance;
            Assert.IsNotNull(player);

            player.SetEyesOpenValue(1f);
            player.PullPhoneOut();
            var visual = player.PlayerVisual;
            Vector3 revealedPosition = new Vector3(-0.0264f, -1.47f, -2f);
            float deadline = Time.realtimeSinceStartup + 3f;
            while (Vector3.Distance(visual.transform.localPosition, revealedPosition) > 0.01f && Time.realtimeSinceStartup < deadline)
                yield return null;
            Assert.LessOrEqual(Vector3.Distance(visual.transform.localPosition, revealedPosition), 0.01f, "Phone reveal must finish");
            yield return WaitForPhoneOn(player);
            Vector2 phoneCenter = Camera.main.WorldToScreenPoint(visual.PhoneScreenBounds.center);
            Assert.IsTrue(new Rect(0, 0, Screen.width, Screen.height).Contains(phoneCenter), "Tap must be on screen");
            int initialHealth = player.ReturnPandaHealth();

            // Reproduce the Unity Device Simulator bug: Began(id=1), missed Ended, Began(id=1), Ended(id=1)
            InputSystem.QueueStateEvent(virtualScreen, new TouchState
            {
                touchId = 1,
                phase = TouchPhase.Began,
                position = new Vector2(100f, 100f)
            });
            yield return null;

            InputSystem.QueueStateEvent(virtualScreen, new TouchState
            {
                touchId = 1,
                phase = TouchPhase.Began,
                position = new Vector2(120f, 120f)
            });
            yield return null;

            InputSystem.QueueStateEvent(virtualScreen, new TouchState
            {
                touchId = 1,
                phase = TouchPhase.Ended,
                position = new Vector2(120f, 120f)
            });
            yield return null;
            yield return null;

            // Now perform a normal ~100ms click on the phone screen to attack Panda
            InputSystem.QueueStateEvent(virtualScreen, new TouchState
            {
                touchId = 1,
                phase = TouchPhase.Began,
                position = phoneCenter
            });
            yield return new WaitForSecondsRealtime(0.1f);

            // Eyes must NOT close during a single-finger click even after the duplicate-ID glitch
            Assert.Greater(player.GetEyesOpenValue(), 0.9f, "Single click must not close eyes after stuck duplicate touchId");

            InputSystem.QueueStateEvent(virtualScreen, new TouchState
            {
                touchId = 1,
                phase = TouchPhase.Ended,
                position = phoneCenter
            });
            yield return null;

            Assert.Greater(player.GetEyesOpenValue(), 0.9f, "Eyes must stay open after releasing attack tap");
            Assert.AreEqual(initialHealth - 1, player.ReturnPandaHealth(), "Attack tap on phone screen must deal damage");
        }
        finally
        {
            InputSystem.RemoveDevice(virtualScreen);
        }
    }

    [UnityTest]
    public IEnumerator TwoDistinctFingersHeld_ClosesAndOpensEyes()
    {
        Touchscreen virtualScreen = InputSystem.AddDevice<Touchscreen>("TestMultiTouchscreen");
        try
        {
            SceneManager.LoadScene("GameScene");
            yield return null;
            yield return null;
            var guidance=Object.FindFirstObjectByType<NightBriefingPresenter>();
            guidance.CloseHelp(); guidance.briefing.primary.onClick.Invoke();
            while(NightController.Instance.Phase==NightPhase.Preparation) yield return null;

            PlayerScript player = PlayerScript.Instance;
            Assert.IsNotNull(player);
            Assert.Greater(player.GetEyesOpenValue(), 0.9f, "Eyes start open");

            // Place two genuinely distinct fingers (touchId 1 and touchId 2)
            InputSystem.QueueStateEvent(virtualScreen, new TouchState
            {
                touchId = 1,
                phase = TouchPhase.Began,
                position = new Vector2(300f, 300f)
            });
            InputSystem.QueueStateEvent(virtualScreen, new TouchState
            {
                touchId = 2,
                phase = TouchPhase.Began,
                position = new Vector2(500f, 300f)
            });
            yield return new WaitForSecondsRealtime(0.12f);

            Assert.LessOrEqual(player.GetEyesOpenValue(), 0.1f, "Holding two distinct fingers must close eyes");

            // Release both fingers
            InputSystem.QueueStateEvent(virtualScreen, new TouchState
            {
                touchId = 1,
                phase = TouchPhase.Ended,
                position = new Vector2(300f, 300f)
            });
            InputSystem.QueueStateEvent(virtualScreen, new TouchState
            {
                touchId = 2,
                phase = TouchPhase.Ended,
                position = new Vector2(500f, 300f)
            });
            yield return null;
            yield return null;

            Assert.Greater(player.GetEyesOpenValue(), 0.9f, "Releasing fingers must open eyes");
        }
        finally
        {
            InputSystem.RemoveDevice(virtualScreen);
        }
    }
    [UnityTest]
    public IEnumerator PhoneTurnsOnAfterDelayOnceFullyPulledOut()
    {
        SceneManager.LoadScene("GameScene");
        yield return null;
        yield return null;
        var guidance = Object.FindFirstObjectByType<NightBriefingPresenter>();
        guidance.CloseHelp();
        guidance.briefing.primary.onClick.Invoke();
        while (NightController.Instance.Phase == NightPhase.Preparation) yield return null;

        PlayerScript player = PlayerScript.Instance;
        Assert.IsNotNull(player);
        Assert.IsNotNull(player.PlayerVisual);

        player.SetEyesOpenValue(1f);
        player.PullPhoneOut();
        Assert.IsTrue(player.IsHoldingPhone());
        Assert.IsFalse(player.IsPhoneOn(), "Phone must not turn on immediately when pulled out");

        float pullDeadline = Time.realtimeSinceStartup + 3f;
        while (!player.PlayerVisual.IsPhoneFullyPulledOut && Time.realtimeSinceStartup < pullDeadline)
        {
            Assert.IsFalse(player.IsPhoneOn(), "Phone must stay off while still being pulled out");
            yield return null;
        }
        Assert.IsTrue(player.PlayerVisual.IsPhoneFullyPulledOut, "Phone pull-out animation must finish");
        Assert.IsFalse(player.IsPhoneOn(), "Phone must still be off right when pull-out finishes");

        yield return new WaitForSeconds(0.1f);
        Assert.IsFalse(player.IsPhoneOn(), "Phone must stay off before 0.2s has elapsed after full pull-out");

        yield return new WaitForSeconds(0.15f);
        Assert.IsTrue(player.IsPhoneOn(), "Phone must turn on 0.2s after being fully pulled out");

        // Putting phone away during the pull-out/delay must cancel turning on
        player.PutPhoneAway();
        Assert.IsFalse(player.IsPhoneOn());
        yield return new WaitForSeconds(0.1f);
        player.PullPhoneOut();
        yield return new WaitForSeconds(0.2f);
        player.PutPhoneAway();
        yield return new WaitForSeconds(1.2f);
        Assert.IsFalse(player.IsPhoneOn(), "Cancelled pull-out must never turn the phone on");
    }

    [UnityTest]
    public IEnumerator CooldownFreezesWhileHiddenOrEyesClosed()
    {
        SceneManager.LoadScene("GameScene"); yield return null; yield return null;
        var guide=Object.FindFirstObjectByType<NightBriefingPresenter>(); guide.CloseHelp(); guide.briefing.primary.onClick.Invoke();
        while(NightController.Instance.Phase==WayOverBedtime.Core.NightPhase.Preparation) yield return null;
        var player=PlayerScript.Instance; player.PullPhoneOut(); player.SetEyesOpenValue(1);
        yield return WaitForPhoneOn(player);
        player.Attack(); Assert.IsFalse(player.AttackReady);
        yield return new WaitForSeconds(.2f); player.PutPhoneAway();
        yield return new WaitForSeconds(1.2f); Assert.IsFalse(player.AttackReady);
        player.PullPhoneOut(); player.SetEyesOpenValue(0);
        yield return new WaitForSeconds(1.2f); Assert.IsFalse(player.AttackReady);
        player.SetEyesOpenValue(1); yield return WaitForPhoneOn(player); yield return new WaitForSeconds(.85f); Assert.IsTrue(player.AttackReady);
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
