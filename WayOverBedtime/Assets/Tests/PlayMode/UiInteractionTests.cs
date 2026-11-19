using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WayOverBedtime.Core;

public class UiInteractionTests
{
    private static IEnumerator StartNight(string scene)
    {
        SceneManager.LoadScene(scene); yield return null; yield return null;
        var guidance=Object.FindFirstObjectByType<NightBriefingPresenter>();
        guidance.CloseHelp(); guidance.briefing.primary.onClick.Invoke();
        while (NightController.Instance.Phase == WayOverBedtime.Core.NightPhase.Preparation) yield return null;
    }
    [UnityTest] public IEnumerator ContactBeginningOnUiRemainsOwnedAfterLeavingItsBounds()
    {
        yield return StartNight("GameScene");
        var binder=Object.FindFirstObjectByType<GameUiBinder>();
        Canvas.ForceUpdateCanvases();
        var point=UnityEngine.RectTransformUtility.WorldToScreenPoint(null,binder.pauseAction.transform.position);
        Assert.IsTrue(UiInputGate.BeginContact(41,point));
        Assert.IsTrue(UiInputGate.IsOwned(41));
        Assert.IsFalse(UiInputGate.BeginContact(42,new Vector2(Screen.width*.8f,Screen.height*.5f)));
        Assert.IsTrue(UiInputGate.IsOwned(41));
        UiInputGate.EndContact(41); Assert.IsFalse(UiInputGate.IsOwned(41));
    }
    [UnityTest] public IEnumerator ModalBlocksTapsSwipesAndSettingsReturnsToPause()
    {
        yield return StartNight("GameScene");
        var player=PlayerScript.Instance; player.PutPhoneAway();
        var binder=Object.FindFirstObjectByType<GameUiBinder>(); binder.ShowPause();
        Assert.IsTrue(UiInputGate.BlocksCommands);
        var gestures=Object.FindFirstObjectByType<MobileGestureManager>();
        typeof(MobileGestureManager).GetMethod("Dispatch",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).Invoke(gestures,
            new object[]{new Vector2(300,100),new Vector2(300,500),.2f});
        Assert.IsFalse(player.IsPhoneOn());
        Object.FindFirstObjectByType<MetaMenuController>().ShowSettings();
        Object.FindFirstObjectByType<MetaMenuController>().HidePanels();
        Assert.IsTrue(binder.IsPauseVisible); Assert.AreEqual(NightPhase.Paused,NightController.Instance.Phase);
    }
    [UnityTest] public IEnumerator RepeatedPauseAndInterruptedPreparationKeepOriginalPhase()
    {
        yield return StartNight("Night2Scene");
        var night=NightController.Instance; night.SetPhase(NightPhase.FakeDeparture);
        night.SetPaused(true); night.SetPaused(true); night.SetPaused(false);
        Assert.AreEqual(NightPhase.Preparation,night.Phase);
        Object.FindFirstObjectByType<LifecycleGuard>().PauseForLifecycle();
        Assert.AreEqual(NightPhase.Paused,night.Phase);
        Object.FindFirstObjectByType<GameUiBinder>().Resume();
        while (NightController.Instance.Phase == WayOverBedtime.Core.NightPhase.Preparation) yield return null;
        Assert.AreEqual(NightPhase.FakeDeparture,night.Phase);
    }
    [UnityTest] public IEnumerator PhoneSurfaceWorksWithFightRendererDisabled()
    {
        yield return StartNight("Night3Scene");
        var player=PlayerScript.Instance; player.PullPhoneOut(); yield return new WaitForSeconds(.3f);
        Assert.IsTrue(player.PlayerVisual.Surface.TryNormalize(player.PlayerVisual.PhoneScreenBounds.center,out var normalized));
        Assert.AreEqual(.5f,normalized.x,.001f); Assert.AreEqual(.5f,normalized.y,.001f);
        Assert.IsFalse(player.PlayerVisual.Surface.TryNormalize(player.PlayerVisual.PhoneScreenBounds.max+Vector3.one,out _));
    }
    [UnityTest] public IEnumerator InterruptedShadowDefenceKeepsEarnedHoldAndRemainingTime()
    {
        yield return StartNight("Night3Scene");
        var night=NightController.Instance; var threat=ThreatDirector.Instance; var player=PlayerScript.Instance;
        var flags=BindingFlags.Instance|BindingFlags.NonPublic;
        typeof(ThreatDirector).GetField("leadInSeconds",flags).SetValue(threat,.01f);
        typeof(ThreatDirector).GetField("shadowHoldSeconds",flags).SetValue(threat,.6f);
        typeof(ThreatDirector).GetField("shadowDefenceSeconds",flags).SetValue(threat,2f);
        player.PutPhoneAway(); player.SetEyesOpenValue(1); player.SetFlashlightHeld(true);
        typeof(ThreatDirector).GetMethod("StartEncounter",flags).Invoke(threat,new object[]{ThreatKind.Shadow});
        yield return new WaitForSeconds(.2f);
        float earned=threat.FlashlightProgress; Assert.Greater(earned,0);
        night.SetPaused(true); player.SetFlashlightHeld(false);
        yield return new WaitForSecondsRealtime(.2f);
        Assert.AreEqual(earned,threat.FlashlightProgress,.001f);
        night.SetPaused(false); yield return null;
        player.SetFlashlightHeld(true); player.SetEyesOpenValue(1);
        while(night.Phase==NightPhase.Preparation) yield return null;
        Assert.AreEqual(NightPhase.Defence,night.Phase);
        Assert.GreaterOrEqual(threat.FlashlightProgress,earned);
        yield return new WaitForSeconds(.55f);
        Assert.IsFalse(night.IsTerminal); Assert.AreEqual(1,threat.ShadowDefences);
    }
    [UnityTest] public IEnumerator CompletedSafetyBoundaryDoesNotAdvanceWhilePaused()
    {
        yield return StartNight("Night2Scene");
        var night=NightController.Instance; night.SetPhase(NightPhase.Recheck); night.SetPaused(true);
        var flags=BindingFlags.Instance|BindingFlags.NonPublic;
        var safety=(IEnumerator)typeof(ThreatDirector).GetMethod("SafetyPhase",flags).Invoke(ThreatDirector.Instance,new object[]{0f});
        Assert.IsTrue(safety.MoveNext(),"Even a completed timing boundary stays frozen while paused.");
        night.SetPaused(false); Assert.IsTrue(safety.MoveNext(),"Preparation also freezes encounter completion.");
        while(night.Phase==NightPhase.Preparation) yield return null;
        Assert.IsFalse(safety.MoveNext());
    }
}
