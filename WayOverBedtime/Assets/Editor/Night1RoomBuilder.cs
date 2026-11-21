using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Builds the Night 1 room composition from the artwork preview layout:
/// 1280x720 canvas, camera orthographic height 10, 16:9 width.
/// </summary>
public static class Night1RoomBuilder
{
    private const string RoomRootName = "Night1Room";
    private const float ViewHeight = 10f;
    private const float ViewWidth = ViewHeight * 16f / 9f;
    private const float CanvasWidth = 1280f;
    private const float CanvasHeight = 720f;

    private const string BaseSprite = "Assets/Artwork/Bedroom/bedroom-base-v02.png";
    private const string CurtainSprite = "Assets/Artwork/Bedroom/window-curtain-v01.png";
    private const string PropsSprite = "Assets/Artwork/Bedroom/bedside-props-v01.png";
    private const string BlanketSprite = "Assets/Artwork/Bedroom/blanket-foreground-v01.png";
    private const string GlowSprite = "Assets/Artwork/Overlays/phone-light-spill-v01.png";
    private const string DoorClosedSprite = "Assets/Artwork/Bedroom/door-closed-v02.png";
    private const string DoorAjarSprite = "Assets/Artwork/Bedroom/door-ajar-v03.png";
    private const string DoorOpenSprite = "Assets/Artwork/Bedroom/door-open-v01.png";
    private const string MotherIdleClip = "Assets/Artwork/Animations/MotherIdle.anim";
    private const string ParentController = "Assets/Animations/Parent/ParentAnimationController.controller";

    private static float PxToX(float pixels) => (pixels / CanvasWidth - 0.5f) * ViewWidth;
    private static float PxToY(float pixels) => (0.5f - pixels / CanvasHeight) * ViewHeight;

    [MenuItem("Tools/Way Over Bedtime/Build Night 1 room")]
    public static void Build() => BuildRoom(true);

