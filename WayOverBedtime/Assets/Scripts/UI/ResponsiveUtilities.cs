using UnityEngine;
using UnityEngine.UI;
public sealed class ResponsiveUtilities : LayoutGroup
{
    private int Columns => UiRoot.TextScale>1.25f || rectTransform.rect.width<620 ? 1 : 2;
    private int revision=-1;
    protected override void OnEnable() { base.OnEnable(); SetDirty(); }
    private void Update() { if(revision!=UiRoot.Revision) { revision=UiRoot.Revision; SetDirty(); } }
    public override void CalculateLayoutInputHorizontal() { base.CalculateLayoutInputHorizontal(); SetLayoutInputForAxis(0,0,1,0); }
    public override void CalculateLayoutInputVertical()
    {
        float total=0;
        for(int i=0;i<rectChildren.Count;i+=Columns)
        { float height=0; for(int j=i;j<Mathf.Min(i+Columns,rectChildren.Count);j++) height=Mathf.Max(height,LayoutUtility.GetPreferredHeight(rectChildren[j])); total+=height+16; }
        SetLayoutInputForAxis(total,total,0,1);
    }
    public override void SetLayoutHorizontal()
    { float width=(rectTransform.rect.width-(Columns-1)*16)/Columns; for(int i=0;i<rectChildren.Count;i++) SetChildAlongAxis(rectChildren[i],0,(i%Columns)*(width+16),width); }
    public override void SetLayoutVertical()
    {
        float y=0;
        for(int i=0;i<rectChildren.Count;i+=Columns)
        { float height=0; for(int j=i;j<Mathf.Min(i+Columns,rectChildren.Count);j++) height=Mathf.Max(height,LayoutUtility.GetPreferredHeight(rectChildren[j]));
            for(int j=i;j<Mathf.Min(i+Columns,rectChildren.Count);j++) SetChildAlongAxis(rectChildren[j],1,y,height); y+=height+16; }
    }
}
