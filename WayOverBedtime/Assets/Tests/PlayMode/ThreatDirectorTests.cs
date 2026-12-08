using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WayOverBedtime.Core;

public class ThreatDirectorTests
{
    [UnityTest]
    public IEnumerator FatherEncounterIncludesFakeDepartureAndRecheck()
    {
        SceneManager.LoadScene("Night2Scene");
        yield return null;
        yield return null;
        Object.FindFirstObjectByType<NightBriefingPresenter>().CloseHelp();
        var guidance = Object.FindFirstObjectByType<NightBriefingPresenter>();
        guidance.briefing.primary.onClick.Invoke();
        while (NightController.Instance.Phase == WayOverBedtime.Core.NightPhase.Preparation) yield return null;

        NightController night = NightController.Instance;
        ThreatDirector threat = ThreatDirector.Instance;
        PlayerScript player = PlayerScript.Instance;
        Assert.IsNotNull(night);
        Assert.IsNotNull(threat);
        Assert.IsNotNull(player);

        player.SetEyesOpenValue(0f);
        player.PutPhoneAway();
        SetField(threat, "leadInSeconds", 0.01f);
        SetField(threat, "checkDelaySeconds", 0.05f);
        SetField(threat, "inspectionSeconds", 0.05f);
        SetField(threat, "fakeDepartureSeconds", 0.05f);
        SetField(threat, "recheckSeconds", 0.05f);

        StartEncounter(threat, ThreatKind.Father);

        HashSet<NightPhase> seen = new HashSet<NightPhase>();
        float deadline = Time.realtimeSinceStartup + 2f;
        while (Time.realtimeSinceStartup < deadline)
        {
            seen.Add(night.Phase);
            if (night.Phase == NightPhase.FakeDeparture || night.Phase == NightPhase.Recheck)
                Assert.AreSame(AudioManagerScript.Instance.fatherMusic, AudioManagerScript.Instance.EnemySource.clip);
            if (!threat.IsEncounterActive && seen.Contains(NightPhase.Recheck))
            {
                break;
            }

            yield return null;
        }

        Assert.Contains(NightPhase.Inspection, new List<NightPhase>(seen));
        Assert.Contains(NightPhase.FakeDeparture, new List<NightPhase>(seen));
        Assert.Contains(NightPhase.Recheck, new List<NightPhase>(seen));
        Assert.IsFalse(night.IsTerminal);
        Assert.AreEqual(NightPhase.Playing, night.Phase);
    }

    [UnityTest]
    public IEnumerator ShadowHoldWithFlashlightSurvivesDefence()
    {
        SceneManager.LoadScene("Night3Scene");
        yield return null;
        yield return null;
        Object.FindFirstObjectByType<NightBriefingPresenter>().CloseHelp();
        var guidance = Object.FindFirstObjectByType<NightBriefingPresenter>();
        guidance.briefing.primary.onClick.Invoke();
        while (NightController.Instance.Phase == WayOverBedtime.Core.NightPhase.Preparation) yield return null;

        NightController night = NightController.Instance;
        ThreatDirector threat = ThreatDirector.Instance;
        PlayerScript player = PlayerScript.Instance;
        Assert.IsNotNull(night);
        Assert.IsNotNull(threat);
        Assert.IsNotNull(player);

        player.PutPhoneAway();
        player.SetEyesOpenValue(1f);
        player.SetFlashlightHeld(true);
        SetField(threat, "leadInSeconds", 0.01f);
        SetField(threat, "shadowDefenceSeconds", 1f);
        SetField(threat, "shadowHoldSeconds", 0.1f);

        StartEncounter(threat, ThreatKind.Shadow);

        float deadline = Time.realtimeSinceStartup + 3f;
        while (Time.realtimeSinceStartup < deadline && threat.IsEncounterActive)
        {
            yield return null;
        }

        Assert.IsFalse(threat.IsEncounterActive);
        Assert.IsFalse(night.IsTerminal);
        Assert.AreEqual(NightPhase.Playing, night.Phase);
    }

