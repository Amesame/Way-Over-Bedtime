using TMPro;
using UnityEngine;
using UnityEngine.UI;
public sealed class UiKeyboardFocus : MonoBehaviour
{
    public RectTransform formEnd;
    private float previousHeight;
    private readonly Vector3[] corners=new Vector3[4];
    private void LateUpdate()
    {
        float height=TouchScreenKeyboard.visible ? TouchScreenKeyboard.area.height : 0;
        if(height>0 && height!=previousHeight && GetComponent<TMP_InputField>().isFocused)
        {
            Canvas.ForceUpdateCanvases();
            var scroll=GetComponentInParent<ScrollRect>();
            if(scroll!=null)
            {
                var end=formEnd!=null ? formEnd : (RectTransform)transform;
                end.GetWorldCorners(corners);
                float bottom=scroll.viewport.InverseTransformPoint(corners[0]).y;
                float delta=scroll.viewport.rect.yMin-bottom;
                if(delta>0) scroll.content.anchoredPosition+=Vector2.up*delta;
            }
        }
        previousHeight=height;
    }
}
