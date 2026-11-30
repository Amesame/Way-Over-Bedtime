using System;
using TMPro;
using UnityEngine;

/// <summary>Use explicit shorter copy when enlarged lettering needs room; never shrink the font.</summary>
[RequireComponent(typeof(TMP_Text))]
public sealed class UiCompactLabel : MonoBehaviour
{
    [Serializable] public struct Pair { public string full, compact; }
    public Pair[] alternatives = Array.Empty<Pair>();
    private TMP_Text label;
    private string full, rendered;
    private int revision = -1;
    private Vector2 measuredSize;
    private float measuredFont;
    private void Awake() { label = GetComponent<TMP_Text>(); }
    private void LateUpdate()
    {
        if (label == null) label = GetComponent<TMP_Text>();
        bool changed = label.text != rendered;
        if (changed) full = label.text;
        if (full == null) full = label.text;
        string copy = full;
        var area = label.rectTransform.rect;
        if (!changed && revision == UiRoot.Revision && measuredSize == area.size && Mathf.Approximately(measuredFont, label.fontSize)) return;
        revision = UiRoot.Revision; measuredSize = area.size; measuredFont = label.fontSize;
        bool tight = UiRoot.TextScale > 1.24f || label.GetPreferredValues(full, 10000, 10000).x > area.width - label.margin.x - label.margin.z;
        if (tight) foreach (var pair in alternatives) if (pair.full == full) { copy = pair.compact; break; }
        if (label.text != copy) label.text = copy;
        rendered = copy;
    }
}