    [UnityTest]
    public IEnumerator MotherEncounter_DoesNotLoopDoorOpenClipOnEnemySource()
    {
        SceneManager.LoadScene("GameScene");
        yield return null;
        yield return null;
        var guidance=Object.FindFirstObjectByType<NightBriefingPresenter>();
        guidance.CloseHelp(); guidance.briefing.primary.onClick.Invoke();
        while(NightController.Instance.Phase==NightPhase.Preparation) yield return null;

        NightController night = NightController.Instance;
        ThreatDirector threat = ThreatDirector.Instance;
        PlayerScript player = PlayerScript.Instance;
        AudioManagerScript audio = AudioManagerScript.Instance;
        Assert.IsNotNull(night);
        Assert.IsNotNull(threat);
        Assert.IsNotNull(player);
        Assert.IsNotNull(audio);
        Assert.IsNotNull(audio.parentCheckClip);
        Assert.IsNotNull(audio.EnemySource);

        player.SetEyesOpenValue(0f);
        player.PutPhoneAway();
        SetField(threat, "leadInSeconds", 0.05f);
        SetField(threat, "checkDelaySeconds", 0.05f);
        SetField(threat, "inspectionSeconds", 0.1f);

        StartEncounter(threat, ThreatKind.Mother);

        bool sawInspection = false;
        float deadline = Time.realtimeSinceStartup + 2f;
        while (Time.realtimeSinceStartup < deadline && threat.IsEncounterActive)
        {
            if (night.Phase == NightPhase.Inspection)
            {
                sawInspection = true;
                Assert.AreSame(
                    audio.MusicFor(ThreatKind.Mother),
                    audio.EnemySource.clip,
                    "Mother motif should play on EnemySource during Inspection.");
                Assert.IsTrue(
                    audio.EnemySource.isPlaying,
                    "EnemySource should be playing the Mother motif during Inspection.");
            }

            Assert.AreNotSame(
                audio.parentCheckClip,
                audio.EnemySource.clip,
                "Door open SFX must be played as a one-shot effect, not looped on EnemySource.");
            yield return null;
        }

        Assert.IsTrue(sawInspection, "Expected Mother encounter to enter Inspection phase.");
        Assert.IsFalse(threat.IsEncounterActive);
        Assert.IsFalse(night.IsTerminal);
        Assert.AreEqual(NightPhase.Playing, night.Phase);
        Assert.AreSame(audio.normalMusic,audio.EnemySource.clip,"The normal motif should return after the encounter.");
    }

    [UnityTest]
    public IEnumerator MotherEncounter_KeepsDoorClosedUntilInspectionAndClosesAfter()
    {
        SceneManager.LoadScene("GameScene");
        yield return null;
        yield return null;
        var guidance=Object.FindFirstObjectByType<NightBriefingPresenter>();
        guidance.CloseHelp(); guidance.briefing.primary.onClick.Invoke();
        while(NightController.Instance.Phase==NightPhase.Preparation) yield return null;

        NightController night = NightController.Instance;
        ThreatDirector threat = ThreatDirector.Instance;
        PlayerScript player = PlayerScript.Instance;
        ParentVisualScript visual = Object.FindFirstObjectByType<ParentVisualScript>();
        Assert.IsNotNull(night);
        Assert.IsNotNull(threat);
        Assert.IsNotNull(player);
        Assert.IsNotNull(visual);

        player.SetEyesOpenValue(0f);
        player.PutPhoneAway();
        SetField(threat, "leadInSeconds", 0.35f);
        SetField(threat, "checkDelaySeconds", 0.15f);
        SetField(threat, "inspectionSeconds", 0.4f);
        SetVisualField(visual, "doorStepDuration", 0.08f);

        Assert.AreEqual(ParentVisualScript.DoorState.Closed, visual.CurrentDoorState);

        StartEncounter(threat, ThreatKind.Mother);

        bool sawAjarDuringLeadIn = false;
        bool sawOpenDuringLeadIn = false;
        bool sawAjarClosing = false;
        bool encounterFinished = false;
        float deadline = Time.realtimeSinceStartup + 3f;
        while (Time.realtimeSinceStartup < deadline)
        {
            if (night.Phase == NightPhase.MusicLeadIn)
                Assert.AreEqual(ParentVisualScript.DoorState.Closed, visual.CurrentDoorState, "Music alone must warn before inspection.");
            if (night.Phase == NightPhase.Inspection)
            {
                sawAjarDuringLeadIn |= visual.CurrentDoorState == ParentVisualScript.DoorState.Ajar;
                sawOpenDuringLeadIn |= visual.CurrentDoorState == ParentVisualScript.DoorState.Open;
            }

            if (!threat.IsEncounterActive)
            {
                encounterFinished = true;
                if (visual.CurrentDoorState == ParentVisualScript.DoorState.Ajar)
                {
                    sawAjarClosing = true;
                }
                else if (visual.CurrentDoorState == ParentVisualScript.DoorState.Closed && sawAjarClosing)
                {
                    break;
                }
            }

            yield return null;
        }

        Assert.IsTrue(sawAjarDuringLeadIn, "Door should swing to Ajar during Inspection.");
        Assert.IsTrue(sawOpenDuringLeadIn, "Door should finish opening to Open during Inspection.");
        Assert.IsTrue(encounterFinished, "Mother encounter should finish cleanly.");
        Assert.IsTrue(sawAjarClosing, "Door should swing through Ajar while closing after encounter.");
        Assert.AreEqual(ParentVisualScript.DoorState.Closed, visual.CurrentDoorState);
        Assert.AreEqual(visual.DoorClosedSprite, visual.DoorRenderer.sprite);
    }

