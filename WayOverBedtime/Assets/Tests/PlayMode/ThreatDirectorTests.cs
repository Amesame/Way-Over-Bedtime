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
        SetField(threat, "inspectionSeconds", 0.05f);
        SetField(threat, "fakeDepartureSeconds", 0.05f);
        SetField(threat, "recheckSeconds", 0.05f);

        StartEncounter(threat, ThreatKind.Father);

        HashSet<NightPhase> seen = new HashSet<NightPhase>();
        float deadline = Time.realtimeSinceStartup + 2f;
        while (Time.realtimeSinceStartup < deadline)
        {
            seen.Add(night.Phase);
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
