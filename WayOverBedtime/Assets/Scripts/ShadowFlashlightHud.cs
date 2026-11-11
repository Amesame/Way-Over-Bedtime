using UnityEngine;
using WayOverBedtime.Core;

/// <summary>Shows the flashlight control only while Shadow is approaching or defending.</summary>
public sealed class ShadowFlashlightHud : MonoBehaviour
{
    [SerializeField] private GameObject flashlightButton;

    private void Update()
    {
        NightController night = NightController.Instance;
        ThreatDirector threats = ThreatDirector.Instance;
        bool show = night != null
            && !night.IsTerminal
            && (night.Phase == NightPhase.MusicLeadIn || night.Phase == NightPhase.Defence)
            && threats != null
            && threats.ActiveThreat == ThreatKind.Shadow;

        if (flashlightButton != null && flashlightButton.activeSelf != show)
        {
            flashlightButton.SetActive(show);
        }

        if (!show && PlayerScript.Instance != null)
        {
            PlayerScript.Instance.SetFlashlightHeld(false);
        }
    }
}
