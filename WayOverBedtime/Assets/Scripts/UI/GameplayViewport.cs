using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Camera))]
public sealed class GameplayViewport : MonoBehaviour
{
    public RawImage leftBorder, rightBorder, bottomBorder, topBorder;
    private Camera target;
    private Rect lastSafe;
    private Vector2 size;

    private void OnEnable() { target=GetComponent<Camera>(); Refresh(); }
    private void Update()
    {
        if (lastSafe!=UiRoot.ScreenSafeArea || size!=new Vector2(Screen.width,Screen.height)) Refresh();
    }

    private void Refresh()
    {
        lastSafe=UiRoot.ScreenSafeArea;
        size=new Vector2(Screen.width,Screen.height);
        if (size.x<=0 || size.y<=0 || lastSafe.height<=0) return;
        float width=lastSafe.width, height=lastSafe.height;
        if (width/height>16f/9) width=height*16f/9; else height=width*9f/16;
        var viewport=new Rect((lastSafe.center.x-width/2)/size.x,(lastSafe.center.y-height/2)/size.y,width/size.x,height/size.y);
        target.rect=viewport;

        // The camera only clears its viewport. Cover the remaining pixels beneath the HUD.
        Border(leftBorder, Rect.MinMaxRect(0,0,viewport.xMin,1));
        Border(rightBorder, Rect.MinMaxRect(viewport.xMax,0,1,1));
        Border(bottomBorder, Rect.MinMaxRect(viewport.xMin,0,viewport.xMax,viewport.yMin));
        Border(topBorder, Rect.MinMaxRect(viewport.xMin,viewport.yMax,viewport.xMax,1));
    }

    private void Border(RawImage image, Rect area)
    {
        if (image==null) return;
        image.enabled=area.width*size.x>.01f && area.height*size.y>.01f;
        if (!image.enabled) return;
        var rect=image.rectTransform;
        rect.anchorMin=area.min;
        rect.anchorMax=area.max;
        rect.offsetMin=rect.offsetMax=Vector2.zero;
        var texture=image.texture;
        float cover=Mathf.Max(size.x/texture.width,size.y/texture.height);
        var visible=new Vector2(size.x/(cover*texture.width),size.y/(cover*texture.height));
        image.uvRect=new Rect((Vector2.one-visible)*.5f+area.min*visible,area.size*visible);
    }
}
