using UnityEngine;

/// <summary>Action feedback only; does not reveal incoming threats.</summary>
public sealed class BedroomLayers : MonoBehaviour
{
    public SpriteRenderer flashlightBeam;
    private void Update()
    {
        var player = PlayerScript.Instance;
        if (flashlightBeam != null) flashlightBeam.enabled = player != null && player.IsFlashlightHeld
            && !player.IsPhoneOn() && player.GetEyesOpenValue() > .1f;
    }
}
