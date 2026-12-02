using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Authored alternate geometry for enlarged text. It never changes the requested font scale.</summary>
[DefaultExecutionOrder(50)]
public sealed class UiAdaptivePage : MonoBehaviour
{
    [Serializable] public struct Region { public RectTransform rect; public Vector4 normal, large; public bool movesForKeyboard; public Vector4 keyboard; }
    public Region[] regions = Array.Empty<Region>();
    [Tooltip("Optional reading and navigation positions for a wide page shorter than six and a half touch targets.")]
    public Region[] shortLandscape = Array.Empty<Region>();
    public GameObject keyboardField;
    public GameObject[] hideWithKeyboard = Array.Empty<GameObject>();
    public GameObject[] largeOnly = Array.Empty<GameObject>(), normalOnly = Array.Empty<GameObject>();
    public GridLayoutGroup footer;
    public int footerColumns = 3;
    [Tooltip("Bottom inset of the action band as a fraction of the page; painted sheets use it to clear their bevel.")]
    public float actionsBottomInset;
    public UiContentWidth width;
    public float normalMaximum=1120;
    public bool useTextScaleOnly;
    [Tooltip("Space needed for the authored illustration and text, excluding the navigation target.")]
    public Vector2 illustratedMinimum = new Vector2(790, 370);
    [Tooltip("Labels whose full text must fit in their illustrated layout. Measured at the actual canvas scale.")]
    public TMP_Text[] illustratedLabels = Array.Empty<TMP_Text>();
    [Tooltip("Content stacks that must keep their illustration, copy and action inside the card at their normal geometry.")]
    public RectTransform[] illustratedStacks = Array.Empty<RectTransform>();
    [Header("Preferred-height composition")]
    [Tooltip("Header and footer keep their preferred height; only the body between them reflows.")]
    public RectTransform adaptiveHeader, adaptiveBody, adaptiveActions;
    [Tooltip("Header labels measured at the real width; labels sharing a row cost the tallest one.")]
    public TMP_Text[] headerLabels = Array.Empty<TMP_Text>();
    private string[] measuredCopy;
    private Vector2 measuredArea;
    private Vector2 measuredNormal;
    private int measuredRevision = -1;
    private bool fitsIllustration;
    private bool fitsStacks = true;
    private TMP_Text[] stackLabels;
    private string[] stackCopy;
    private int stackRevision = -1;
    private Vector2 stackArea;
    private Vector2 stackSize;
    private Selectable[] footerControls;
    private int footerRevision = -1;
    private bool? previous;
    private bool keyboardOpen;
    private bool usedShortLandscape;
    private Vector2 normalCell;
    private int normalColumns;
    private readonly List<Vector3> rows = new List<Vector3>();
    private string[] lastHeaderText;
    private bool[] lastHeaderActive;
    private float[] lastHeaderHeights;
    private float[] lastFooterText;
    private string[] lastFooterCopy;
    private bool[] lastFooterActive;
    private int lastComposeRevision = int.MinValue;
    private Vector2 lastComposeArea, lastComposeFrame;
    private bool lastComposeLarge;
    private void Awake() { Normalize(); if(footer!=null) { normalCell=footer.cellSize; normalColumns=footer.constraintCount; } }

