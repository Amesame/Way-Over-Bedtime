using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class UiSceneVerifier
{
    public static void VerifyRegeneration()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/GameScene.unity");
        Night1RoomBuilder.Build();
        Verify();
        EditorSceneManager.OpenScene("Assets/Scenes/TitleScene.unity");
    }
    [MenuItem("Tools/Way Over Bedtime/Redesign/Verify all scenes")]
    public static void Verify()
    {
        string previous=UnityEngine.SceneManagement.SceneManager.GetActiveScene().path;
        foreach(string name in new[]{"TitleScene","GameScene","Night2Scene","Night3Scene","WinScene","DeathScene"})
        {
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/"+name+".unity");
            var objects=scene.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<Transform>(true)).ToArray();
            foreach(var obj in objects)
                if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(obj.gameObject)>0) throw new Exception(name+": missing script on "+obj.name);
            var scalers=objects.Select(x=>x.GetComponent<CanvasScaler>()).Where(x=>x!=null).ToArray();
            if(scalers.Length!=1 || scalers[0].referenceResolution!=new Vector2(1280,720) || scalers[0].matchWidthOrHeight!=.5f) throw new Exception(name+": invalid canvas scale");
            var root=UnityEngine.Object.FindFirstObjectByType<UiRoot>(); if(root==null || root.safeArea==null) throw new Exception(name+": safe-area root missing");
            foreach(var component in objects.SelectMany(x=>x.GetComponents<MonoBehaviour>()).Where(x=>x!=null &&
                (x is GameUiBinder || x is MetaMenuView || x is NightBriefingPresenter || x is RunResultPresenter || x is UiPageView)))
            {
                var serialized=new SerializedObject(component); var property=serialized.GetIterator();
                while(property.NextVisible(true))
                    if(property.propertyType==SerializedPropertyType.ObjectReference && property.objectReferenceValue==null && property.objectReferenceInstanceIDValue!=0)
                        throw new Exception(name+": broken reference "+component.GetType().Name+"."+property.propertyPath);
            }
            foreach(var target in objects)
                if(target.GetComponents<PhoneLightBinding>().Length>1) throw new Exception(name+": duplicate phone-light binding");
            var night=UnityEngine.Object.FindFirstObjectByType<NightController>();
            if(night!=null)
            {
                var binder=UnityEngine.Object.FindFirstObjectByType<GameUiBinder>();
                if(binder.pause==null || binder.pauseAction==null || binder.guidance==null || binder.guidance.briefing==null) throw new Exception(name+": gameplay views disconnected");
                var surface=UnityEngine.Object.FindFirstObjectByType<PhoneScreenSurface>(FindObjectsInactive.Include);
                if(surface==null || surface.size.x<=0 || surface.size.y<=0) throw new Exception(name+": phone glass missing");
                foreach(var sprite in surface.GetComponentsInChildren<SpriteRenderer>(true))
                    if(sprite.sharedMaterial==null || !sprite.sharedMaterial.shader.name.Contains("Unlit"))
                        throw new Exception(name+": phone artwork receives room lighting: "+sprite.name);
                var mask=surface.GetComponentInChildren<SpriteMask>();
                if(mask==null) throw new Exception(name+": phone mask missing");
                foreach(var renderer in surface.GetComponentsInChildren<SpriteRenderer>(true))
                    if(renderer.enabled && renderer.maskInteraction==SpriteMaskInteraction.VisibleInsideMask && renderer.sortingLayerID!=mask.frontSortingLayerID)
                        throw new Exception(name+": phone renderer outside mask sorting layer: "+renderer.name);
                var audio=UnityEngine.Object.FindFirstObjectByType<AudioManagerScript>();
                if(audio.normalMusic==null || audio.motherMusic==null || audio.fatherMusic==null || audio.shadowMusic==null) throw new Exception(name+": motif missing");
            }
        }
        if(!string.IsNullOrEmpty(previous)) EditorSceneManager.OpenScene(previous);
        Debug.Log("UI scene validation passed: six scenes, one scaler each, no missing scripts/references or duplicate light bindings.");
    }
}