    [UnityTest]
    public IEnumerator MotherEncounter_WaitsCheckDelayBeforeEvaluatingSafety()
    {
        SceneManager.LoadScene("GameScene");
        yield return null;
        yield return null;
        var guidance = Object.FindFirstObjectByType<NightBriefingPresenter>();
        guidance.CloseHelp();
        guidance.briefing.primary.onClick.Invoke();
        while (NightController.Instance.Phase == NightPhase.Preparation) yield return null;

        NightController night = NightController.Instance;
        ThreatDirector threat = ThreatDirector.Instance;
        PlayerScript player = PlayerScript.Instance;
        ParentVisualScript visual = Object.FindFirstObjectByType<ParentVisualScript>();
        Assert.IsNotNull(night);
        Assert.IsNotNull(threat);
        Assert.IsNotNull(player);
        Assert.IsNotNull(visual);

        // Player is actively unsafe when Mother opens the door.
        player.SetEyesOpenValue(1f);
        player.PullPhoneOut();
        SetField(threat, "leadInSeconds", 0.05f);
        SetField(threat, "checkDelaySeconds", 0.35f);
        SetField(threat, "inspectionSeconds", 0.25f);
        SetVisualField(visual, "doorStepDuration", 0.05f);

        StartEncounter(threat, ThreatKind.Mother);

        float deadline = Time.realtimeSinceStartup + 2f;
        while (night.Phase != NightPhase.Inspection && Time.realtimeSinceStartup < deadline)
        {
            yield return null;
        }

        Assert.AreEqual(NightPhase.Inspection, night.Phase);

        // During the check delay, the door opens but the player must not be jumpscared yet.
        yield return new WaitForSeconds(0.15f);
        Assert.IsFalse(night.IsTerminal, "Player should not be jumpscared during the check delay.");
        Assert.AreNotEqual(ParentVisualScript.DoorState.Closed, visual.CurrentDoorState, "Door should be opening during the check delay.");

        // Player reacts and hides before the delay expires.
        player.PutPhoneAway();
        player.SetEyesOpenValue(0f);

        deadline = Time.realtimeSinceStartup + 2f;
        while (threat.IsEncounterActive && Time.realtimeSinceStartup < deadline)
        {
            yield return null;
        }

        Assert.IsFalse(threat.IsEncounterActive);
        Assert.IsFalse(night.IsTerminal, "Player who hid during the check delay should survive.");
        Assert.AreEqual(NightPhase.Playing, night.Phase);
    }

    [UnityTest]
    public IEnumerator MotherEncounter_JumpscaresIfStillUnsafeAfterCheckDelay()
    {
        SceneManager.LoadScene("GameScene");
        yield return null;
        yield return null;
        var guidance = Object.FindFirstObjectByType<NightBriefingPresenter>();
        guidance.CloseHelp();
        guidance.briefing.primary.onClick.Invoke();
        while (NightController.Instance.Phase == NightPhase.Preparation) yield return null;

        NightController night = NightController.Instance;
        ThreatDirector threat = ThreatDirector.Instance;
        PlayerScript player = PlayerScript.Instance;
        Assert.IsNotNull(night);
        Assert.IsNotNull(threat);
        Assert.IsNotNull(player);

        player.SetEyesOpenValue(1f);
        player.PullPhoneOut();
        SetField(threat, "leadInSeconds", 0.05f);
        SetField(threat, "checkDelaySeconds", 0.25f);
        SetField(threat, "inspectionSeconds", 0.25f);

        StartEncounter(threat, ThreatKind.Mother);

        float deadline = Time.realtimeSinceStartup + 2f;
        while (night.Phase != NightPhase.Inspection && Time.realtimeSinceStartup < deadline)
        {
            yield return null;
        }

        Assert.AreEqual(NightPhase.Inspection, night.Phase);

        // Still alive mid-delay.
        yield return new WaitForSeconds(0.1f);
        Assert.IsFalse(night.IsTerminal, "Player should not be jumpscared before the check delay finishes.");

        // Remains unsafe past the delay -> defeated.
        deadline = Time.realtimeSinceStartup + 2f;
        while (!night.IsTerminal && Time.realtimeSinceStartup < deadline)
        {
            yield return null;
        }

        Assert.IsTrue(night.IsTerminal, "Player remaining unsafe after the check delay should be caught.");
        Assert.AreEqual(NightPhase.Defeat, night.Phase);
    }