    /// <summary>Pages serialized before an array existed carry null; the editor and runtime both read them.</summary>
    public void Normalize()
    {
        regions ??= Array.Empty<Region>();
        shortLandscape ??= Array.Empty<Region>();
        largeOnly ??= Array.Empty<GameObject>();
        normalOnly ??= Array.Empty<GameObject>();
        // A destroyed page leaves its entry behind; Unity throws on the missing element.
        if (largeOnly.Length > 0) largeOnly = System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Where(largeOnly, item => item != null));
        if (normalOnly.Length > 0) normalOnly = System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Where(normalOnly, item => item != null));
        illustratedLabels ??= Array.Empty<TMP_Text>();
        illustratedStacks ??= Array.Empty<RectTransform>();
        headerLabels ??= Array.Empty<TMP_Text>();
        hideWithKeyboard ??= Array.Empty<GameObject>();
    }
    public bool Large
    {
        get
        {
            Normalize();
            if (UiRoot.TextScale > 1.24f) return true;
            if (useTextScaleOnly) return false;
            var canvas = GetComponentInParent<Canvas>();
            float scale = canvas != null ? canvas.rootCanvas.scaleFactor : 1;
            float target = 48 * UiRoot.PixelsPerDp / Mathf.Max(.01f, scale);
            // The screen-space rect includes safe insets. Reserve a physical footer hit band
            // and enough width for side-by-side information before simplifying the page.
            var available = ((RectTransform)transform).rect.size;
            return available.x < illustratedMinimum.x + 2 * target ||
                   available.y < illustratedMinimum.y + target || !FitsIllustratedCopy(available) ||
                   !FitsIllustratedStacks(available);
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
        // The fitted size comes from the authored region, so compare that, not the live rect:
        // a region re-authored while the page is open must re-open the question.
        var normal = IllustratedSize(illustratedLabels[0].rectTransform);
        if (normal != measuredNormal) { measuredNormal = normal; changed = true; }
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

    /// <summary>
    /// A card only counts as wide enough when its illustration, every caption and the action fit
    /// the authored normal geometry. The active compact rects are never used as the measurement.
    /// </summary>
    private bool FitsIllustratedStacks(Vector2 available)
    {
        if (illustratedStacks.Length == 0) return true;
        if (stackLabels == null || stackRevision != UiRoot.Revision)
        {
            var found = new List<TMP_Text>();
            foreach (var stack in illustratedStacks)
                if (stack != null) found.AddRange(stack.GetComponentsInChildren<TMP_Text>(true));
            stackLabels = found.ToArray();
            stackCopy = new string[stackLabels.Length];
            stackRevision = UiRoot.Revision;
        }
        bool changed = stackArea != available;
        // The stack itself reflows as copy grows; its rect is part of the measurement, not just the page.
        if (illustratedStacks.Length > 0 && illustratedStacks[0] != null)
        {
            var current = illustratedStacks[0].rect.size;
            if (current != stackSize) { stackSize = current; changed = true; }
        }
        for (int i = 0; i < stackLabels.Length; i++)
        {
            string copy = stackLabels[i].text;
            if (copy == stackCopy[i]) continue;
            stackCopy[i] = copy;
            changed = true;
        }
        if (!changed) return fitsStacks;
        stackArea = available;
        fitsStacks = true;
        foreach (var stack in illustratedStacks)
        {
            if (stack == null) continue;
            var size = IllustratedSize(stack);
            var group = stack.GetComponent<VerticalLayoutGroup>();
            float inner = size.x - (group != null ? group.padding.left + group.padding.right : 0);
            float needed = group != null ? group.padding.top + group.padding.bottom : 0;
            int count = 0;
            foreach (Transform child in stack)
            {
                if (!child.gameObject.activeSelf) continue;
                if (count++ > 0) needed += group != null ? group.spacing : 0;
                if (child.TryGetComponent<TMP_Text>(out var text))
                {
                    if (text.GetComponent<UiText>() is UiText style) style.Refresh();
                    float textWidth = Mathf.Max(1, inner - text.margin.x - text.margin.z);
                    needed += text.GetPreferredValues(text.text, textWidth, 10000).y + text.margin.y + text.margin.w;
                    continue;
                }
                var element = child.GetComponent<LayoutElement>();
                needed += element != null
                    ? Mathf.Max(element.minHeight, element.preferredHeight >= 0 ? element.preferredHeight : element.minHeight)
                    : ((RectTransform)child).rect.height;
            }
            if (size.x <= 0 || needed > size.y + 1) { fitsStacks = false; break; }
        }
        return fitsStacks;
    }

    // Evaluate authored anchors even while the alternate reader is visible.
    private Vector2 IllustratedSize(RectTransform rect)
    {
        if (rect == transform) return measuredArea != Vector2.zero ? measuredArea : ((RectTransform)transform).rect.size;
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
    private void LateUpdate() { Normalize(); Refresh(); }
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
        Compose(large, area, canvas);
    }

    /// <summary>Header and footer keep their preferred height so only the body scrolls.</summary>
    private void Compose(bool large, Vector2 area, Canvas canvas)
    {
        bool authored = adaptiveHeader != null || adaptiveBody != null || adaptiveActions != null;
        if (!authored) return;
        if (adaptiveHeader == null || adaptiveBody == null || adaptiveActions == null)
        {
            if (Application.isPlaying)
                Debug.LogError("UiAdaptivePage on " + name + " needs all of adaptiveHeader, adaptiveBody and adaptiveActions.", this);
            return;
        }
        if (area.x <= 0 || area.y <= 0) return;
        float scale = canvas != null ? canvas.rootCanvas.scaleFactor : 1;
        float dp = UiRoot.PixelsPerDp / Mathf.Max(.01f, scale);
        float inline = 8 * dp, gap = 8 * dp;
        float header = Mathf.Max(headerHeight(area.x, inline), 24 * dp);
        // A footer wraps into rows; every row needs its own 48 dp touch band, or the grown
        // hit regions of neighbouring rows overlap.
        float preferred = footerHeight(area, inline);
        int rows = 1;
        if (footerControls != null && footerControls.Length > 0)
        {
            int active = 0;
            foreach (var control in footerControls)
                if (control != null && control.gameObject.activeInHierarchy) active++;
            int columns = Mathf.Max(1, footer != null ? footer.constraintCount : footerColumns);
            rows = Mathf.Max(1, Mathf.CeilToInt(active / (float)columns));
        }
        float actions = Mathf.Max(preferred, rows * 48 * dp + (rows - 1) * gap + 2 * inline);
        actions = Mathf.Min(actions, area.y * .6f);
        header = Mathf.Min(header, area.y - actions - gap);
        var headerAnchors = (adaptiveHeader.anchorMin, adaptiveHeader.anchorMax);
        var actionsAnchors = (adaptiveActions.anchorMin, adaptiveActions.anchorMax);
        var bodyAnchors = (adaptiveBody.anchorMin, adaptiveBody.anchorMax);
        if (lastComposeRevision == UiRoot.Revision && lastComposeArea == area && lastComposeLarge == large &&
            Mathf.Approximately(lastComposeFrame.x, header) && Mathf.Approximately(lastComposeFrame.y, actions)) return;
        lastComposeRevision = UiRoot.Revision; lastComposeArea = area; lastComposeLarge = large;
        lastComposeFrame = new Vector2(header, actions);
        Place(adaptiveHeader, headerAnchors, 1 - header / area.y, 1);
        float lift = Mathf.Clamp01(actionsBottomInset);
        Place(adaptiveActions, actionsAnchors, lift, lift + actions / area.y);
        Place(adaptiveBody, bodyAnchors, lift + actions / area.y + gap / area.y, 1 - header / area.y - gap / area.y);
        StackLabels();
    }

    /// <summary>Give each header row the height its own copy needs so rows never share a band.</summary>
    private void StackLabels()
    {
        int count = headerLabels.Length;
        if (count == 0 || lastHeaderHeights == null || lastHeaderHeights.Length != count) return;
        float total = 0;
        for (int i = 0; i < count; i++) total += Mathf.Max(lastHeaderHeights[i], 1);
        if (total <= 0) return;
        float consumed = 0;
        for (int i = 0; i < count; i++)
        {
            var rect = headerLabels[i].rectTransform;
            float height = Mathf.Max(lastHeaderHeights[i], 1);
            rect.anchorMin = new Vector2(0, 1 - (consumed + height) / total);
            rect.anchorMax = new Vector2(1, 1 - consumed / total);
            rect.offsetMin = new Vector2(4, 0); rect.offsetMax = new Vector2(-4, 0);
            consumed += height;
        }
    }

    private static void Place(RectTransform rect, (Vector2 min, Vector2 max) anchors, float bottom, float top)
    {
        rect.anchorMin = new Vector2(anchors.min.x, bottom);
        rect.anchorMax = new Vector2(anchors.max.x, top);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private float headerHeight(float width, float inline)
    {
        int count = headerLabels.Length;
        if (lastHeaderText == null || lastHeaderText.Length != count)
        {
            lastHeaderText = new string[count]; lastHeaderActive = new bool[count]; lastHeaderHeights = new float[count];
        }
        rows.Clear();
        float outer = 0;
        for (int i = 0; i < count; i++)
        {
            var label = headerLabels[i];
            bool active = label != null && label.isActiveAndEnabled;
            if (label == null) continue;
            string copy = label.text;
            float measured = 0;
            if (active)
            {
                if (lastHeaderText[i] != copy || !lastHeaderActive[i] || lastHeaderHeights[i] <= 0)
                {
                    if (label.GetComponent<UiText>() is UiText style) style.Refresh();
                    float inner = Mathf.Max(1, width - label.margin.x - label.margin.z);
                    measured = label.GetPreferredValues(copy, inner, 10000).y + label.margin.y + label.margin.w;
                }
                else measured = lastHeaderHeights[i];
            }
            lastHeaderText[i] = copy; lastHeaderActive[i] = active; lastHeaderHeights[i] = measured;
            if (!active || measured <= 0) continue;
            // Labels painted on the same band share the row; stacked bands add up.
            var rect = label.rectTransform;
            var min = rect.anchorMin.y; var max = rect.anchorMax.y;
            int row = -1;
            for (int r = 0; r < rows.Count; r++)
                if (Mathf.Min(rows[r].y, max) - Mathf.Max(rows[r].x, min) > (max - min) * .5f) { row = r; break; }
            if (row < 0) rows.Add(new Vector3(min, max, measured));
            else rows[row] = new Vector3(Mathf.Min(rows[row].x, min), Mathf.Max(rows[row].y, max), Mathf.Max(rows[row].z, measured));
        }
        for (int r = 0; r < rows.Count; r++) outer += rows[r].z;
        return rows.Count == 0 ? 0 : outer + 2 * inline;
    }

    private float footerHeight(Vector2 area, float inline)
    {
        if (footerControls == null || footerRevision != UiRoot.Revision)
        {
            footerControls = adaptiveActions.GetComponentsInChildren<Selectable>(true);
            footerRevision = UiRoot.Revision;
        }
        var controls = footerControls;
        if (lastFooterCopy == null || lastFooterCopy.Length != controls.Length)
        {
            lastFooterCopy = new string[controls.Length]; lastFooterActive = new bool[controls.Length]; lastFooterText = new float[controls.Length];
        }
        float tallest = 0;
        for (int i = 0; i < controls.Length; i++)
        {
            var control = controls[i];
            bool active = control != null && control.gameObject.activeInHierarchy;
            var label = control != null ? control.GetComponentInChildren<TMP_Text>(true) : null;
            string copy = label != null ? label.text : null;
            float measured = 0;
            if (active && label != null)
            {
                if (lastFooterCopy[i] != copy || !lastFooterActive[i] || lastFooterText[i] <= 0)
                {
                    if (label.GetComponent<UiText>() is UiText style) style.Refresh();
                    var rect = label.rectTransform;
                    float inner = Mathf.Max(1, rect.rect.width - label.margin.x - label.margin.z);
                    measured = label.GetPreferredValues(copy, inner, 10000).y + label.margin.y + label.margin.w + 8;
                }
                else measured = lastFooterText[i];
            }
            lastFooterCopy[i] = copy; lastFooterActive[i] = active; lastFooterText[i] = measured;
            if (active) tallest = Mathf.Max(tallest, measured);
        }
        return tallest + 2 * inline;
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
