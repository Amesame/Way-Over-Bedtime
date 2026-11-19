using UnityEngine;
[RequireComponent(typeof(Camera))]
public sealed class GameplayViewport : MonoBehaviour
{
    private Camera target;
    private Rect lastSafe;
    private Vector2 size;
    private void OnEnable() { target=GetComponent<Camera>(); Refresh(); }
    private void Update() { if (lastSafe!=Screen.safeArea || size!=new Vector2(Screen.width,Screen.height)) Refresh(); }
    private void Refresh()
    {
        lastSafe=Screen.safeArea; size=new Vector2(Screen.width,Screen.height);
        if (size.x<=0 || size.y<=0) return;
        float width=lastSafe.width, height=lastSafe.height;
        if (width/height>16f/9) width=height*16f/9; else height=width*9f/16;
        target.rect=new Rect((lastSafe.center.x-width/2)/size.x,(lastSafe.center.y-height/2)/size.y,width/size.x,height/size.y);
    }
}
