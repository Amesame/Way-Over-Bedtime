using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Authored alternate geometry for enlarged text. It never changes the requested font scale.</summary>
[DefaultExecutionOrder(50)]
public sealed class UiAdaptivePage : MonoBehaviour
{
    [Serializable] public struct Region { public RectTransform rect; public Vector4 normal, large; public bool movesForKeyboard; public Vector4 keyboard; }
    public Region[] regions;
    [Tooltip("Optional reading and navigation positions for a wide page shorter than six and a half touch targets.")]
    public Region[] shortLandscape = Array.Empty<Region>();
    public GameObject keyboardField;
    public GameObject[] hideWithKeyboard = Array.Empty<GameObject>();
    public GameObject[] largeOnly, normalOnly;
    public GridLayoutGroup footer;
    public int footerColumns = 3;
    public UiContentWidth width;
    public float normalMaximum=1120;
    public bool useTextScaleOnly;
    [Tooltip("Space needed for the authored illustration and text, excluding the navigation target.")]
    public Vector2 illustratedMinimum = new Vector2(790, 370);
    [Tooltip("Labels whose full text must fit in their illustrated layout. Measured at the actual canvas scale.")]
    public TMP_Text[] illustratedLabels = Array.Empty<TMP_Text>();
    private string[] measuredCopy;
    private Vector2 measuredArea;
    private int measuredRevision = -1;
    private bool fitsIllustration;
    private bool? previous;
    private bool keyboardOpen;
    private bool usedShortLandscape;
    private Vector2 normalCell;
    private int normalColumns;
    private void Awake() { if(footer!=null) { normalCell=footer.cellSize; normalColumns=footer.constraintCount; } }
    public bool Large
    {
        get
        {
            if (UiRoot.TextScale > 1.24f) return true;
            if (useTextScaleOnly) return false;
            var canvas = GetComponentInParent<Canvas>();
            float scale = canvas != null ? canvas.rootCanvas.scaleFactor : 1;
            float target = 48 * UiRoot.PixelsPerDp / Mathf.Max(.01f, scale);
            // The screen-space rect includes safe insets. Reserve a physical footer hit band
            // and enough width for side-by-side information before simplifying the page.
            var available = ((RectTransform)transform).rect.size;
            return available.x < illustratedMinimum.x + 2 * target ||
                   available.y < illustratedMinimum.y + target || !FitsIllustratedCopy(available);
        }
    }
    private bool FitsIllustratedCopy(Vector2 available)
    {
        if (illustratedLabels.Length == 0) return true;
        if (measuredCopy == null) measuredCopy = new string[illustratedLabels.Length];
        bool changed = measuredRevision != UiRoot.Revision || available != measuredArea;
        for (int i = 0; i < illustratedLabels.Length; i++)
        {
            string copy = illustratedLabels[i].text;
            if (copy == measuredCopy[i]) continue;
            measuredCopy[i] = copy;
            changed = true;
        }
        if (!changed) return fitsIllustration;
        measuredArea = available;
        measuredRevision = UiRoot.Revision;
        fitsIllustration = true;
        foreach (var label in illustratedLabels)
        {
            if (label.GetComponent<UiText>() is UiText style) style.Refresh();
            var area = IllustratedSize(label.rectTransform);
            float inner = area.x - label.margin.x - label.margin.z;
            float height = area.y - label.margin.y - label.margin.w;
            if (inner > 0 && label.GetPreferredValues(label.text, inner, 10000).y <= height + 1) continue;
            fitsIllustration = false;
            break;
        }
        return fitsIllustration;
    }

    // Evaluate authored anchors even while the alternate reader is visible.
    private Vector2 IllustratedSize(RectTransform rect)
    {
        if (rect == transform) return measuredArea;
        var parent = IllustratedSize((RectTransform)rect.parent);
        var span = rect.anchorMax - rect.anchorMin;
        var offsets = rect.sizeDelta;
        for (int i = regions.Length - 1; i >= 0; i--)
        {
            var region = regions[i];
            if (region.rect != rect) continue;
            span = new Vector2(region.normal.z, region.normal.w);
            offsets = Vector2.zero;
            break;
        }
        var size = Vector2.Scale(span, parent) + offsets;
        if (width != null && width.transform == rect)
            size.x = Mathf.Min(normalMaximum, Mathf.Max(0, parent.x - 64));
        return size;
    }

    private void OnEnable() { previous=null; Refresh(); }
    private void LateUpdate() { Refresh(); }
    private void Refresh()
    {
        bool large=Large;
        bool typing = keyboardField != null && keyboardField.activeInHierarchy && UiRoot.KeyboardHeight > 0;
        var area = ((RectTransform)transform).rect.size;
        var canvas = GetComponentInParent<Canvas>();
        bool useShortLandscape = shortLandscape.Length > 0 && !typing && canvas != null && area.x > 1.55f * area.y &&
            area.y * canvas.rootCanvas.scaleFactor < 6.5f * 48 * UiRoot.PixelsPerDp;
        if(previous!=large || keyboardOpen!=typing || usedShortLandscape!=useShortLandscape)
        {
            previous=large;
            keyboardOpen=typing;
            usedShortLandscape=useShortLandscape;
            ApplyRegions(regions,large,typing);
            if (useShortLandscape) ApplyRegions(shortLandscape,large,false);
            foreach(var item in largeOnly) item.SetActive(large);
            foreach(var item in normalOnly) item.SetActive(!large);
            foreach(var item in hideWithKeyboard) item.SetActive(!typing);
            if(!large && footer!=null && normalColumns>0) { footer.cellSize=normalCell; footer.constraintCount=normalColumns; }
            if (width != null)
            {
                width.maximum = large ? (useShortLandscape ? float.MaxValue : 1120) : normalMaximum;
                // Applying centered anchors above clears sizeDelta. Resolve the frame's width
                // in this pass so its buttons are hittable immediately on return from Help.
                width.Refresh();
            }
        }
        if(footer!=null && large)
        {
            float available=((RectTransform)footer.transform).rect.width;
            float height=Mathf.Max(84,48*UiRoot.PixelsPerDp/canvas.rootCanvas.scaleFactor);
            footer.cellSize=new Vector2((available-(footerColumns-1)*16)/footerColumns,height);
            footer.constraintCount=footerColumns;
        }
    }

    private static void ApplyRegions(Region[] layout, bool large, bool typing)
    {
        foreach (var item in layout)
        {
            if (item.rect == null) continue;
            var box = typing && item.movesForKeyboard ? item.keyboard : large ? item.large : item.normal;
            item.rect.anchorMin = new Vector2(box.x,box.y);
            item.rect.anchorMax = new Vector2(box.x+box.z,box.y+box.w);
            item.rect.offsetMin = item.rect.offsetMax = Vector2.zero;
        }
    }
}
