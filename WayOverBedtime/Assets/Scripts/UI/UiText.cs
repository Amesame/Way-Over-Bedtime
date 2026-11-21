using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public sealed class UiText : MonoBehaviour
{
    public float baseSize = 28;
    [Min(0)] public float enlargedBaseSize;
    public bool menuText = true;
    private int revision = -1;
    private TMP_Text label;
    private void OnEnable() { revision = -1; Refresh(); }
    private void Update() { if (revision != UiRoot.Revision) Refresh(); }
    internal void Refresh()
    {
        label = GetComponent<TMP_Text>();
        var canvas = GetComponentInParent<Canvas>();
        float scale = canvas != null ? canvas.rootCanvas.scaleFactor : 1;
        label.enableAutoSizing = false;
        float size = enlargedBaseSize > 0 && UiRoot.TextScale > 1.24f ? enlargedBaseSize : baseSize;
        label.fontSize = Mathf.Max(size, 16 * UiRoot.PixelsPerDp / Mathf.Max(.01f, scale)) * (menuText ? UiRoot.TextScale : 1);
        revision = UiRoot.Revision;
    }
}
