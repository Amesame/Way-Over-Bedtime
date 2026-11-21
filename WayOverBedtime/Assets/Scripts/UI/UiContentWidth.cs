using UnityEngine;
[ExecuteAlways]
public sealed class UiContentWidth : MonoBehaviour
{
    public float maximum=1120;
    private void LateUpdate() => Refresh();
    public void Refresh()
    {
        var rect=(RectTransform)transform;
        var parent=transform.parent as RectTransform;
        if(parent==null) return;
        float width=Mathf.Min(maximum,Mathf.Max(0,parent.rect.width-64));
        rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,width);
    }
}
