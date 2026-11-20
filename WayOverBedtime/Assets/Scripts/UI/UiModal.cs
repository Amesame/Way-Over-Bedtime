using UnityEngine;

public sealed class UiModal : MonoBehaviour
{
    private void OnEnable()
    {
        if (!Application.isPlaying) return;
        UiInputGate.SetModal(this, true);
        if (!TryGetComponent<PaperPage>(out _)) UiMotion.Reveal(gameObject);
    }

    private void OnDisable() { UiInputGate.SetModal(this, false); }
    private void OnDestroy() { UiInputGate.SetModal(this, false); }
}
