using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>Builds the four paired-pose artwork clips with stable sprite bounds.</summary>
public static class ArtworkMotionBuilder
{
    private const string Root = "Assets/Artwork";

    [MenuItem("Tools/Way Over Bedtime/Rebuild artwork motion clips")]
    public static void Build()
    {
        Directory.CreateDirectory(Root + "/Animations");
        CreateClip("MotherIdle", "Hoang/Mother silhouette.png",
            "Encounters/mother-idle-b-v01.png", 3.2f, -7257921674921478780);
        CreateClip("FatherIdle", "Encounters/father-inspect-v02.png",
            "Encounters/father-idle-b-v01.png", 3.6f);
        CreateClip("PandaSideRun", "Minigames/panda-grounded-v01.png",
            "Minigames/panda-grounded-b-v02.png", 0.42f);
        CreateClip("PandaRearRun", "Minigames/panda-lane-run-v01.png",
            "Minigames/panda-lane-run-b-v01.png", 0.42f);
        AssetDatabase.SaveAssets();
        Debug.Log("Artwork motion verification passed: four loop clips, matching sprite bounds and pivots.");
    }

    private static Sprite LoadSprite(string file, long localId)
    {
        var sprites = AssetDatabase.LoadAllAssetsAtPath(Root + "/" + file).OfType<Sprite>();
        if (localId == 0)
            return sprites.First();
        return sprites.First(sprite =>
            AssetDatabase.TryGetGUIDAndLocalFileIdentifier(sprite, out string _, out long id) && id == localId);
    }

    private static void CreateClip(string name, string firstFile, string secondFile,
        float duration, long localId = 0)
    {
        var first = LoadSprite(firstFile, localId);
        var second = LoadSprite(secondFile, localId);
        if (Vector3.Distance(first.bounds.center, second.bounds.center) > 0.001f ||
            Vector3.Distance(first.bounds.size, second.bounds.size) > 0.001f ||
            Vector2.Distance(first.pivot, second.pivot) > 0.001f)
            throw new InvalidOperationException("Frame bounds differ for " + name);

        string path = Root + "/Animations/" + name + ".anim";
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null)
        {
            clip = new AnimationClip();
            AssetDatabase.CreateAsset(clip, path);
        }
        clip.frameRate = 30;
        clip.wrapMode = WrapMode.Loop;
        var binding = new EditorCurveBinding
        {
            path = "",
            type = typeof(SpriteRenderer),
            propertyName = "m_Sprite"
        };
        var frames = new[]
        {
            new ObjectReferenceKeyframe { time = 0, value = first },
            new ObjectReferenceKeyframe { time = duration / 2, value = second },
            new ObjectReferenceKeyframe { time = duration, value = first }
        };
        AnimationUtility.SetObjectReferenceCurve(clip, binding, frames);
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        EditorUtility.SetDirty(clip);
    }

    public static void BuildAndExport()
    {
        Build();
        VerifyArtwork.Run();
    }
}
