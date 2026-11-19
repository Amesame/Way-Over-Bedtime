using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using WayOverBedtime.Core;

/// <summary>
/// Creates Night2Scene from the composed Night 1 scene and adds the Jumping
/// Panda view/host. Run from the editor menu when the artwork or scene changes.
/// </summary>
public static class Night2SceneBuilder
{
    private const string SourceScene = "Assets/Scenes/GameScene.unity";
    private const string TargetScene = "Assets/Scenes/Night2Scene.unity";
    private const string TrackSprite = "Assets/Artwork/Minigames/jump-track-v01.png";
    private const string PandaGroundSprite = "Assets/Artwork/Minigames/panda-grounded-v01.png";
    private const string PandaAirSprite = "Assets/Artwork/Minigames/panda-airborne-v01.png";
    private const string ObstacleSprite = "Assets/Artwork/Minigames/jump-obstacle-v01.png";

    [MenuItem("Tools/Way Over Bedtime/Build Night 2 scene")]
    public static void Build()
    {
        if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(TargetScene))
        {
            AssetDatabase.CopyAsset(SourceScene, TargetScene);
            AssetDatabase.Refresh();
        }

        Scene scene = EditorSceneManager.OpenScene(TargetScene, OpenSceneMode.Single);
        ConfigureNight();
        ConfigureJumpView();
        UiRedesignBuilder.MigrateCurrentScene();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveOpenScenes();
        AddToBuildSettings();
        Debug.Log("Night2SceneBuilder: Night 2 scene ready.");
    }

    private static void ConfigureNight()
    {
        GameObject manager = GameObject.Find("GameManager");
        if (manager == null)
        {
            Debug.LogError("Night2SceneBuilder: GameManager missing.");
            return;
        }

        NightController night = manager.GetComponent<NightController>();
        if (night != null)
        {
            SerializedObject serialized = new SerializedObject(night);
            serialized.FindProperty("nightId").intValue = 2;
            serialized.FindProperty("minigame").enumValueIndex = (int)MinigameId.JumpingPanda;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        ThreatDirector threats = manager.GetComponent<ThreatDirector>();
        if (threats != null)
        {
            SerializedObject serialized = new SerializedObject(threats);
            serialized.FindProperty("nightId").intValue = 2;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    private static void ConfigureJumpView()
    {
        GameObject screen = GameObject.Find("MainGame/Player/PlayerVisual/Screen");
        GameObject gameBg = GameObject.Find("MainGame/Player/PlayerVisual/Screen/GameBg");
        if (screen == null || gameBg == null)
        {
            Debug.LogError("Night2SceneBuilder: phone screen objects missing.");
            return;
        }

        SetActive("MainGame/Player/PlayerVisual/Screen/Game", true);
        SetActive("MainGame/Player/PlayerVisual/Screen/HealthBar", true);
        DisableRenderer("MainGame/Player/PlayerVisual/Screen/Game");
        DisableRenderer("MainGame/Player/PlayerVisual/Screen/HealthBar");

        Sprite track = LoadSprite(TrackSprite);
        Sprite pandaGround = LoadSprite(PandaGroundSprite);
        Sprite pandaAir = LoadSprite(PandaAirSprite);
        Sprite obstacleSprite = LoadSprite(ObstacleSprite);
        if (track == null || pandaGround == null || pandaAir == null || obstacleSprite == null)
        {
            return;
        }

        Vector3 screenCenter = gameBg.transform.localPosition;
        Vector3 screenSize = Vector3.Scale(gameBg.GetComponent<SpriteRenderer>().sprite.bounds.size, gameBg.transform.localScale);
        float left = screenCenter.x - screenSize.x * 0.5f;
        float bottom = screenCenter.y - screenSize.y * 0.5f;
        float groundY = bottom + screenSize.y * 0.28f;

        GameObject trackObject = CreateSprite("JumpTrack", screen.transform, track, 1);
        float trackScale = Mathf.Max(screenSize.x / track.bounds.size.x, screenSize.y / track.bounds.size.y);
        trackObject.transform.localScale = Vector3.one * trackScale;
        trackObject.transform.localPosition = screenCenter;

        GameObject panda = CreateSprite("JumpPanda", screen.transform, pandaGround, 3);
        float pandaScale = (screenSize.y * 0.30f) / pandaGround.bounds.size.y;
        panda.transform.localScale = Vector3.one * pandaScale;
        Vector3 pandaGroundPosition = new Vector3(left + screenSize.x * 0.28f, groundY, 0f);
        Vector3 pandaAirPosition = pandaGroundPosition + Vector3.up * screenSize.y * 0.24f;
        panda.transform.localPosition = pandaGroundPosition;

        GameObject obstacle = CreateSprite("JumpObstacle", screen.transform, obstacleSprite, 4);
        float obstacleScale = (screenSize.y * 0.16f) / obstacleSprite.bounds.size.y;
        obstacle.transform.localScale = Vector3.one * obstacleScale;
        Vector3 obstacleStart = new Vector3(left + screenSize.x * 0.92f, groundY, 0f);
        Vector3 obstacleEnd = new Vector3(left + screenSize.x * 0.06f, groundY, 0f);
        obstacle.transform.localPosition = obstacleStart;

        GameObject manager = GameObject.Find("GameManager");
        JumpingPandaHost host = manager.GetComponent<JumpingPandaHost>();
        if (host == null)
        {
            host = manager.AddComponent<JumpingPandaHost>();
        }

        SerializedObject serialized = new SerializedObject(host);
        serialized.FindProperty("panda").objectReferenceValue = panda.GetComponent<SpriteRenderer>();
        serialized.FindProperty("obstacle").objectReferenceValue = obstacle.GetComponent<SpriteRenderer>();
        serialized.FindProperty("groundedSprite").objectReferenceValue = pandaGround;
        serialized.FindProperty("airborneSprite").objectReferenceValue = pandaAir;
        serialized.FindProperty("pandaGroundPosition").vector3Value = pandaGroundPosition;
        serialized.FindProperty("pandaAirPosition").vector3Value = pandaAirPosition;
        serialized.FindProperty("obstacleStartPosition").vector3Value = obstacleStart;
        serialized.FindProperty("obstacleEndPosition").vector3Value = obstacleEnd;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static GameObject CreateSprite(string name, Transform parent, Sprite sprite, int sortingOrder)
    {
        Transform existing = parent.Find(name);
        GameObject go = existing != null ? existing.gameObject : new GameObject(name);
        go.transform.SetParent(parent, false);
        SpriteRenderer renderer = go.GetComponent<SpriteRenderer>();
        if (renderer == null)
        {
            renderer = go.AddComponent<SpriteRenderer>();
        }
        renderer.sprite = sprite;
        renderer.sortingOrder = sortingOrder;
        renderer.enabled = true;
        return go;
    }

    private static Sprite LoadSprite(string path)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null)
        {
            Debug.LogError($"Night2SceneBuilder: missing sprite {path}");
        }
        return sprite;
    }

    private static void SetActive(string path, bool active)
    {
        GameObject target = GameObject.Find(path);
        if (target != null)
        {
            target.SetActive(active);
        }
    }

    private static void DisableRenderer(string path)
    {
        GameObject target = GameObject.Find(path);
        if (target != null)
        {
            SpriteRenderer renderer = target.GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                renderer.enabled = false;
            }
        }
    }

    private static void AddToBuildSettings()
    {
        EditorBuildSettingsScene[] current = EditorBuildSettings.scenes;
        foreach (EditorBuildSettingsScene scene in current)
        {
            if (scene.path == TargetScene)
            {
                return;
            }
        }

        EditorBuildSettingsScene[] updated = new EditorBuildSettingsScene[current.Length + 1];
        current.CopyTo(updated, 0);
        updated[current.Length] = new EditorBuildSettingsScene(TargetScene, true);
        EditorBuildSettings.scenes = updated;
    }
}
