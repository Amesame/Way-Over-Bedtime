using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Deterministic editor renders. These are not Android/device evidence.</summary>
public static class UiAuditCapture
{
    public static string Capture(string name,int width=1280,int height=720)
    {
        var camera=Camera.main; if(camera==null) throw new InvalidOperationException("Capture needs the scene camera.");
        var canvases=UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude,FindObjectsSortMode.None).Where(x=>x.isRootCanvas && x.renderMode!=RenderMode.WorldSpace).ToArray();
        var modes=canvases.Select(x=>x.renderMode).ToArray(); var cameras=canvases.Select(x=>x.worldCamera).ToArray();
        var target=RenderTexture.GetTemporary(width,height,24); var previous=camera.targetTexture; var rect=camera.rect;
        var active=RenderTexture.active;
        try
        {
            camera.targetTexture=target; camera.rect=new Rect(0,0,1,1);
            for(int i=0;i<canvases.Length;i++) { canvases[i].renderMode=RenderMode.ScreenSpaceCamera; canvases[i].worldCamera=camera; canvases[i].planeDistance=1; }
            Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active=target;
            var image=new Texture2D(width,height,TextureFormat.RGB24,false); image.ReadPixels(new Rect(0,0,width,height),0,0); image.Apply();
            string directory=Path.GetFullPath(Path.Combine(Application.dataPath,"../../docs/ui-redesign/captures")); Directory.CreateDirectory(directory);
            string path=Path.Combine(directory,name+".png"); File.WriteAllBytes(path,image.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(image); return path;
        }
        finally
        {
            for(int i=0;i<canvases.Length;i++) { canvases[i].renderMode=modes[i]; canvases[i].worldCamera=cameras[i]; }
            camera.targetTexture=previous; camera.rect=rect; RenderTexture.active=active; RenderTexture.ReleaseTemporary(target);
        }
    }
}
