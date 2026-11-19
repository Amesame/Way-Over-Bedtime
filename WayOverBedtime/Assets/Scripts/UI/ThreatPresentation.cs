using UnityEngine;
using WayOverBedtime.Core;

/// <summary>Only reflects encounter phases already revealed by the simulation.</summary>
public sealed class ThreatPresentation : MonoBehaviour
{
    public SpriteRenderer target;
    public Sprite mother;
    public Sprite father;
    public Sprite fatherDeparture;
    public Sprite fatherRecheck;
    public Sprite shadow;
    public Sprite motherDefeat;
    public Sprite fatherDefeat;
    public Sprite shadowDefeat;
    private void LateUpdate()
    {
        var night = NightController.Instance; var threats = ThreatDirector.Instance;
        if (target == null || night == null || threats == null || night.IsPaused) return;
        var phase = night.Phase;
        bool show = phase == NightPhase.Inspection || phase == NightPhase.FakeDeparture || phase == NightPhase.Recheck || phase == NightPhase.Defence;
        target.enabled = show;
        if (show) target.sprite = threats.ActiveThreat == ThreatKind.Mother ? mother : threats.ActiveThreat == ThreatKind.Shadow ? shadow
            : phase == NightPhase.FakeDeparture ? fatherDeparture : phase == NightPhase.Recheck ? fatherRecheck : father;
    }
    public static void ShowDefeat(GameObject jumpscare, DefeatCause cause)
    {
        var presentation = FindFirstObjectByType<ThreatPresentation>();
        if (presentation == null) return;
        foreach (var renderer in jumpscare.GetComponentsInChildren<SpriteRenderer>(true))
            if (renderer.enabled && renderer.sprite != null) renderer.sprite = cause == DefeatCause.Father ? presentation.fatherDefeat
                : cause == DefeatCause.Shadow ? presentation.shadowDefeat : presentation.motherDefeat;
    }
}
