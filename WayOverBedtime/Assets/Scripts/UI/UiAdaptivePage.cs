using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Authored alternate geometry for enlarged text. It never changes the requested font scale.</summary>
[DefaultExecutionOrder(50)]
public sealed class UiAdaptivePage : MonoBehaviour
{
    [Serializable] public struct Region { public RectTransform rect; public Vector4 normal, large; public bool movesForKeyboard; public Vector4 keyboard; }
    public Region[] regions;
    public GameObject keyboardField;
    public GameObject[] hideWithKeyboard = Array.Empty<GameObject>();
    public GameObject[] largeOnly, normalOnly;
    public GridLayoutGroup footer;
    public UiContentWidth width;
    public float normalMaximum=1120;
    public bool useTextScaleOnly;
    private bool? previous;
    private bool keyboardOpen;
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
        bool typing = keyboardField != null && keyboardField.activeInHierarchy && UiRoot.KeyboardHeight > 0;
        if(previous!=large || keyboardOpen!=typing)
        {
            previous=large;
            keyboardOpen=typing;
            foreach(var item in regions) if(item.rect!=null)
            {
                var box=typing && item.movesForKeyboard ? item.keyboard : large ? item.large : item.normal;
                item.rect.anchorMin=new Vector2(box.x,box.y); item.rect.anchorMax=new Vector2(box.x+box.z,box.y+box.w);
                item.rect.offsetMin=item.rect.offsetMax=Vector2.zero;
            }
            foreach(var item in largeOnly) item.SetActive(large);
            foreach(var item in normalOnly) item.SetActive(!large);
            foreach(var item in hideWithKeyboard) item.SetActive(!typing);
            if(!large && footer!=null && normalColumns>0) { footer.cellSize=normalCell; footer.constraintCount=normalColumns; }
            if(width!=null) width.maximum=large ? 1120 : normalMaximum;
        }
        if(footer!=null && large)
        {
            float available=((RectTransform)footer.transform).rect.width;
            var canvas=footer.GetComponentInParent<Canvas>().rootCanvas;
            float height=Mathf.Max(84,48*UiRoot.PixelsPerDp/canvas.scaleFactor);
            footer.cellSize=new Vector2((available-32)/3,height);
            footer.constraintCount=3;
        }
    }
}
