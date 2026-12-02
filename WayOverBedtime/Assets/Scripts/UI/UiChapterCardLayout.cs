using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A chapter card is a picture with its copy beneath it when three cards share a row, and a picture
/// with its copy beside it when one card fills the page. Anchors are set here instead of by a layout
/// group so the picture keeps a square window in both modes.
/// </summary>
[DefaultExecutionOrder(45)]
public sealed class UiChapterCardLayout : MonoBehaviour
{
    public RectTransform slot;
    public RectTransform details;
    public VerticalLayoutGroup stack;
    [Min(1f)] public float gap = 8f;

    private Vector2 appliedSize;
    private float appliedCopy = -1;
    private bool appliedWide;

    private void OnEnable() { appliedCopy = -1; }

    private void LateUpdate()
    {
        if (slot == null || details == null || stack == null) return;
        var rect = (RectTransform)transform;
        // Copy heights settle after this component (UiTextHeight pins them), so the measurement is
        // read every frame and the anchors are only rewritten when the target actually changes.
        float copy = stack.padding.top + stack.padding.bottom;
        int items = 0;
        foreach (Transform child in details)
        {
            if (!child.gameObject.activeSelf) continue;
            if (items++ > 0) copy += stack.spacing;
            copy += Mathf.Max(0, LayoutUtility.GetPreferredHeight(child as RectTransform));
        }
        bool wide = rect.rect.width > rect.rect.height * 1.35f;
        float height = Mathf.Max(1f, rect.rect.height);
        float fraction = wide ? 0f : Mathf.Clamp(copy / height, .18f, .62f);
        if (wide == appliedWide && Mathf.Approximately(copy, appliedCopy) && appliedSize == rect.rect.size) return;
        appliedWide = wide; appliedCopy = copy; appliedSize = rect.rect.size;

        if (wide)
        {
            // Two columns: the picture takes the height it needs on the left.
            Anchor(slot, 0f, .04f, .42f, .92f);
            Anchor(details, .46f, .04f, .54f, .92f);
            return;
        }
        float detailsHeight = fraction;
        Anchor(details, 0f, 0f, 1f, detailsHeight);
        float slotBottom = detailsHeight + gap / height;
        Anchor(slot, 0f, slotBottom, 1f, Mathf.Max(.1f, 1f - slotBottom));
    }

    private static void Anchor(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchorMin = new Vector2(x, y);
        rect.anchorMax = new Vector2(x + width, y + height);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }
}
