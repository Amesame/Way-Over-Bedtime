using UnityEngine;
public sealed class UiModal : MonoBehaviour
{
    private void OnEnable() { if (Application.isPlaying) { UiInputGate.SetModal(this, true); UiMotion.Reveal(gameObject); } }
    private void OnDisable() { UiInputGate.SetModal(this, false); }
    private void OnDestroy() { UiInputGate.SetModal(this, false); }
}