    [UnityTest]
    public IEnumerator FatherEncounter_PlaysFootstepsBetweenChecksAndAllowsOpeningEyesDuringFakeDeparture()
    {
        SceneManager.LoadScene("Night2Scene");
        yield return null;
        yield return null;
        var guidance = Object.FindFirstObjectByType<NightBriefingPresenter>();
        guidance.CloseHelp();
        guidance.briefing.primary.onClick.Invoke();
        while (NightController.Instance.Phase == NightPhase.Preparation) yield return null;

        NightController night = NightController.Instance;
        ThreatDirector threat = ThreatDirector.Instance;
        PlayerScript player = PlayerScript.Instance;
        AudioManagerScript audio = AudioManagerScript.Instance;
        Assert.IsNotNull(night);
        Assert.IsNotNull(threat);
        Assert.IsNotNull(player);
        Assert.IsNotNull(audio);
        Assert.IsNotNull(audio.parentRunningFootstepsClip);

        bool playedFootstepsDuringFakeDeparture = false;
        void OnSfxPlayed(AudioClip clip)
        {
            if (night.Phase == NightPhase.FakeDeparture && clip == audio.parentRunningFootstepsClip)
            {
                playedFootstepsDuringFakeDeparture = true;
            }
        }

        audio.SfxPlayed += OnSfxPlayed;
        try
        {
            player.SetEyesOpenValue(0f);
            player.PutPhoneAway();
            SetField(threat, "leadInSeconds", 0.02f);
            SetField(threat, "checkDelaySeconds", 0.15f);
            SetField(threat, "inspectionSeconds", 0.1f);
            SetField(threat, "fakeDepartureSeconds", 0.25f);
            SetField(threat, "recheckSeconds", 0.1f);

            StartEncounter(threat, ThreatKind.Father);

            float deadline = Time.realtimeSinceStartup + 3f;
            while (night.Phase != NightPhase.FakeDeparture && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.AreEqual(NightPhase.FakeDeparture, night.Phase);
            Assert.IsTrue(playedFootstepsDuringFakeDeparture, "Expected footsteps SFX to play between Father's fake check and real recheck.");

            // Open eyes in the middle between the two checks.
            player.SetEyesOpenValue(1f);
            yield return new WaitForSeconds(0.15f);
            Assert.IsFalse(night.IsTerminal, "Opening eyes during Father's fake departure must not defeat the player.");

            // Close eyes again before recheck safety evaluation completes.
            while (night.Phase != NightPhase.Recheck && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.AreEqual(NightPhase.Recheck, night.Phase);
            Assert.IsFalse(night.IsTerminal, "Player should have checkDelaySeconds to close eyes when Father rechecks.");
            player.SetEyesOpenValue(0f);

            while (threat.IsEncounterActive && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.IsFalse(threat.IsEncounterActive);
            Assert.IsFalse(night.IsTerminal, "Player who opened eyes during fake departure and closed them for recheck should survive.");
            Assert.AreEqual(NightPhase.Playing, night.Phase);
        }
        finally
        {
            audio.SfxPlayed -= OnSfxPlayed;
        }
    }

    private static void SetVisualField(ParentVisualScript visual, string name, float value)
    {
        FieldInfo field = typeof(ParentVisualScript).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(field, "Missing field " + name);
        field.SetValue(visual, value);
    }

    private static void StartEncounter(ThreatDirector director, ThreatKind kind)
    {
        MethodInfo method = typeof(ThreatDirector).GetMethod("StartEncounter", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(method);
        method.Invoke(director, new object[] { kind });
    }

    private static void SetField(ThreatDirector director, string name, float value)
    {
        FieldInfo field = typeof(ThreatDirector).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(field, "Missing field " + name);
        field.SetValue(director, value);
    }
}
