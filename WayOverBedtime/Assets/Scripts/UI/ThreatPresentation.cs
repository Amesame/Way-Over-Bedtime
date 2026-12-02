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
    public Sprite pandaDefeat;
    public SpriteSequence motherActing = new SpriteSequence(), fatherActing = new SpriteSequence(), shadowActing = new SpriteSequence();
    private float poseTime;
    private NightPhase lastPhase;
    private ParentVisualScript parentVisual;
    private float parentHeight;
    private Vector3 parentScale;
    private bool lastParentWasFather;
    private void Awake()
    {
        parentVisual=FindFirstObjectByType<ParentVisualScript>();
        var renderer=parentVisual!=null ? parentVisual.GetComponent<SpriteRenderer>() : null;
        if(renderer!=null && renderer.sprite!=null)
        {
            // Measure in the room's local space: the shared room cover scales the whole parent group.
            parentHeight=renderer.sprite.bounds.size.y*renderer.transform.localScale.y;
            parentScale=renderer.transform.localScale;
        }
    }
    private void LateUpdate()
    {
        var night=NightController.Instance; var threats=ThreatDirector.Instance;
        if(target==null || night==null || threats==null || night.IsPaused) return;
        if (lastPhase != night.Phase) { poseTime = 0; lastPhase = night.Phase; }
        poseTime += Time.deltaTime;
        bool parentThreat=threats.IsEncounterActive && (threats.ActiveThreat==ThreatKind.Mother || threats.ActiveThreat==ThreatKind.Father);
        if(parentThreat) { lastParentWasFather=threats.ActiveThreat==ThreatKind.Father; if(!lastParentWasFather && parentVisual!=null) parentVisual.transform.localScale=parentScale; }
        // Door animation owns parent visibility and sorting. Use that same renderer for
        // Father artwork rather than drawing a second character over the door.
        if(parentVisual!=null && parentVisual.ParentRenderer!=null && lastParentWasFather
            && parentVisual.CurrentDoorState!=ParentVisualScript.DoorState.Closed)
        {
            var renderer=parentVisual.ParentRenderer;
            renderer.sprite=night.Phase==NightPhase.Recheck ? fatherRecheck
                : night.Phase==NightPhase.FakeDeparture || !threats.IsEncounterActive ? fatherDeparture : father;
            if(renderer.sprite!=null && parentHeight>0) renderer.transform.localScale=Vector3.one*(parentHeight/renderer.sprite.bounds.size.y);
        }
        if (parentVisual != null && parentVisual.ParentRenderer != null && parentThreat && parentVisual.CurrentDoorState != ParentVisualScript.DoorState.Closed)
        {
            var renderer = parentVisual.ParentRenderer;
            Sprite pose;
            if (lastParentWasFather)
                pose = night.Phase == NightPhase.FakeDeparture ? fatherActing.Sample(fatherActing.Duration * .4f, fatherDeparture, false)
                    : night.Phase == NightPhase.Recheck ? fatherActing.Sample(fatherActing.Duration * .8f + poseTime, fatherRecheck, false)
                    : fatherActing.Sample(Mathf.Min(poseTime, .6f), father, false);
            else pose = motherActing.Sample(Mathf.Min(poseTime, .8f), mother, false);
            if (pose != null) renderer.sprite = pose;
        }
        // Shadow has no door animation, and never appears ahead of its revealed defence phase.
        target.enabled=threats.ActiveThreat==ThreatKind.Shadow && night.Phase==NightPhase.Defence;
        if(target.enabled) target.sprite=shadowActing.Sample(Mathf.Min(poseTime, 1f), shadow, false);
    }
    public static void ShowDefeat(GameObject jumpscare, DefeatCause cause)
    {
        if (jumpscare == null) return;
        var presentation = FindFirstObjectByType<ThreatPresentation>();
        if (presentation == null) return;
        Sprite sprite = cause == DefeatCause.Father ? presentation.fatherDefeat
            : cause == DefeatCause.Shadow ? presentation.shadowDefeat
            : cause == DefeatCause.Obstacle ? presentation.pandaDefeat
            : presentation.motherDefeat;
        if (sprite == null) return;

        Transform parent = jumpscare.transform.Find("Parent");
        SpriteRenderer targetRenderer = parent != null ? parent.GetComponent<SpriteRenderer>() : null;
        if (targetRenderer != null)
        {
            targetRenderer.sprite = sprite;
            return;
        }

        foreach (var renderer in jumpscare.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (renderer.enabled && renderer.sprite != null && !renderer.gameObject.name.StartsWith("Background"))
            {
                renderer.sprite = sprite;
                return;
            }
        }
    }
}
