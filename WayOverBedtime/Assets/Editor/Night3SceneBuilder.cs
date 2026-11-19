using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using WayOverBedtime.Core;

/// <summary>Creates Night3Scene with Lane Runner and the Shadow flashlight HUD.</summary>
public static class Night3SceneBuilder
{
    private const string SourceScene = "Assets/Scenes/GameScene.unity";
    private const string TargetScene = "Assets/Scenes/Night3Scene.unity";
    private const string TrackSprite = "Assets/Artwork/Minigames/lane-track-v01.png";
    private const string GuidesSprite = "Assets/Artwork/Minigames/lane-guides-v01.png";
    private const string PandaA = "Assets/Artwork/Minigames/panda-lane-run-v01.png";
    private const string PandaB = "Assets/Artwork/Minigames/panda-lane-run-b-v01.png";
    private const string ObstacleSprite = "Assets/Artwork/Minigames/lane-obstacle-v01.png";
    private const string FlashlightIcon = "Assets/Artwork/UI/flashlight-v01.png";

    [MenuItem("Tools/Way Over Bedtime/Build Night 3 scene")]
    public static void Build()
    {
        if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(TargetScene))
        {
            AssetDatabase.CopyAsset(SourceScene, TargetScene);
            AssetDatabase.Refresh();
        }

