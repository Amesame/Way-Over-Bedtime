using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Authored alternate geometry for enlarged text. It never changes the requested font scale.</summary>
[DefaultExecutionOrder(50)]
public sealed class UiAdaptivePage : MonoBehaviour
{
    [Serializable] public struct Region { public RectTransform rect; public Vector4 normal, large; }
    public Region[] regions;
    public GameObject[] largeOnly, normalOnly;
    public GridLayoutGroup footer;
    public UiContentWidth width;
    public float normalMaximum=1120;
    public bool useTextScaleOnly;
    private bool? previous;
    private Vector2 normalCell;
    private int normalColumns;
    private void Awake() { if(footer!=null) { normalCell=footer.cellSize; normalColumns=footer.constraintCount; } }
    public bool Large
    {
        get
        {
            var canvas=GetComponentInParent<Canvas>();
            float scale=canvas!=null ? canvas.rootCanvas.scaleFactor : 1;
            return UiRoot.TextScale>1.24f || (!useTextScaleOnly && 48*UiRoot.PixelsPerDp/Mathf.Max(.01f,scale)>70);
        }
    }
    private void OnEnable() { previous=null; Refresh(); }
    private void LateUpdate() { Refresh(); }
    private void Refresh()
    {
        bool large=Large;
        if(previous!=large)
        {
            previous=large;
            foreach(var item in regions) if(item.rect!=null)
            {
                var box=large ? item.large : item.normal;
                item.rect.anchorMin=new Vector2(box.x,box.y); item.rect.anchorMax=new Vector2(box.x+box.z,box.y+box.w);
                item.rect.offsetMin=item.rect.offsetMax=Vector2.zero;
            }
            foreach(var item in largeOnly) item.SetActive(large);
            foreach(var item in normalOnly) item.SetActive(!large);
            if(!large && footer!=null && normalColumns>0) { footer.cellSize=normalCell; footer.constraintCount=normalColumns; }
            if(width!=null) width.maximum=large ? 1120 : normalMaximum;
        }
        if(footer!=null && large)
        {
            float available=((RectTransform)footer.transform).rect.width;
            footer.cellSize=new Vector2((available-32)/3,84);
            footer.constraintCount=3;
        }
    }
}
