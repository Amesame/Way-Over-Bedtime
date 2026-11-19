using UnityEngine;
using WayOverBedtime.Core;

/// <summary>Persistent Night 3 control; never announces Shadow arrival.</summary>
public sealed class ShadowFlashlightHud : MonoBehaviour
{
    [SerializeField] private GameObject flashlightButton;

    private void Update()
    {
        NightController night = NightController.Instance;
        bool show = night != null && night.NightId == 3 && !night.IsTerminal
            && night.Phase != NightPhase.Menu && night.Phase != NightPhase.Paused;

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
