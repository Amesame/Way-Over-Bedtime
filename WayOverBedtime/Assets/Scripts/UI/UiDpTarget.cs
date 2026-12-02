using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Keeps a corner control at a physical size in dp. Canvas units are only dp at the reference
/// density, so the rect is recomputed whenever the density or the canvas scale changes.
/// </summary>
[DefaultExecutionOrder(60)]
public sealed class UiDpTarget : MonoBehaviour
{
    public Vector2 size = new Vector2(64, 48);
    public Vector2 inset = new Vector2(12, 12);
    public bool right, top = true;
    private int revision = -1;

    private void OnEnable() { revision = -1; Apply(); }

    private void LateUpdate()
    {
        if (revision == UiRoot.Revision) return;
        Apply();
    }

    private void Apply()
    {
        revision = UiRoot.Revision;
        var canvas = GetComponentInParent<Canvas>();
        float scale = canvas != null ? canvas.rootCanvas.scaleFactor : 1;
        float dp = UiRoot.PixelsPerDp / Mathf.Max(.01f, scale);
        var rect = (RectTransform)transform;
        rect.anchorMin = rect.anchorMax = new Vector2(right ? 1 : 0, top ? 1 : 0);
        rect.pivot = new Vector2(right ? 1 : 0, top ? 1 : 0);
        rect.sizeDelta = size * dp;
        rect.anchoredPosition = new Vector2((right ? -1 : 1) * inset.x * dp, (top ? -1 : 1) * inset.y * dp);
        // The physical rect already meets the touch minimum, so no artificial hit padding is needed.
        if (TryGetComponent<Graphic>(out var graphic)) graphic.raycastPadding = Vector4.zero;
        if (TryGetComponent<LayoutElement>(out var element)) { element.minHeight = 0; element.minWidth = 0; element.preferredHeight = -1; }
    }
}
