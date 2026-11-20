using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(LayoutElement))]
public sealed class UiTouchTarget : MonoBehaviour
{
    public float baseHeight = 80;
    public bool fitStandaloneCaption;
    private Vector2 authoredSize;
    private void Awake() => authoredSize = ((RectTransform)transform).sizeDelta;
    private int revision = -1;
    private float previousWidth,previousHeight;
    private string previousText;
    private void LateUpdate()
    {
        var rect = (RectTransform)transform;
        var text = GetComponentInChildren<TMP_Text>();
        if (revision == UiRoot.Revision && Mathf.Approximately(previousWidth, rect.rect.width) && Mathf.Approximately(previousHeight,rect.rect.height) && previousText == (text != null ? text.text : null)) return;
        var canvas = GetComponentInParent<Canvas>();
        float scale = canvas != null ? canvas.rootCanvas.scaleFactor : 1;
        float minimum = 48 * UiRoot.PixelsPerDp / Mathf.Max(.01f, scale);
        if (fitStandaloneCaption && text != null)
        {
            var caption = text.GetPreferredValues(text.text, 10000, 10000);
            var inset = text.rectTransform.offsetMin - text.rectTransform.offsetMax;
            rect.sizeDelta = Vector2.Max(authoredSize, Vector2.Max(Vector2.one * minimum, caption + inset + new Vector2(12, 0)));
        }
        float textHeight = text != null ? text.GetPreferredValues(text.text, Mathf.Max(40, rect.rect.width - 48), 10000).y + 32 : 0;
        // Grow the hit region without competing with the authored RectTransform.
        var graphic=GetComponent<Graphic>();
        if(graphic!=null)
        {
            float x=Mathf.Max(0,minimum-rect.rect.width)*.5f;
            float y=Mathf.Max(0,minimum-rect.rect.height)*.5f;
            graphic.raycastPadding=new Vector4(-x,-y,-x,-y);
        }
        var layout = GetComponent<LayoutElement>();
        layout.minHeight = Mathf.Max(baseHeight, minimum);
        layout.minWidth = minimum;
        layout.preferredHeight = Mathf.Max(layout.minHeight, textHeight);
        previousWidth = rect.rect.width; previousHeight=rect.rect.height;
        previousText = text != null ? text.text : null;
        revision = UiRoot.Revision;
    }
}
