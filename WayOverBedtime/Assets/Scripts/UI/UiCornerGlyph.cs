using TMPro;
using UnityEngine;

/// <summary>
/// A corner control reads as a symbol first. The glyph is centred while its caption is empty and
/// slides aside only when the caption carries real state, so the hit plate never inflates the art.
/// </summary>
[DefaultExecutionOrder(70)]
public sealed class UiCornerGlyph : MonoBehaviour
{
    public RectTransform glyph;
    public TMP_Text caption;
    public float idleSize = 32f;
    public float activeSize = 24f;
    private bool? expanded;

    private void OnEnable() { expanded = null; }

    private void LateUpdate()
    {
        if (glyph == null) return;
        bool active = caption != null && !string.IsNullOrEmpty(caption.text);
        if (expanded == active) return;
        expanded = active;
        var canvas = GetComponentInParent<Canvas>();
        float scale = canvas != null ? canvas.rootCanvas.scaleFactor : 1;
        float dp = UiRoot.PixelsPerDp / Mathf.Max(.01f, scale);
        float size = (active ? activeSize : idleSize) * dp;
        glyph.anchorMin = glyph.anchorMax = new Vector2(active ? 0f : .5f, .5f);
        glyph.pivot = new Vector2(active ? 0f : .5f, .5f);
        glyph.sizeDelta = new Vector2(size, size);
        glyph.anchoredPosition = new Vector2(active ? 10f * dp : 0f, 0f);
    }
}
