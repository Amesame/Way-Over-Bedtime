using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Instances the artwork UI prefabs and adds the Night 1 HUD pause action.</summary>
public static class Night1UiBuilder
{
    private const string CanvasName = "Canvas";
    private const string PausePrefab = "Assets/Artwork/Prefabs/Pause.prefab";
    private const string TutorialPrefab = "Assets/Artwork/Prefabs/Tutorial.prefab";
    private const string Night1ClearPrefab = "Assets/Artwork/Prefabs/Results/Night1Clear.prefab";
    private const string MotherDefeatPrefab = "Assets/Artwork/Prefabs/Results/MotherDefeat.prefab";
    private const string PauseIcon = "Assets/Artwork/UI/pause-v01.png";

    [MenuItem("Tools/Way Over Bedtime/Build Night 1 UI")]
    public static void Build()
    {
        Scene scene = SceneManager.GetActiveScene();
        GameObject canvas = GameObject.Find(CanvasName);
        if (canvas == null)
        {
            Debug.LogError("Night1UiBuilder: Canvas not found.");
            return;
        }

        Canvas canvasComponent = canvas.GetComponent<Canvas>();
        if (canvasComponent != null)
        {
            canvasComponent.sortingOrder = 100;
        }

        if (canvas.GetComponent<CanvasScaler>() == null)
        {
            CanvasScaler scaler = canvas.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;
        }

        InstantiatePanel(PausePrefab, "PausePanel", canvas.transform);
        InstantiatePanel(TutorialPrefab, "TutorialPanel", canvas.transform);
        InstantiatePanel(Night1ClearPrefab, "Night1ClearPanel", canvas.transform);
        InstantiatePanel(MotherDefeatPrefab, "MotherDefeatPanel", canvas.transform);
        CreatePauseButton(canvas.transform);

        if (canvas.GetComponent<GameUiBinder>() == null)
        {
            canvas.AddComponent<GameUiBinder>();
        }

        GameObject manager = GameObject.Find("GameManager");
        if (manager != null && manager.GetComponent<LifecycleGuard>() == null)
        {
            manager.AddComponent<LifecycleGuard>();
        }

        GameObject oldTutorialText = GameObject.Find("TutorialText (TMP)");
        if (oldTutorialText != null)
        {
            oldTutorialText.SetActive(false);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("Night1UiBuilder: UI prefabs instanced and bound.");
    }

    private static GameObject InstantiatePanel(string prefabPath, string name, Transform parent)
    {
        GameObject existing = FindChild(parent, name);
        if (existing != null)
        {
            ConfigurePanel(existing);
            return existing;
        }

        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab == null)
        {
            Debug.LogError($"Night1UiBuilder: missing prefab {prefabPath}");
            return null;
        }

        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        instance.name = name;
        instance.SetActive(false);
        ConfigurePanel(instance);
        return instance;
    }

    private static void ConfigurePanel(GameObject instance)
    {
        RectTransform rect = instance.GetComponent<RectTransform>();
        if (rect == null)
        {
            rect = instance.AddComponent<RectTransform>();
        }

        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(1280f, 720f);
        rect.localScale = Vector3.one;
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

    private static void CreatePauseButton(Transform parent)
    {
        GameObject existing = FindChild(parent, "PauseHud");
        if (existing != null)
        {
            return;
        }

        GameObject buttonObject = new GameObject("PauseHud", typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(64f, -64f);
        rect.sizeDelta = new Vector2(64f, 64f);

        Image image = buttonObject.GetComponent<Image>();
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(PauseIcon);
        if (sprite != null)
        {
            image.sprite = sprite;
            image.preserveAspect = true;
        }

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
    }
}
