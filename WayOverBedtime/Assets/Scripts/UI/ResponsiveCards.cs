using UnityEngine;
using UnityEngine.UI;

/// <summary>Three chapters reflow vertically at narrow widths or enlarged text.</summary>
public class ResponsiveCards : LayoutGroup
{
    public int columnCount = 3;
    private bool Columns => rectTransform.rect.width >= 1000 && UiRoot.TextScale <= 1.25f;
    private int revision = -1;
    protected override void OnEnable() { base.OnEnable(); SetDirty(); }
    private void Update() { if (revision != UiRoot.Revision) { revision = UiRoot.Revision; SetDirty(); } }
    public override void CalculateLayoutInputHorizontal()
    { base.CalculateLayoutInputHorizontal(); SetLayoutInputForAxis(0,0,1,0); }
    public override void CalculateLayoutInputVertical()
    {
        float height = 0;
        foreach (var child in rectChildren)
            height = Columns ? Mathf.Max(height,LayoutUtility.GetPreferredHeight(child)) : height + LayoutUtility.GetPreferredHeight(child) + 24;
        SetLayoutInputForAxis(height,height,0,1);
    }
    public override void SetLayoutHorizontal()
    {
        float width = Columns ? (rectTransform.rect.width-24*(columnCount-1))/columnCount : rectTransform.rect.width;
        for (int i=0;i<rectChildren.Count;i++) SetChildAlongAxis(rectChildren[i],0,Columns ? i*(width+24) : 0,width);
    }
    public override void SetLayoutVertical()
    {
        float offset = 0;
        foreach (var child in rectChildren)
        {
            float height = Columns ? rectTransform.rect.height : LayoutUtility.GetPreferredHeight(child);
            SetChildAlongAxis(child,1,Columns ? 0 : offset,height); offset += height+24;
        }
    }
}