    public static void BuildRoom(bool updateUi)
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid())
        {
            Debug.LogError("Night1RoomBuilder: no active scene.");
            return;
        }

        GameObject root = GameObject.Find(RoomRootName);
        if (root == null)
        {
            root = new GameObject(RoomRootName);
            root.transform.position = Vector3.zero;
        }

        CreateFullCanvas(root.transform, "RoomBase", BaseSprite, -100);
        CreateSprite(root.transform, "Curtain",
            CurtainSprite, 173f, 146f + 229.6f, 229.6f,
            new Vector4(94f, 201f, 1161f, 1076f), -90);
        CreateSprite(root.transform, "BedsideProps",
            PropsSprite, 339f, 536f, 108f,
            new Vector4(113f, 296f, 1129f, 1016f), -80);
        GameObject door = CreateSprite(root.transform, "Door",
            DoorClosedSprite, 1107f, 536f, 374f, Vector4.zero, 0);

        GameObject blanket = CreateFullCanvas(root.transform, "Blanket", BlanketSprite, 50);
        GameObject glow = CreateFullCanvas(root.transform, "PhoneLight", GlowSprite, 59);
        if (glow != null)
        {
            if (glow.GetComponent<PhoneLightBinding>() == null) glow.AddComponent<PhoneLightBinding>();
            glow.GetComponent<SpriteRenderer>().enabled = false;
        }

        PlaceMother(root.transform, door);
        DisablePlaceholder("MainGame/Background");
        SetRendererOrder("MainGame/Player/PlayerVisual/Screen/GameBg", 60);
        SetRendererOrder("MainGame/Player/PlayerVisual/Screen/Game", 61);
        SetRendererOrder("MainGame/Player/PlayerVisual/ScreenOff", 60);
        SetRendererOrder("MainGame/Player/PlayerVisual/Screen/HealthBar", 62);
        SetRendererOrder("MainGame/Player/PlayerVisual", 55);
        DisablePlaceholder("Jumpscare/Parent");
        DisablePlaceholder("Jumpscare/Background (1)");
        DisablePlaceholder("Night1Room/ParentVisual/DoorBackground");
        DisablePlaceholder("Night1Room/ParentVisual/Door");
        AssignMotherIdle();

        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            mainCamera.clearFlags = CameraClearFlags.SolidColor;
            mainCamera.backgroundColor = new Color(0.067f, 0.067f, 0.067f, 1f);
        }

        if (updateUi) UiRedesignBuilder.MigrateCurrentScene();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveOpenScenes();
        Debug.Log($"Night1RoomBuilder: built {RoomRootName}");
    }

    private static GameObject CreateFullCanvas(Transform parent, string name, string spritePath, int sortingOrder)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        if (sprite == null)
        {
            Debug.LogError($"Night1RoomBuilder: missing sprite {spritePath}");
            return null;
        }

        GameObject layer = CreateLayerObject(parent, name, sprite, sortingOrder);
        float scale = ViewWidth / sprite.bounds.size.x;
        layer.transform.localScale = Vector3.one * scale;
        layer.transform.localPosition = Vector3.zero;
        return layer;
    }

    private static GameObject CreateSprite(
        Transform parent,
        string name,
        string spritePath,
        float centerX,
        float footY,
        float visibleHeightPixels,
        Vector4 visibleBounds,
        int sortingOrder)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        if (sprite == null)
        {
            Debug.LogError($"Night1RoomBuilder: missing sprite {spritePath}");
            return null;
        }

        GameObject layer = CreateLayerObject(parent, name, sprite, sortingOrder);
        float visibleFraction = 1f;
        if (visibleBounds != Vector4.zero && sprite.rect.height > 0f)
        {
            visibleFraction = (visibleBounds.w - visibleBounds.y) / sprite.rect.height;
        }

        float visibleHeightWorld = visibleHeightPixels / CanvasHeight * ViewHeight;
        float spriteHeightWorld = sprite.bounds.size.y;
        float scale = visibleFraction > 0f
            ? visibleHeightWorld / (spriteHeightWorld * visibleFraction)
            : visibleHeightWorld / spriteHeightWorld;

        layer.transform.localScale = Vector3.one * scale;
        layer.transform.localPosition = new Vector3(
            PxToX(centerX),
            PxToY(footY) + visibleHeightWorld * 0.5f,
            0f);
        return layer;
    }

    private static GameObject CreateLayerObject(Transform parent, string name, Sprite sprite, int sortingOrder)
    {
        Transform existing = parent.Find(name);
        GameObject layer = existing != null ? existing.gameObject : new GameObject(name);
        layer.transform.SetParent(parent, false);
        SpriteRenderer renderer = layer.GetComponent<SpriteRenderer>();
        if (renderer == null)
        {
            renderer = layer.AddComponent<SpriteRenderer>();
        }

        renderer.sprite = sprite;
        renderer.sortingOrder = sortingOrder;
        renderer.enabled = true;
        return layer;
    }

    private static void PlaceMother(Transform parent, GameObject door)
    {
        GameObject mother = GameObject.Find("ParentVisual");
        if (mother == null)
        {
            Debug.LogWarning("Night1RoomBuilder: ParentVisual not found.");
            return;
        }

        mother.transform.SetParent(parent, false);
        SpriteRenderer renderer = mother.GetComponent<SpriteRenderer>();
        if (renderer == null || renderer.sprite == null)
        {
            return;
        }

        Sprite sprite = renderer.sprite;
        float visibleHeightWorld = 345f / CanvasHeight * ViewHeight;
        float scale = visibleHeightWorld / sprite.bounds.size.y;
        mother.transform.localScale = Vector3.one * scale;
        mother.transform.localPosition = new Vector3(
            PxToX(1100f),
            PxToY(536f) + visibleHeightWorld * 0.5f,
            0f);
        renderer.sortingLayerName = "Default";
        renderer.sortingOrder = -10;

        ParentVisualScript visual = mother.GetComponent<ParentVisualScript>();
        if (visual != null)
        {
            SerializedObject serialized = new SerializedObject(visual);
            serialized.FindProperty("doorRenderer").objectReferenceValue =
                door != null ? door.GetComponent<SpriteRenderer>() : null;
            serialized.FindProperty("doorClosedSprite").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<Sprite>(DoorClosedSprite);
            serialized.FindProperty("doorAjarSprite").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<Sprite>(DoorAjarSprite);
            serialized.FindProperty("doorOpenSprite").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<Sprite>(DoorOpenSprite);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        Transform redFace = mother.transform.Find("RedFace");
        if (redFace != null)
        {
            redFace.gameObject.SetActive(false);
        }
    }

    private static void DisablePlaceholder(string path)
    {
        GameObject target = GameObject.Find(path);
        if (target == null)
        {
            return;
        }

        SpriteRenderer renderer = target.GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            renderer.enabled = false;
        }
    }

    private static void SetRendererOrder(string path, int order)
    {
        GameObject target = GameObject.Find(path);
        if (target == null)
        {
            return;
        }

        SpriteRenderer renderer = target.GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            renderer.enabled = true;
            renderer.sortingOrder = order;
        }
    }

    private static void AssignMotherIdle()
    {
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(MotherIdleClip);
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ParentController);
        if (clip == null || controller == null)
        {
            Debug.LogWarning("Night1RoomBuilder: MotherIdle or parent controller missing.");
            return;
        }

        foreach (AnimatorControllerLayer layer in controller.layers)
        {
            foreach (ChildAnimatorState state in layer.stateMachine.states)
            {
                if (state.state.name == "Idle"
                    || state.state.name == "CheckAnimation"
                    || state.state.name == "UncheckAnimation")
                {
                    state.state.motion = clip;
                }
            }
        }

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        Debug.Log("Night1RoomBuilder: MotherIdle assigned to parent states.");
    }
}
