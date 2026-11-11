using System;
using System.Collections.Generic;
using System.Text;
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
    private GameObject leaderboardPanel;
    private Text recordsText;
    private InputField nicknameInput;
    private Text guestText;
    private Text leaderboardText;
    private Text leaderboardStatusText;
    private Button registerButton;
    private Button refreshButton;
    private Button submitButton;
    private Button deleteButton;
    private readonly Button[] boardNightButtons = new Button[3];
    private int boardNight = 1;
    private bool deleteArmed;
    private bool busy;
    private LeaderboardClient leaderboardClient;
    private GuestSessionData guestSession;
    private Slider musicSlider;
    private Slider effectsSlider;
    private readonly Button[] nightButtons = new Button[3];
    private NightController gameNight;
    private bool gameplayMode;
    private bool pausedBySettings;

    public bool ChooseNightVisible => chooseNightPanel != null && chooseNightPanel.activeSelf;
    public bool SettingsVisible => settingsPanel != null && settingsPanel.activeSelf;
    public bool RecordsVisible => recordsPanel != null && recordsPanel.activeSelf;
    public bool LeaderboardVisible => leaderboardPanel != null && leaderboardPanel.activeSelf;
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

        if (UnityEngine.Object.FindFirstObjectByType<MetaMenuController>() != null)
        {
            return;
        }

        Canvas canvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();
        if (canvas != null)
        {
            canvas.gameObject.AddComponent<MetaMenuController>();
        }
    }

    private void Start()
    {
        gameplayMode = SceneManager.GetActiveScene().name != "TitleScene";
        gameNight = gameplayMode ? NightController.Instance : null;
        leaderboardClient = new LeaderboardClient();
        guestSession = GuestSession.Load();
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

    public void ShowLeaderboard()
    {
        HidePanels();
        if (store != null)
        {
            store.LoadProgress(out progress);
        }

        guestSession = GuestSession.Load();
        deleteArmed = false;
        RenderLeaderboard();
        if (leaderboardPanel != null)
        {
            leaderboardPanel.SetActive(true);
        }
    }

    public void HidePanels()
    {
        if (chooseNightPanel != null) chooseNightPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (recordsPanel != null) recordsPanel.SetActive(false);
        if (leaderboardPanel != null) leaderboardPanel.SetActive(false);
        deleteArmed = false;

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
            canvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();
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
            canvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();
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

        Button leaderboardButton = CreateButton(root, "LeaderboardButton", "Leaderboard",
            new Vector2(0.5f, 0f), new Vector2(0f, 142f), new Vector2(200f, 42f));
        leaderboardButton.onClick.AddListener(ShowLeaderboard);

        chooseNightPanel = CreatePanel(root, "ChooseNightPanel");
        BuildChooseNight(chooseNightPanel.transform);
        chooseNightPanel.SetActive(false);

        settingsPanel = CreatePanel(root, "SettingsPanel");
        BuildSettings(settingsPanel.transform);
        settingsPanel.SetActive(false);

        recordsPanel = CreatePanel(root, "RecordsPanel");
        BuildRecords(recordsPanel.transform);
        recordsPanel.SetActive(false);

        leaderboardPanel = CreatePanel(root, "LeaderboardPanel");
        BuildLeaderboard(leaderboardPanel.transform);
        leaderboardPanel.SetActive(false);
    }


    private void BuildLeaderboard(Transform panel)
    {
        RectTransform card = CreateCard(panel, new Vector2(780f, 600f));
        CreateText(card, "Title", "LEADERBOARD", new Vector2(0f, 260f), new Vector2(700f, 40f), 30,
            TextAnchor.MiddleCenter, Color.white);

        for (int i = 0; i < 3; i++)
        {
            int night = i + 1;
            Button button = CreateButton(card, "BoardNight" + night + "Button", "Night " + night,
                new Vector2(0.5f, 0.5f), new Vector2(-150f + i * 150f, 205f), new Vector2(120f, 34f));
            button.onClick.AddListener(() => SelectBoardNight(night));
            boardNightButtons[i] = button;
        }

        nicknameInput = CreateInputField(card, "NicknameInput", new Vector2(-80f, 148f),
            new Vector2(380f, 42f), "Nickname (3-16)");
        registerButton = CreateButton(card, "RegisterButton", "Register", new Vector2(0.5f, 0.5f),
            new Vector2(250f, 148f), new Vector2(150f, 42f));
        registerButton.onClick.AddListener(OnRegisterClicked);

        guestText = CreateText(card, "GuestText", "No guest registered.", new Vector2(0f, 102f),
            new Vector2(700f, 30f), 18, TextAnchor.MiddleCenter, new Color(0.85f, 0.9f, 0.95f));

        leaderboardText = CreateText(card, "LeaderboardText", "Press Refresh to load the board.",
            new Vector2(0f, -35f), new Vector2(700f, 210f), 16, TextAnchor.UpperLeft,
            new Color(0.88f, 0.91f, 0.94f));

        leaderboardStatusText = CreateText(card, "LeaderboardStatus", "", new Vector2(0f, -160f),
            new Vector2(720f, 36f), 16, TextAnchor.MiddleCenter, new Color(0.72f, 0.78f, 0.84f));

        refreshButton = CreateButton(card, "RefreshButton", "Refresh", new Vector2(0.5f, 0.5f),
            new Vector2(-270f, -235f), new Vector2(150f, 42f));
        refreshButton.onClick.AddListener(OnRefreshClicked);
        submitButton = CreateButton(card, "SubmitButton", "Submit", new Vector2(0.5f, 0.5f),
            new Vector2(-90f, -235f), new Vector2(150f, 42f));
        submitButton.onClick.AddListener(OnSubmitClicked);
        deleteButton = CreateButton(card, "DeleteButton", "Delete guest", new Vector2(0.5f, 0.5f),
            new Vector2(90f, -235f), new Vector2(150f, 42f));
        deleteButton.onClick.AddListener(OnDeleteClicked);
        Button back = CreateButton(card, "LeaderboardBack", "Back", new Vector2(0.5f, 0.5f),
            new Vector2(270f, -235f), new Vector2(150f, 42f));
        back.onClick.AddListener(HidePanels);
    }

    private void SelectBoardNight(int night)
    {
        boardNight = Mathf.Clamp(night, 1, 3);
        RenderLeaderboard();
    }

    private void RenderLeaderboard()
    {
        bool registered = guestSession != null && guestSession.IsRegistered;
        if (nicknameInput != null) nicknameInput.gameObject.SetActive(!registered);
        if (registerButton != null) registerButton.gameObject.SetActive(!registered);
        if (guestText != null)
        {
            guestText.text = registered
                ? "Guest: " + guestSession.nickname
                : "No guest registered. Choose a nickname.";
        }

        if (deleteButton != null)
        {
            Text label = deleteButton.GetComponentInChildren<Text>();
            if (label != null)
            {
                label.text = deleteArmed ? "Confirm delete" : "Delete guest";
            }
        }

        UpdateButtons();
        RenderBoard();
    }

    private void UpdateButtons()
    {
        bool registered = guestSession != null && guestSession.IsRegistered;
        RunSubmission lastVictory = progress != null ? progress.lastVictory : null;
        string pendingStatus = lastVictory != null ? FindPendingStatus(lastVictory.runId) : null;
        bool canSubmit = registered
            && lastVictory != null
            && pendingStatus != PendingSubmission.Sent;

        if (registerButton != null) registerButton.interactable = !busy;
        if (refreshButton != null) refreshButton.interactable = !busy;
        if (submitButton != null) submitButton.interactable = !busy && canSubmit;
        if (deleteButton != null) deleteButton.interactable = !busy && registered;
    }

    private void RenderBoard()
    {
        if (leaderboardText == null)
        {
            return;
        }

        LeaderboardCache cache = progress != null ? progress.leaderboardCache : null;
        if (cache == null || cache.nightId != boardNight)
        {
            leaderboardText.text = "No saved board for Night " + boardNight + ". Press Refresh.";
            return;
        }

        StringBuilder builder = new StringBuilder(512);
        builder.Append("Night ").Append(boardNight).Append(" - cached ").Append(FormatUtc(cache.fetchedAtUtc)).AppendLine();
        LeaderboardEntry[] entries = cache.entries ?? Array.Empty<LeaderboardEntry>();
        if (entries.Length == 0)
        {
            builder.AppendLine("No entries yet.");
        }
        else
        {
            for (int i = 0; i < 10 && i < entries.Length; i++)
            {
                builder.Append(FormatBoardEntry(entries[i]).PadRight(34));
                int right = i + 10;
                if (right < entries.Length)
                {
                    builder.Append(FormatBoardEntry(entries[right]));
                }

                builder.AppendLine();
            }
        }

        leaderboardText.text = builder.ToString();
    }


    private static string FormatBoardEntry(LeaderboardEntry entry)
    {
        return entry.rank + ". " + entry.nickname + "  " + RecordsSummary.FormatTime(entry.elapsedMs);
    }

    private void OnRegisterClicked()
    {
        if (busy || leaderboardClient == null)
        {
            return;
        }

        string nickname = nicknameInput != null ? nicknameInput.text.Trim() : string.Empty;
        if (nickname.Length < 3 || nickname.Length > 16)
        {
            SetStatus("Use 3-16 ASCII letters, digits or underscores.");
            return;
        }

        SetBusy(true);
        SetStatus("Registering...");
        StartCoroutine(leaderboardClient.RegisterGuest(nickname, result =>
        {
            SetBusy(false);
            if (result.Success && result.Value != null && !string.IsNullOrEmpty(result.Value.bearerToken))
            {
                guestSession = new GuestSessionData
                {
                    guestId = result.Value.guestId,
                    nickname = result.Value.nickname,
                    bearerToken = result.Value.bearerToken
                };
                GuestSession.Save(guestSession);
                SetStatus("Registered as " + guestSession.nickname + ".");
            }
            else
            {
                SetStatus("Registration failed: " + Describe(result));
            }

            RenderLeaderboard();
        }));
    }

    private void OnRefreshClicked()
    {
        if (busy || leaderboardClient == null)
        {
            return;
        }

        SetBusy(true);
        SetStatus("Loading Night " + boardNight + "...");
        StartCoroutine(leaderboardClient.FetchLeaderboard(boardNight, "standard-v4", 20, result =>
        {
            SetBusy(false);
            if (result.Success && result.Value != null)
            {
                progress.leaderboardCache = new LeaderboardCache
                {
                    nightId = result.Value.nightId,
                    rulesVersion = result.Value.rulesVersion,
                    fetchedAtUtc = result.Value.fetchedAtUtc,
                    entries = result.Value.entries ?? Array.Empty<LeaderboardEntry>()
                };
                SaveProgress();
                SetStatus("Board updated.");
            }
            else if (progress.leaderboardCache != null && progress.leaderboardCache.nightId == boardNight)
            {
                SetStatus("Offline board shown. " + Describe(result));
            }
            else
            {
                SetStatus("Board unavailable: " + Describe(result));
            }

            RenderLeaderboard();
        }));
    }

    private void OnSubmitClicked()
    {
        if (busy || leaderboardClient == null || guestSession == null || !guestSession.IsRegistered)
        {
            SetStatus("Register a guest before submitting.");
            return;
        }

        RunSubmission submission = progress != null ? progress.lastVictory : null;
        if (submission == null)
        {
            SetStatus("Win a night before submitting.");
            return;
        }

        PendingSubmission pending = FindPending(submission.runId);
        if (pending != null && pending.status == PendingSubmission.Sent)
        {
            SetStatus("This run is already submitted.");
            return;
        }

        if (pending == null)
        {
            pending = new PendingSubmission { submission = submission };
            List<PendingSubmission> list = new List<PendingSubmission>(
                progress.pendingSubmissions ?? Array.Empty<PendingSubmission>());
            list.Add(pending);
            progress.pendingSubmissions = list.ToArray();
        }

        pending.status = PendingSubmission.Pending;
        pending.updatedAtUtc = UtcNow();
        if (!SaveProgress())
        {
            SetStatus("Could not save the pending submission. Retry.");
            return;
        }

        SetBusy(true);
        SetStatus("Submitting...");
        StartCoroutine(leaderboardClient.SubmitRun(submission, guestSession.bearerToken, result =>
        {
            SetBusy(false);
            if (result.Success)
            {
                pending.status = PendingSubmission.Sent;
                pending.rejectionCode = null;
                SetStatus("Submitted.");
            }
            else if (result.StatusCode == 401)
            {
                SetStatus("Guest identity rejected. Delete and register again.");
            }
            else if (result.StatusCode == 400 || result.StatusCode == 409 || result.StatusCode == 422)
            {
                pending.status = PendingSubmission.Rejected;
                pending.rejectionCode = result.ErrorCode;
                SetStatus("Rejected: " + Describe(result));
            }
            else
            {
                pending.status = PendingSubmission.Pending;
                SetStatus("Pending: " + Describe(result));
            }

            pending.updatedAtUtc = UtcNow();
            SaveProgress();
            RenderLeaderboard();
        }));
    }

    private void OnDeleteClicked()
    {
        if (busy || leaderboardClient == null || guestSession == null || !guestSession.IsRegistered)
        {
            return;
        }

        if (!deleteArmed)
        {
            deleteArmed = true;
            SetStatus("Press Delete again to confirm. Local progress stays.");
            RenderLeaderboard();
            return;
        }

        if (string.IsNullOrEmpty(guestSession.deletionId))
        {
            guestSession.deletionId = Guid.NewGuid().ToString();
            GuestSession.Save(guestSession);
        }

        string deletionId = guestSession.deletionId;
        SetBusy(true);
        SetStatus("Deleting...");
        StartCoroutine(leaderboardClient.DeleteGuest(deletionId, guestSession.bearerToken, result =>
        {
            SetBusy(false);
            if (result.Success)
            {
                GuestSession.Clear();
                guestSession = new GuestSessionData();
                deleteArmed = false;
                SetStatus("Guest deleted. Local progress stays on this device.");
            }
            else
            {
                SetStatus("Delete failed: " + Describe(result) + " Press Delete to retry.");
            }

            RenderLeaderboard();
        }));
    }

    private bool SaveProgress()
    {
        if (store == null || progress == null)
        {
            return false;
        }

        return store.SaveProgress(progress) == SaveStatus.Saved;
    }

    private PendingSubmission FindPending(string runId)
    {
        if (progress == null || progress.pendingSubmissions == null || string.IsNullOrEmpty(runId))
        {
            return null;
        }

        foreach (PendingSubmission pending in progress.pendingSubmissions)
        {
            if (pending != null && pending.submission != null && pending.submission.runId == runId)
            {
                return pending;
            }
        }

        return null;
    }

    private string FindPendingStatus(string runId)
    {
        PendingSubmission pending = FindPending(runId);
        return pending != null ? pending.status : null;
    }

    private void SetBusy(bool value)
    {
        busy = value;
        UpdateButtons();
    }

    private void SetStatus(string message)
    {
        if (leaderboardStatusText != null)
        {
            leaderboardStatusText.text = message;
        }
    }

    private static string Describe<T>(ApiResult<T> result)
    {
        if (!string.IsNullOrEmpty(result.Message))
        {
            return result.Message;
        }

        return string.IsNullOrEmpty(result.ErrorCode) ? "HTTP " + result.StatusCode : result.ErrorCode;
    }

    private static string UtcNow()
    {
        return DateTime.UtcNow.ToString("o");
    }

    private static string FormatUtc(string value)
    {
        if (DateTime.TryParse(value, out DateTime parsed))
        {
            return parsed.ToLocalTime().ToString("g");
        }

        return string.IsNullOrEmpty(value) ? "unknown time" : value;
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


    private static InputField CreateInputField(Transform parent, string name, Vector2 position,
        Vector2 size, string placeholder)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(InputField));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = go.GetComponent<Image>();
        image.color = new Color(0.1f, 0.13f, 0.18f, 1f);

        InputField input = go.GetComponent<InputField>();
        input.lineType = InputField.LineType.SingleLine;
        input.characterLimit = 16;

        Text text = CreateText(rect, "Text", "", Vector2.zero, Vector2.zero, 18,
            TextAnchor.MiddleLeft, Color.white);
        RectTransform textRect = text.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(12f, 6f);
        textRect.offsetMax = new Vector2(-12f, -6f);

        Text hint = CreateText(rect, "Placeholder", placeholder, Vector2.zero, Vector2.zero, 18,
            TextAnchor.MiddleLeft, new Color(0.5f, 0.56f, 0.62f));
        RectTransform hintRect = hint.rectTransform;
        hintRect.anchorMin = Vector2.zero;
        hintRect.anchorMax = Vector2.one;
        hintRect.offsetMin = new Vector2(12f, 6f);
        hintRect.offsetMax = new Vector2(-12f, -6f);

        input.textComponent = text;
        input.placeholder = hint;
        return input;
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
