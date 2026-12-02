using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Runtime screen checks for containment, hit targets and registration.</summary>
public static class UiLayoutAudit
{
    static Rect Bounds(RectTransform rect,Transform space,bool includePadding=true)
    {
        var padding=includePadding ? rect.GetComponent<Graphic>()?.raycastPadding ?? Vector4.zero : Vector4.zero;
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
    static bool Visible(Graphic graphic)
    {
        if (graphic == null || !graphic.isActiveAndEnabled || graphic.color.a <= .01f) return false;
        foreach (var group in graphic.GetComponentsInParent<CanvasGroup>(true))
            if (group.alpha <= .01f) return false;
        return true;
    }
    static bool Visible(Component component)
    {
        if (component == null || !component.gameObject.activeInHierarchy) return false;
        foreach (var group in component.GetComponentsInParent<CanvasGroup>(true))
            if (!group.enabled || group.alpha <= .01f) return false;
        return true;
    }
    public static string[] Validate()
    {
        Canvas.ForceUpdateCanvases(); var errors=new List<string>();
        foreach(var canvas in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None).Where(x=>x.isRootCanvas && x.renderMode!=RenderMode.WorldSpace))
        {
            var root=canvas.GetComponent<UiRoot>();
            var frame=((RectTransform)canvas.transform).rect;
            var screen=root != null && root.safeArea != null ? Bounds(root.safeArea,canvas.transform) : frame;
            // An active full-screen page or modal owns interaction. Covered pages are intentional overlays.
            var top=canvas.GetComponentsInChildren<UiPageView>().Where(Visible).OrderBy(x=>x.GetComponent<Image>()!=null ? x.GetComponent<Image>().depth : 0).LastOrDefault();
            var controls=canvas.GetComponentsInChildren<Selectable>()
                .Where(x=>Visible(x) && x.GetComponentInParent<ScrollRect>()==null && (top==null || x.transform.IsChildOf(top.transform))).ToArray();
            // A transparent sheet is a hit area, not something an illustration can cover.
            bool Painted(Selectable control)
            {
                var graphic = control.targetGraphic;
                return graphic == null || graphic.color.a > .05f;
            }
            foreach(var control in controls)
            {
                var box=Bounds((RectTransform)control.transform,canvas.transform);
                if(UiRoot.EditorDpiOverride>0 && (box.width*canvas.scaleFactor/UiRoot.PixelsPerDp<47.9f || box.height*canvas.scaleFactor/UiRoot.PixelsPerDp<47.9f))
                    errors.Add("Target below 48 dp: "+Path(control));
                // The invisible hit padding may reach past the frame; the painted control must not.
                var painted=Bounds((RectTransform)control.transform,canvas.transform,false);
                if(painted.xMin<screen.xMin-2 || painted.xMax>screen.xMax+2 || painted.yMin<screen.yMin-2 || painted.yMax>screen.yMax+2)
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
            // Fixed copy must stay inside its own frame; copy in a reading list only has to stay inside
            // the visible viewport horizontally, because the rest is reached by scrolling.
            var texts=canvas.GetComponentsInChildren<TMP_Text>().Where(x=>Visible(x) && !string.IsNullOrEmpty(x.text) && (top==null || x.transform.IsChildOf(top.transform))).ToArray();
            var fixedTexts=new List<TMP_Text>(); var scrolled=new List<TMP_Text>();
            foreach(var text in texts)
            {
                var scroll=text.GetComponentInParent<ScrollRect>();
                if(scroll!=null) { scrolled.Add(text); continue; }
                fixedTexts.Add(text);
                var rect=text.rectTransform.rect;
                var ink=Ink(text,canvas.transform);
                if(ink.xMin<screen.xMin-3 || ink.xMax>screen.xMax+3 || ink.yMin<screen.yMin-3 || ink.yMax>screen.yMax+3) errors.Add("Text outside screen: "+Path(text));
                if(text.GetPreferredValues(text.text,rect.width,10000).y>rect.height+4) errors.Add("Text exceeds region: "+text.transform.parent.name+"/"+text.name+" ("+text.rectTransform.rect.height.ToString("0")+" < "+text.GetPreferredValues(text.text,rect.width,10000).y.ToString("0")+")");
                CheckContained(text, ink, canvas.transform, errors);
            }
            foreach(var text in scrolled)
            {
                var scroll=text.GetComponentInParent<ScrollRect>();
                var viewport=scroll.viewport != null ? scroll.viewport : (RectTransform)scroll.transform;
                var view=Bounds(viewport,canvas.transform); var ink=Ink(text,canvas.transform);
                if(ink.xMin<view.xMin-3 || ink.xMax>view.xMax+3)
                    errors.Add("Scroll text clipped sideways: "+Path(text));
                if(text.GetPreferredValues(text.text,text.rectTransform.rect.width,10000).y>text.rectTransform.rect.height+4)
                    errors.Add("Scroll text exceeds region: "+Path(text));
            }
            for(int i=0;i<fixedTexts.Count;i++) for(int j=i+1;j<fixedTexts.Count;j++)
            {
                var a=Ink(fixedTexts[i],canvas.transform); var b=Ink(fixedTexts[j],canvas.transform);
                if(Mathf.Min(a.xMax,b.xMax)-Mathf.Max(a.xMin,b.xMin)>3 && Mathf.Min(a.yMax,b.yMax)-Mathf.Max(a.yMin,b.yMin)>3)
                    errors.Add("Text overlaps: "+Path(fixedTexts[i])+" / "+Path(fixedTexts[j]));
            }
            // Illustrations must not sit on top of copy or controls that are not their own children.
            // A page backdrop is meant to sit under every label, so only framed illustrations are checked.
            foreach(var picture in canvas.GetComponentsInChildren<Image>().Where(x=>Visible(x) && x.sprite!=null && x.type==Image.Type.Simple &&
                x.GetComponent<UiRoomBackdrop>()==null &&
                (x.name.Contains("Illustration") || x.name.Contains("Plate") || x.name.Contains("MinigameArt"))))
            {
                var box=Bounds(picture.rectTransform,canvas.transform);
                foreach(var text in fixedTexts)
                {
                    if(text.transform.IsChildOf(picture.transform) || picture.transform.IsChildOf(text.transform)) continue;
                    var ink=Ink(text,canvas.transform);
                    if(Mathf.Min(box.xMax,ink.xMax)-Mathf.Max(box.xMin,ink.xMin)>4 && Mathf.Min(box.yMax,ink.yMax)-Mathf.Max(box.yMin,ink.yMin)>4)
                        errors.Add("Illustration covers text: "+Path(picture)+" / "+Path(text));
                }
                foreach(var control in controls)
                {
                    if(!Painted(control)) continue;
                    if(control.transform.IsChildOf(picture.transform) || picture.transform.IsChildOf(control.transform)) continue;
                    var hit=Bounds((RectTransform)control.transform,canvas.transform);
                    if(Mathf.Min(box.xMax,hit.xMax)-Mathf.Max(box.xMin,hit.xMin)>4 && Mathf.Min(box.yMax,hit.yMax)-Mathf.Max(box.yMin,hit.yMin)>4)
                        errors.Add("Illustration covers control: "+Path(picture)+" / "+control.name);
                }
            }
            // Page plates must cover the whole canvas: a letterboxed plate shows a second room at the edges.
            foreach(var backdrop in canvas.GetComponentsInChildren<UiRoomBackdrop>().Where(Visible))
            {
                var image=backdrop.GetComponent<Image>();
                if(image==null || image.canvas==null) continue;
                // The mesh effect stretches the plate over the frame; measure that coverage, not the rect.
                var area=((RectTransform)image.canvas.rootCanvas.transform).rect;
                var sprite=image.sprite!=null ? image.sprite.rect.size : area.size;
                if(sprite.x<=0 || sprite.y<=0) continue;
                float scale=Mathf.Max(area.width/sprite.x, area.height/sprite.y);
                var covered=sprite*scale;
                if(covered.x+3<area.width || covered.y+3<area.height) errors.Add("Backdrop does not cover: "+Path(backdrop));
            }
            CheckPhone(canvas,errors);
        }
        return errors.Distinct().ToArray();
    }

    /// <summary>Text has to stay inside the paper or reading frame that owns it.</summary>
    static void CheckContained(TMP_Text text,Rect ink,Transform space,List<string> errors)
    {
        var owner=(RectTransform)null;
        for(var node=text.transform.parent;node!=null && owner==null;node=node.parent)
            if(node.name=="CardContent" || node.name=="InstructionRegion" || node.name=="ReadingArea" || node.name=="Body")
                owner=node as RectTransform;
        if(owner==null) return;
        var box=Bounds(owner,space);
        if(ink.xMin<box.xMin-4 || ink.xMax>box.xMax+4 || ink.yMin<box.yMin-6 || ink.yMax>box.yMax+6)
            errors.Add("Text escapes "+owner.name+": "+Path(text));
    }

    /// <summary>Glass content, headers and actors stay inside the rounded bezel.</summary>
    static void CheckPhone(Canvas canvas,List<string> errors)
    {
        var player=Object.FindFirstObjectByType<PlayerVisualScript>();
        if(player==null) return;
        var surface=player.Surface;
        if(surface==null || PlayerScript.Instance==null || !PlayerScript.Instance.IsHoldingPhone()) return;
        var mask=surface.GetComponentInChildren<SpriteMask>(true);
        if(mask==null) return;
        var bezel=mask.bounds;
        var scope=canvas.transform;
        foreach(var renderer in surface.GetComponentsInChildren<SpriteRenderer>(true))
        {
            // Masked artwork is clipped by the rounded bezel; only unmasked sprites can spill.
            if(!renderer.enabled || renderer.sprite==null || renderer.maskInteraction!=SpriteMaskInteraction.None) continue;
            var box=renderer.bounds;
            if(box.min.x<bezel.min.x-.05f || box.max.x>bezel.max.x+.05f || box.min.y<bezel.min.y-.05f || box.max.y>bezel.max.y+.05f)
                errors.Add("Outside glass: "+renderer.name);
        }
        var header=surface.transform.Find("PhoneHeader") as RectTransform;
        if(header!=null)
        {
            var corners=new Vector3[4]; header.GetWorldCorners(corners);
            foreach(var corner in corners)
                if(corner.x<bezel.min.x-.05f || corner.x>bezel.max.x+.05f || corner.y<bezel.min.y-.05f || corner.y>bezel.max.y+.05f)
                { errors.Add("Phone header outside glass: "+Path(header)); break; }
        }
    }
}
