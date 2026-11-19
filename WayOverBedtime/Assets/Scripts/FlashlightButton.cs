using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Consumes pointer contacts for the Shadow flashlight hold.</summary>
public sealed class FlashlightButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        if (UiInputGate.AllowsHolds) PlayerScript.Instance?.SetFlashlightHeld(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        PlayerScript.Instance?.SetFlashlightHeld(false);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        PlayerScript.Instance?.SetFlashlightHeld(false);
    }

    private void OnDisable()
    {
        PlayerScript.Instance?.SetFlashlightHeld(false);
    }
}
