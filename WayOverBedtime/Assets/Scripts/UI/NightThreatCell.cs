using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One threat row: portrait on the left, name above its single response on the right. Three rows fit
/// the briefing column at the fixed target, and each character keeps its own face and instruction.
/// </summary>
[DefaultExecutionOrder(56)]
public sealed class NightThreatCell : MonoBehaviour
{
    public Image pose;
    public TMP_Text name;
    public TMP_Text action;
    [Min(32f)] public float poseSize = 64f;
    [Min(0f)] public float gap = 2f;

    private int revision = -1;
    private string copy;
    private float width = -1;
    private float font = -1;

    private void OnEnable() { revision = -1; }

    private void LateUpdate()
    {
        if (name == null || action == null) return;
        var rect = (RectTransform)transform;
        float textWidth = Mathf.Max(1, rect.rect.width - poseSize - 12);
        // UiText may refresh the font a frame after this runs; the size is part of the measurement key.
        if (revision == UiRoot.Revision && copy == action.text && Mathf.Approximately(width, textWidth)
            && Mathf.Approximately(font, action.fontSize)) return;
        revision = UiRoot.Revision; copy = action.text; width = textWidth; font = action.fontSize;
        // UiText may set the font after the first layout pass; measure at the settled style.
        if (name.TryGetComponent<UiText>(out var nameStyle)) nameStyle.Refresh();
        if (action.TryGetComponent<UiText>(out var actionStyle)) actionStyle.Refresh();
        float nameHeight = name.GetPreferredValues(name.text, textWidth, 10000).y + name.margin.y + name.margin.w;
        float actionHeight = action.GetPreferredValues(action.text, textWidth, 10000).y + action.margin.y + action.margin.w;
        float height = Mathf.Max(poseSize, nameHeight + gap + actionHeight);
        var element = GetComponent<LayoutElement>() ?? gameObject.AddComponent<LayoutElement>();
        element.minHeight = height; element.preferredHeight = height; element.flexibleHeight = 0;

        if (pose != null)
        {
            var portrait = pose.rectTransform.parent as RectTransform;
            if (portrait != null)
            {
                portrait.anchorMin = portrait.anchorMax = new Vector2(0, 1);
                portrait.pivot = new Vector2(0, 1);
                portrait.sizeDelta = new Vector2(poseSize, poseSize);
                portrait.anchoredPosition = Vector2.zero;
            }
        }
        name.rectTransform.anchorMin = new Vector2(0, 1);
        name.rectTransform.anchorMax = new Vector2(1, 1);
        name.rectTransform.pivot = new Vector2(0, 1);
        name.rectTransform.offsetMin = new Vector2(poseSize + 12, -(nameHeight));
        name.rectTransform.offsetMax = Vector2.zero;
        action.rectTransform.anchorMin = new Vector2(0, 1);
        action.rectTransform.anchorMax = new Vector2(1, 1);
        action.rectTransform.pivot = new Vector2(0, 1);
        action.rectTransform.offsetMin = new Vector2(poseSize + 12, -(nameHeight + gap + actionHeight));
        action.rectTransform.offsetMax = new Vector2(0, -(nameHeight + gap));
    }
}
