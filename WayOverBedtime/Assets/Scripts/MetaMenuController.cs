using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using WayOverBedtime.Data;

/// <summary>
/// S4/S8: a small, code-built Settings and Records overlay for the title screen.
/// Volumes are applied to the audio manager and persisted through LocalStore.
/// </summary>
public sealed class MetaMenuController : MonoBehaviour
{
    private LocalStore store;
    private PreferencesData preferences;
    private ProgressData progress;
    private GameObject chooseNightPanel;
    private GameObject settingsPanel;
    private GameObject recordsPanel;
    private Text recordsText;
    private Slider musicSlider;
    private Slider effectsSlider;
    private readonly Button[] nightButtons = new Button[3];
    private NightController gameNight;
    private bool gameplayMode;
    private bool pausedBySettings;

    public bool ChooseNightVisible => chooseNightPanel != null && chooseNightPanel.activeSelf;
    public bool SettingsVisible => settingsPanel != null && settingsPanel.activeSelf;
    public bool RecordsVisible => recordsPanel != null && recordsPanel.activeSelf;
    public float MusicVolume => preferences != null ? preferences.musicVolume : 1f;
    public float EffectsVolume => preferences != null ? preferences.effectsVolume : 1f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Install()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "TitleScene"
            && scene.name != "GameScene"
            && scene.name != "Night2Scene"
            && scene.name != "Night3Scene")
        {
            return;
        }

        if (Object.FindFirstObjectByType<MetaMenuController>() != null)
        {
            return;
        }

        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas != null)
        {
            canvas.gameObject.AddComponent<MetaMenuController>();
        }
    }

    private void Start()
    {
        gameplayMode = SceneManager.GetActiveScene().name != "TitleScene";
        gameNight = gameplayMode ? NightController.Instance : null;
        store = new LocalStore();
        store.LoadPreferences(out preferences);
        store.LoadProgress(out progress);
        if (gameplayMode)
        {
            BuildGameplayUi();
        }
        else
        {
            BuildUi();
        }

        ApplyAudio();
    }

    public void ShowChooseNight()
    {
        HidePanels();
        if (store != null)
        {
            store.LoadProgress(out progress);
        }

        RefreshChooseNight();
        if (chooseNightPanel != null)
        {
            chooseNightPanel.SetActive(true);
        }
    }

    public void ShowSettings()
    {
        HidePanels();
        if (gameplayMode && gameNight != null && !gameNight.IsPaused)
        {
            gameNight.SetPaused(true);
            pausedBySettings = true;
        }

        SyncSliders();
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
    }

    public void ShowRecords()
    {
        HidePanels();
        if (store != null)
        {
            store.LoadProgress(out progress);
        }

        if (recordsText != null)
        {
            recordsText.text = RecordsSummary.Build(progress ?? new ProgressData());
        }

        if (recordsPanel != null)
        {
            recordsPanel.SetActive(true);
        }
    }

    public void HidePanels()
    {
        if (chooseNightPanel != null) chooseNightPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (recordsPanel != null) recordsPanel.SetActive(false);

        if (pausedBySettings && gameNight != null)
        {
            pausedBySettings = false;
            gameNight.SetPaused(false);
        }
    }

    private void BuildGameplayUi()
    {
        Canvas canvas = GetComponent<Canvas>();
        if (canvas == null)
        {
            canvas = Object.FindFirstObjectByType<Canvas>();
        }

        if (canvas == null)
        {
            return;
        }

        Transform root = canvas.transform;
        Button settingsButton = CreateButton(root, "GameplaySettingsButton", "Settings",
            new Vector2(1f, 1f), new Vector2(-80f, -46f), new Vector2(130f, 40f));
        settingsButton.onClick.AddListener(ShowSettings);

        settingsPanel = CreatePanel(root, "SettingsPanel");
        BuildSettings(settingsPanel.transform);
        settingsPanel.SetActive(false);
    }

    private void BuildUi()
    {
        Canvas canvas = GetComponent<Canvas>();
        if (canvas == null)
        {
            canvas = Object.FindFirstObjectByType<Canvas>();
        }

        if (canvas == null)
        {
            return;
        }

        Transform root = canvas.transform;

        Button chooseNightButton = CreateButton(root, "ChooseNightButton", "Choose Night",
            new Vector2(0.5f, 0f), new Vector2(0f, 92f), new Vector2(200f, 42f));
        chooseNightButton.onClick.AddListener(ShowChooseNight);

        Button settingsButton = CreateButton(root, "SettingsButton", "Settings",
            new Vector2(0.5f, 0f), new Vector2(-100f, 42f), new Vector2(160f, 42f));
        settingsButton.onClick.AddListener(ShowSettings);

        Button recordsButton = CreateButton(root, "RecordsButton", "Records",
            new Vector2(0.5f, 0f), new Vector2(100f, 42f), new Vector2(160f, 42f));
        recordsButton.onClick.AddListener(ShowRecords);

        chooseNightPanel = CreatePanel(root, "ChooseNightPanel");
        BuildChooseNight(chooseNightPanel.transform);
        chooseNightPanel.SetActive(false);

        settingsPanel = CreatePanel(root, "SettingsPanel");
        BuildSettings(settingsPanel.transform);
        settingsPanel.SetActive(false);

        recordsPanel = CreatePanel(root, "RecordsPanel");
        BuildRecords(recordsPanel.transform);
        recordsPanel.SetActive(false);
    }

    private void BuildChooseNight(Transform panel)
    {
        RectTransform card = CreateCard(panel, new Vector2(700f, 460f));
        CreateText(card, "Title", "CHOOSE NIGHT", new Vector2(0f, 180f), new Vector2(600f, 40f), 30,
            TextAnchor.MiddleCenter, Color.white);

        string[] titles =
        {
            "Night 1 - Fight Panda",
            "Night 2 - Jumping Panda",
            "Night 3 - Lane Runner"
        };

        for (int i = 0; i < 3; i++)
        {
            int night = i + 1;
            Button button = CreateButton(card, "Night" + night + "Button", titles[i],
                new Vector2(0.5f, 0.5f), new Vector2(0f, 90f - i * 70f), new Vector2(560f, 56f));
            button.onClick.AddListener(() => LoadNight(night));
            nightButtons[i] = button;
        }

        Button back = CreateButton(card, "ChooseNightBack", "Back", new Vector2(0.5f, 0f),
            new Vector2(0f, 54f), new Vector2(160f, 44f));
        back.onClick.AddListener(HidePanels);
    }

    private void RefreshChooseNight()
    {
        int unlocked = progress != null ? Mathf.Clamp(progress.unlockedNight, 1, 3) : 1;
        for (int i = 0; i < nightButtons.Length; i++)
        {
            Button button = nightButtons[i];
            if (button == null)
            {
                continue;
            }

            int night = i + 1;
            bool cleared = progress != null
                && progress.completedNightIds != null
                && System.Array.IndexOf(progress.completedNightIds, night) >= 0;
            string status = cleared ? "Cleared" : unlocked >= night ? "Available" : "Locked";
            button.interactable = unlocked >= night;
            Text label = button.GetComponentInChildren<Text>();
            if (label != null)
            {
                label.text = "Night " + night + " - " + status;
            }
        }
    }

    private void LoadNight(int night)
    {
        int unlocked = progress != null ? Mathf.Clamp(progress.unlockedNight, 1, 3) : 1;
        if (night < 1 || night > 3 || night > unlocked)
        {
            return;
        }

        string[] scenes = { "GameScene", "Night2Scene", "Night3Scene" };
        SceneManager.LoadScene(scenes[night - 1]);
    }

    private void BuildSettings(Transform panel)
    {
        RectTransform card = CreateCard(panel, new Vector2(700f, 460f));
        CreateText(card, "Title", "SETTINGS", new Vector2(0f, 180f), new Vector2(600f, 40f), 30,
            TextAnchor.MiddleCenter, Color.white);

        CreateText(card, "MusicLabel", "Music volume", new Vector2(0f, 100f), new Vector2(600f, 30f), 20,
            TextAnchor.MiddleLeft, new Color(0.85f, 0.9f, 0.95f));
        musicSlider = CreateSlider(card, "MusicSlider", new Vector2(0f, 62f));
        musicSlider.onValueChanged.AddListener(value =>
        {
            preferences.musicVolume = value;
            SavePreferences();
        });

        CreateText(card, "EffectsLabel", "Effects volume", new Vector2(0f, 6f), new Vector2(600f, 30f), 20,
            TextAnchor.MiddleLeft, new Color(0.85f, 0.9f, 0.95f));
        effectsSlider = CreateSlider(card, "EffectsSlider", new Vector2(0f, -32f));
        effectsSlider.onValueChanged.AddListener(value =>
        {
            preferences.effectsVolume = value;
            SavePreferences();
        });

        CreateText(card, "SettingsNote",
            "Preferences are stored on this device.\nSound is required: threat cues are music-only.",
            new Vector2(0f, -100f), new Vector2(600f, 40f), 16,
            TextAnchor.MiddleCenter, new Color(0.6f, 0.66f, 0.72f));

        Button back = CreateButton(card, "SettingsBack", "Back", new Vector2(0.5f, 0f),
            new Vector2(0f, 54f), new Vector2(160f, 44f));
        back.onClick.AddListener(HidePanels);
    }

    private void BuildRecords(Transform panel)
    {
        RectTransform card = CreateCard(panel, new Vector2(700f, 460f));
        CreateText(card, "Title", "RECORDS", new Vector2(0f, 180f), new Vector2(600f, 40f), 30,
            TextAnchor.MiddleCenter, Color.white);

        recordsText = CreateText(card, "RecordsText", "No runs recorded yet.",
            new Vector2(0f, 20f), new Vector2(620f, 320f), 18, TextAnchor.UpperLeft,
            new Color(0.88f, 0.91f, 0.94f));

        Button back = CreateButton(card, "RecordsBack", "Back", new Vector2(0.5f, 0f),
            new Vector2(0f, 54f), new Vector2(160f, 44f));
        back.onClick.AddListener(HidePanels);
    }

    private void SyncSliders()
    {
        if (musicSlider != null) musicSlider.SetValueWithoutNotify(preferences.musicVolume);
        if (effectsSlider != null) effectsSlider.SetValueWithoutNotify(preferences.effectsVolume);
    }

    private void SavePreferences()
    {
        if (store != null)
        {
            store.SavePreferences(preferences);
        }

        ApplyAudio();
    }

    private void ApplyAudio()
    {
        if (AudioManagerScript.Instance == null || preferences == null)
        {
            return;
        }

        AudioManagerScript.Instance.SetMusicVolume(preferences.musicVolume);
        AudioManagerScript.Instance.SetEffectsVolume(preferences.effectsVolume);
    }

    private static GameObject CreatePanel(Transform parent, string name)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.GetComponent<RectTransform>();
        Stretch(rect);
        Image image = panel.GetComponent<Image>();
        image.color = new Color(0.01f, 0.02f, 0.04f, 0.92f);
        image.raycastTarget = true;
        return panel;
    }

    private static RectTransform CreateCard(Transform parent, Vector2 size)
    {
        GameObject card = new GameObject("Card", typeof(RectTransform), typeof(Image));
        card.transform.SetParent(parent, false);
        RectTransform rect = card.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        Image image = card.GetComponent<Image>();
        image.color = new Color(0.055f, 0.075f, 0.105f, 1f);
        image.raycastTarget = true;
        return rect;
    }

    private static Button CreateButton(Transform parent, string name, string label, Vector2 anchor,
        Vector2 position, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = go.GetComponent<Image>();
        image.color = new Color(0.12f, 0.17f, 0.24f, 1f);

        Button button = go.GetComponent<Button>();
        button.targetGraphic = image;
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(0.2f, 0.28f, 0.38f, 1f);
        colors.pressedColor = new Color(0.08f, 0.12f, 0.18f, 1f);
        button.colors = colors;

        Text text = CreateText(rect, "Label", label, Vector2.zero, Vector2.zero, 20,
            TextAnchor.MiddleCenter, Color.white);
        RectTransform textRect = text.rectTransform;
        Stretch(textRect);
        text.raycastTarget = false;
        return button;
    }

    private static Slider CreateSlider(Transform parent, string name, Vector2 position)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Slider));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(600f, 26f);

        Image background = CreateImage(go.transform, "Background", new Color(0.16f, 0.2f, 0.26f, 1f));
        Stretch(background.rectTransform);

        GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(go.transform, false);
        RectTransform fillAreaRect = fillArea.GetComponent<RectTransform>();
        fillAreaRect.anchorMin = new Vector2(0f, 0.25f);
        fillAreaRect.anchorMax = new Vector2(1f, 0.75f);
        fillAreaRect.offsetMin = new Vector2(0f, 0f);
        fillAreaRect.offsetMax = new Vector2(0f, 0f);

        Image fill = CreateImage(fillArea.transform, "Fill", new Color(0.35f, 0.75f, 0.62f, 1f));
        Stretch(fill.rectTransform);

        GameObject handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
        handleArea.transform.SetParent(go.transform, false);
        RectTransform handleAreaRect = handleArea.GetComponent<RectTransform>();
        handleAreaRect.anchorMin = Vector2.zero;
        handleAreaRect.anchorMax = Vector2.one;
        handleAreaRect.offsetMin = Vector2.zero;
        handleAreaRect.offsetMax = Vector2.zero;

        Image handle = CreateImage(handleArea.transform, "Handle", new Color(0.92f, 0.95f, 0.98f, 1f));
        RectTransform handleRect = handle.rectTransform;
        handleRect.sizeDelta = new Vector2(18f, 30f);

        Slider slider = go.GetComponent<Slider>();
        slider.fillRect = fill.rectTransform;
        slider.handleRect = handleRect;
        slider.targetGraphic = handle;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;
        return slider;
    }

    private static Image CreateImage(Transform parent, string name, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Image image = go.GetComponent<Image>();
        image.color = color;
        return image;
    }

    private static Text CreateText(Transform parent, string name, string value, Vector2 position,
        Vector2 size, int fontSize, TextAnchor alignment, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Text text = go.GetComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = color;
        text.raycastTarget = false;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
