using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Runtime screen checks; intentionally excludes clipped, growing data lists.</summary>
public static class UiLayoutAudit
{
    static Rect Bounds(RectTransform rect,Transform space)
    {
        var padding=rect.GetComponent<Graphic>()?.raycastPadding ?? Vector4.zero;
        var local=rect.rect;
        var a=space.InverseTransformPoint(rect.TransformPoint(new Vector3(local.xMin+padding.x,local.yMin+padding.y)));
        var b=space.InverseTransformPoint(rect.TransformPoint(new Vector3(local.xMax-padding.z,local.yMax-padding.w)));
        return Rect.MinMaxRect(a.x,a.y,b.x,b.y);
    }
    static string Path(Component component) => component.transform.parent.name+"/"+component.name;
    static Rect Ink(TMP_Text text,Transform space)
    {
        text.ForceMeshUpdate(); var bounds=text.textBounds;
        var min=space.InverseTransformPoint(text.transform.TransformPoint(bounds.min));
        var max=space.InverseTransformPoint(text.transform.TransformPoint(bounds.max));
        return Rect.MinMaxRect(min.x,min.y,max.x,max.y);
    }
    public static string[] Validate()
    {
        Canvas.ForceUpdateCanvases(); var errors=new List<string>();
        foreach(var canvas in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None).Where(x=>x.isRootCanvas && x.renderMode!=RenderMode.WorldSpace))
        {
            var root=canvas.GetComponent<UiRoot>();
            var screen=root != null && root.safeArea != null ? Bounds(root.safeArea,canvas.transform) : ((RectTransform)canvas.transform).rect;
            // An active full-screen page or modal owns interaction. Covered pages are intentional overlays.
            var top=canvas.GetComponentsInChildren<UiPageView>().OrderBy(x=>x.GetComponent<Image>().depth).LastOrDefault();
            var controls=canvas.GetComponentsInChildren<Selectable>().Where(x=>x.gameObject.activeInHierarchy && x.GetComponentInParent<ScrollRect>()==null && (top==null || x.transform.IsChildOf(top.transform))).ToArray();
            foreach(var control in controls)
            {
                var box=Bounds((RectTransform)control.transform,canvas.transform);
                if(UiRoot.EditorDpiOverride>0 && (box.width*canvas.scaleFactor/UiRoot.PixelsPerDp<47.9f || box.height*canvas.scaleFactor/UiRoot.PixelsPerDp<47.9f))
                    errors.Add("Target below 48 dp: "+Path(control));
                if(box.xMin<screen.xMin-2 || box.xMax>screen.xMax+2 || box.yMin<screen.yMin-2 || box.yMax>screen.yMax+2)
                    errors.Add("Outside screen: "+control.name);
            }
            for(int i=0;i<controls.Length;i++) for(int j=i+1;j<controls.Length;j++)
            {
                if(controls[i].transform.IsChildOf(controls[j].transform) || controls[j].transform.IsChildOf(controls[i].transform)) continue;
                var a=Bounds((RectTransform)controls[i].transform,canvas.transform); var b=Bounds((RectTransform)controls[j].transform,canvas.transform);
                float overlapX=Mathf.Min(a.xMax,b.xMax)-Mathf.Max(a.xMin,b.xMin);
                float overlapY=Mathf.Min(a.yMax,b.yMax)-Mathf.Max(a.yMin,b.yMin);
                if(overlapX>3 && overlapY>3) errors.Add("Controls overlap: "+controls[i].name+" / "+controls[j].name);
            }
            var texts=canvas.GetComponentsInChildren<TMP_Text>().Where(x=>x.isActiveAndEnabled && !string.IsNullOrEmpty(x.text) && x.GetComponentInParent<ScrollRect>()==null && (top==null || x.transform.IsChildOf(top.transform))).ToArray();
            foreach(var text in texts)
            {
                if(string.IsNullOrEmpty(text.text) || text.GetComponentInParent<ScrollRect>()!=null) continue;
                var rect=text.rectTransform.rect;
                var ink=Ink(text,canvas.transform);
                if(ink.xMin<screen.xMin-3 || ink.xMax>screen.xMax+3 || ink.yMin<screen.yMin-3 || ink.yMax>screen.yMax+3) errors.Add("Text outside screen: "+Path(text));
                if(text.GetPreferredValues(text.text,rect.width,10000).y>rect.height+4) errors.Add("Text exceeds region: "+text.transform.parent.name+"/"+text.name+" ("+text.rectTransform.rect.height.ToString("0")+" < "+text.GetPreferredValues(text.text,rect.width,10000).y.ToString("0")+")");
            }
            for(int i=0;i<texts.Length;i++) for(int j=i+1;j<texts.Length;j++)
            {
                var a=Ink(texts[i],canvas.transform); var b=Ink(texts[j],canvas.transform);
                if(Mathf.Min(a.xMax,b.xMax)-Mathf.Max(a.xMin,b.xMin)>3 && Mathf.Min(a.yMax,b.yMax)-Mathf.Max(a.yMin,b.yMin)>3)
                    errors.Add("Text overlaps: "+Path(texts[i])+" / "+Path(texts[j]));
            }
        }
        return errors.Distinct().ToArray();
    }
}