        Scene scene = EditorSceneManager.OpenScene(TargetScene, OpenSceneMode.Single);
        ConfigureNight();
        ConfigureLaneView();
        ConfigureFlashlight();
        UiRedesignBuilder.MigrateCurrentScene();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveOpenScenes();
        AddToBuildSettings();
        Debug.Log("Night3SceneBuilder: Night 3 scene ready.");
    }

    private static void ConfigureNight()
    {
        GameObject manager = GameObject.Find("GameManager");
        if (manager == null)
        {
            Debug.LogError("Night3SceneBuilder: GameManager missing.");
            return;
        }

        NightController night = manager.GetComponent<NightController>();
        if (night != null)
        {
            SerializedObject serialized = new SerializedObject(night);
            serialized.FindProperty("nightId").intValue = 3;
            serialized.FindProperty("minigame").enumValueIndex = (int)MinigameId.LaneRunner;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        ThreatDirector threats = manager.GetComponent<ThreatDirector>();
        if (threats != null)
        {
            SerializedObject serialized = new SerializedObject(threats);
            serialized.FindProperty("nightId").intValue = 3;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    private static void ConfigureLaneView()
    {
        GameObject screen = GameObject.Find("MainGame/Player/PlayerVisual/Screen");
        GameObject gameBg = GameObject.Find("MainGame/Player/PlayerVisual/Screen/GameBg");
        if (screen == null || gameBg == null)
        {
            Debug.LogError("Night3SceneBuilder: phone screen objects missing.");
            return;
        }

        SetActive("MainGame/Player/PlayerVisual/Screen/Game", true);
        SetActive("MainGame/Player/PlayerVisual/Screen/HealthBar", true);
        DisableRenderer("MainGame/Player/PlayerVisual/Screen/Game");
        DisableRenderer("MainGame/Player/PlayerVisual/Screen/HealthBar");

        Sprite track = LoadSprite(TrackSprite);
        Sprite guides = LoadSprite(GuidesSprite);
        Sprite pandaA = LoadSprite(PandaA);
        Sprite pandaB = LoadSprite(PandaB);
        Sprite obstacleSprite = LoadSprite(ObstacleSprite);
        if (track == null || guides == null || pandaA == null || pandaB == null || obstacleSprite == null)
        {
            return;
        }

        Vector3 screenCenter = gameBg.transform.localPosition;
        Vector3 screenSize = Vector3.Scale(gameBg.GetComponent<SpriteRenderer>().sprite.bounds.size, gameBg.transform.localScale);
        float left = screenCenter.x - screenSize.x * 0.5f;
        float bottom = screenCenter.y - screenSize.y * 0.5f;
        float laneY = bottom + screenSize.y * 0.28f;

        GameObject trackObject = CreateSprite("LaneTrack", screen.transform, track, 1);
        trackObject.transform.localScale = Vector3.one * Mathf.Max(screenSize.x / track.bounds.size.x, screenSize.y / track.bounds.size.y);
        trackObject.transform.localPosition = screenCenter;

        GameObject guidesObject = CreateSprite("LaneGuides", screen.transform, guides, 2);
        guidesObject.transform.localScale = Vector3.one * Mathf.Max(screenSize.x / guides.bounds.size.x, screenSize.y / guides.bounds.size.y);
        guidesObject.transform.localPosition = screenCenter;

        Vector3[] lanePositions =
        {
            new Vector3(left + screenSize.x * 0.25f, laneY, 0f),
            new Vector3(left + screenSize.x * 0.50f, laneY, 0f),
            new Vector3(left + screenSize.x * 0.75f, laneY, 0f)
        };

        GameObject panda = CreateSprite("LanePanda", screen.transform, pandaA, 3);
        panda.transform.localScale = Vector3.one * ((screenSize.y * 0.30f) / pandaA.bounds.size.y);
        panda.transform.localPosition = lanePositions[1];

        GameObject obstacle = CreateSprite("LaneObstacle", screen.transform, obstacleSprite, 4);
        obstacle.transform.localScale = Vector3.one * ((screenSize.y * 0.16f) / obstacleSprite.bounds.size.y);
        obstacle.transform.localPosition = new Vector3(lanePositions[0].x, bottom + screenSize.y, 0f);

        GameObject manager = GameObject.Find("GameManager");
        LaneRunnerHost host = manager.GetComponent<LaneRunnerHost>();
        if (host == null)
        {
            host = manager.AddComponent<LaneRunnerHost>();
        }

        SerializedObject serialized = new SerializedObject(host);
        serialized.FindProperty("panda").objectReferenceValue = panda.GetComponent<SpriteRenderer>();
        serialized.FindProperty("obstacle").objectReferenceValue = obstacle.GetComponent<SpriteRenderer>();
        serialized.FindProperty("pandaFrameA").objectReferenceValue = pandaA;
        serialized.FindProperty("pandaFrameB").objectReferenceValue = pandaB;
        SerializedProperty lanes = serialized.FindProperty("lanePositions");
        lanes.arraySize = 3;
        for (int i = 0; i < 3; i++)
        {
            lanes.GetArrayElementAtIndex(i).vector3Value = lanePositions[i];
        }
        serialized.FindProperty("obstacleStartY").floatValue = bottom + screenSize.y;
        serialized.FindProperty("obstacleEndY").floatValue = laneY;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ConfigureFlashlight()
    {
        GameObject canvas = GameObject.Find("Canvas");
        if (canvas == null)
        {
            Debug.LogError("Night3SceneBuilder: Canvas missing.");
            return;
        }

        GameObject buttonObject = FindChild(canvas.transform, "FlashlightHud");
        if (buttonObject == null)
        {
            buttonObject = new GameObject("FlashlightHud", typeof(RectTransform), typeof(Image), typeof(FlashlightButton));
            buttonObject.transform.SetParent(canvas.transform, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(1f, 0f);
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(-96f, 96f);
            rect.sizeDelta = new Vector2(96f, 96f);

            Image image = buttonObject.GetComponent<Image>();
            image.sprite = LoadSprite(FlashlightIcon);
            image.preserveAspect = true;
        }

        ShadowFlashlightHud hud = canvas.GetComponent<ShadowFlashlightHud>();
        if (hud == null)
        {
            hud = canvas.AddComponent<ShadowFlashlightHud>();
        }

        SerializedObject serialized = new SerializedObject(hud);
        serialized.FindProperty("flashlightButton").objectReferenceValue = buttonObject;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        buttonObject.SetActive(false);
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
            Debug.LogError($"Night3SceneBuilder: missing sprite {path}");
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

    private static GameObject FindChild(Transform parent, string name)
    {
        foreach (Transform child in parent.GetComponentsInChildren<Transform>(true))
        {
            if (child.name == name)
            {
                return child.gameObject;
            }
        }
        return null;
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
