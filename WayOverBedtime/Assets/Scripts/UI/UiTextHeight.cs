using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A layout group shortens a child down to its minimum height when space runs out, which would let
/// wrapped copy overlap its neighbours. The minimum is pinned to the measured line count instead, so
/// the card asks the page for more room and the pager takes over when it cannot fit.
/// </summary>
[DefaultExecutionOrder(55)]
public sealed class UiTextHeight : MonoBehaviour
{
    public float padding;
    [Tooltip("Optional plate that must grow with the copy instead of clipping it.")]
    public RectTransform box;
    public float boxPadding = 8f, boxMinimum;
    private int revision = -1;
    private string copy;
    private float width = -1;

    private void OnEnable() { revision = -1; }

    private void LateUpdate()
    {
        var text = GetComponent<TMP_Text>();
        var rect = (RectTransform)transform;
        if (text == null) return;
        if (revision == UiRoot.Revision && copy == text.text && Mathf.Approximately(width, rect.rect.width)) return;
        revision = UiRoot.Revision; copy = text.text; width = rect.rect.width;
        float inner = Mathf.Max(1, rect.rect.width - text.margin.x - text.margin.z);
        float height = text.GetPreferredValues(text.text, inner, 10000).y + text.margin.y + text.margin.w + padding;
        var element = GetComponent<LayoutElement>() ?? gameObject.AddComponent<LayoutElement>();
        element.minHeight = height; element.preferredHeight = height; element.flexibleHeight = 0;
        if (box == null) return;
        float plate = Mathf.Max(boxMinimum, height + boxPadding);
        var plateElement = box.GetComponent<LayoutElement>() ?? box.gameObject.AddComponent<LayoutElement>();
        plateElement.minHeight = plate; plateElement.preferredHeight = plate; plateElement.flexibleHeight = 0;
    }
}
