using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Sizes a framed illustration from the width it actually receives, so the picture stays inside
/// its paper window at every card width instead of being stretched into a letterbox.
/// </summary>
[DefaultExecutionOrder(40)]
public sealed class UiAspectHeight : MonoBehaviour
{
    [Min(.2f)] public float aspect = 1f;
    public float minimum = 120f;
    public float maximum = 300f;
    private int revision = -1;
    private float width = -1;

    private void OnEnable() { revision = -1; }

    private void LateUpdate()
    {
        var rect = (RectTransform)transform;
        float available = rect.rect.width;
        if (revision == UiRoot.Revision && Mathf.Approximately(width, available)) return;
        revision = UiRoot.Revision; width = available;
        // A stacked parent squeezes a child that asks for more than the column can give; the picture
        // then has to ask for the square that fits instead of the square of the row width.
        float budget = float.MaxValue;
        if (rect.parent is RectTransform parent)
        {
            budget = parent.rect.height;
            var group = parent.GetComponent<LayoutGroup>();
            float padding = group is HorizontalOrVerticalLayoutGroup stack ? stack.padding.vertical : 0;
            float spacing = group is HorizontalOrVerticalLayoutGroup spaced ? spaced.spacing : 0;
            float siblings = 0;
            foreach (Transform child in parent)
            {
                if (child == transform) continue;
                siblings += spacing + Mathf.Max(0, LayoutUtility.GetPreferredHeight(child as RectTransform));
            }
            budget = parent.rect.height - padding - siblings;
        }
        float height = Mathf.Clamp(Mathf.Min(available * aspect, budget), minimum, maximum);
        var element = GetComponent<LayoutElement>() ?? gameObject.AddComponent<LayoutElement>();
        element.preferredHeight = height;
        element.minHeight = Mathf.Min(minimum, height);
        element.flexibleHeight = 0;
    }
}
