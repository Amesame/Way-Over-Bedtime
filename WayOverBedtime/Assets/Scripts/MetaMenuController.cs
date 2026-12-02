using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WayOverBedtime.Data;

/// <summary>Meta flow coordinator. Views are authored prefabs; API contracts remain in the data layer.</summary>
public sealed class MetaMenuController : MonoBehaviour
{
    public MetaMenuView view;
    public NightBriefingPresenter guidance;
    private LocalStore store;
    private PreferencesData preferences;
    private ProgressData progress;
    private LeaderboardClient leaderboardClient;
    private GuestSessionData guestSession;
    private LoadStatus progressLoad, preferencesLoad;
    private bool busy;
    private int onlineState;
    private DateTime nextRetryRefresh = DateTime.MaxValue;
    private DateTime requestNotBefore = DateTime.MinValue;
    private float? mixSaveAt;
    private readonly string[] rankingMessages = new string[3];
    private string guestMessage, submissionMessage;
    private const string NicknameHint = "Use 3–16 letters, digits or _.";
    private bool registeringForSubmission;
    private int boardNight = 1;
    private RunSubmission selectedSubmission;
    public static readonly string[] BadgeNames = { "First Night", "Wide Awake" };
    public bool ChooseNightVisible => view.chooseNight.gameObject.activeSelf;
    public bool SettingsVisible => view.settings.gameObject.activeSelf;
    public bool RecordsVisible => view.records.gameObject.activeSelf;
    public bool LeaderboardVisible => view != null && view.leaderboard != null && view.leaderboard.gameObject.activeSelf;
    public float MusicVolume => preferences.musicVolume;
    public float EffectsVolume => preferences.effectsVolume;
    private bool Gameplay => NightController.Instance != null;
    private void Start()
    {
        store = new LocalStore(); preferencesLoad = store.LoadPreferences(out preferences); ReloadProgress();
        leaderboardClient = new LeaderboardClient(); guestSession = GuestSession.Load();
        bool migrated = false;
        foreach (var item in progress.pendingSubmissions ?? Array.Empty<PendingSubmission>())
            if (item != null && string.IsNullOrEmpty(item.guestId))
            { item.guestId = guestSession.IsRegistered ? guestSession.guestId : "unknown-legacy-owner"; migrated = true; }
        if (migrated) store.SaveProgress(progress);
        Bind(); HideAll();
        if (!Gameplay)
        {
            view.home.Show();
            view.play.GetComponentInChildren<TMP_Text>().text = "Choose a night";
            view.play.onClick.AddListener(ShowChooseNight);
            string destination = UiSessionContext.TitleDestination; UiSessionContext.TitleDestination = null;
            if (destination == "ChooseNight") ShowChooseNight();
            if (destination == "Leaderboard")
            {
                selectedSubmission = UiSessionContext.Result?.submission;
                ShowLeaderboard();
                registeringForSubmission = selectedSubmission != null && !guestSession.IsRegistered;
                view.boardTabs.Select(registeringForSubmission ? 1 : 2);
            }
        }
        UiRoot.Apply(preferences); ApplyAudio();
    }
    private void Bind()
    {
        if (view.home != null)
        {
            view.choose.onClick.AddListener(ShowChooseNight); view.settingsAction.onClick.AddListener(ShowSettings);
            view.recordsAction.onClick.AddListener(ShowRecords); view.leaderboardAction.onClick.AddListener(ShowLeaderboard);
            view.helpAction.onClick.AddListener(() => guidance.OpenHelpFrom(view.home));
            for (int i=0;i<3;i++) { int night=i+1; view.chapterActions[i].onClick.AddListener(() => LoadNight(night)); }
            view.chooseNight.back.onClick.AddListener(HidePanels); view.records.back.onClick.AddListener(HidePanels);
            view.leaderboard.back.onClick.AddListener(HidePanels);
            view.register.onClick.AddListener(Register); view.refresh.onClick.AddListener(RefreshBoard);
            view.nickname.onValueChanged.AddListener(NicknameChanged);
            view.submit.onClick.AddListener(() => Submit(selectedSubmission ?? progress.lastVictory));
            view.deleteGuest.onClick.AddListener(() => UiDialog.Confirm(transform,"Delete online guest?",
                "This deletes your remote guest identity and its leaderboard entries. Local campaign progress and records stay on this device.","Delete guest",DeleteGuest));
            for (int i=0;i<3;i++) { int night=i+1; view.nightTabs[i].onClick.AddListener(() => { boardNight=night; RenderBoard(); }); }
        }
        view.settings.back.onClick.AddListener(CloseSettings);
        view.music.onValueChanged.AddListener(value => { preferences.musicVolume=value; SavePreferences(); });
        view.effects.onValueChanged.AddListener(value => { preferences.effectsVolume=value; SavePreferences(); });
        for (int i = 0; i < view.mixSliders.Length; i++)
        {
            int channel = i;
            view.mixSliders[i].onValueChanged.AddListener(value => ChangeMixLevel(channel, value));
        }
        // Text size is fixed; the row is hidden so the setting cannot drift the layout.
        if (view.textScale != null)
        {
            view.textScale.onValueChanged.RemoveAllListeners();
            view.textScale.gameObject.SetActive(false);
            if (view.textScaleValue != null) view.textScaleValue.gameObject.SetActive(false);
            foreach (var name in new[] { "TextScaleCaption", "TextScaleValue", "TextScaleSlider", "TextScaleValueCaption" })
                foreach (var node in view.settings.content.GetComponentsInChildren<Transform>(true))
                    if (node.name == name) node.gameObject.SetActive(false);
        }
        view.reducedMotion.onClick.AddListener(() => { preferences.reducedMotion=!preferences.reducedMotion; SavePreferences(); });
        view.reducedFlash.onClick.AddListener(() => { preferences.reducedFlash=!preferences.reducedFlash; SavePreferences(); });
    }
    private void ReloadProgress() { progressLoad = store.LoadProgress(out progress); }
    private void HideAll()
    {
        view.chooseNight?.Hide(); view.settings.Hide(); view.records?.Hide(); view.leaderboard?.Hide();
    }
    public void HidePanels()
    {
        HideAll();
        if (Gameplay) FindFirstObjectByType<GameUiBinder>()?.ShowPause();
        else view.home.Show();
    }
    private void Open(UiPageView page)
    {
        if (page == view.settings && page.gameObject.activeSelf) return;
        bool fromHome = page == view.settings && view.home != null && view.home.gameObject.activeSelf;
        HideAll();
        if (view.home != null && !fromHome) view.home.Hide();
        if (Gameplay && !NightController.Instance.IsPaused) FindFirstObjectByType<GameUiBinder>()?.ShowPause();
        page.Show();
        if (fromHome)
        {
            var incoming = page.GetComponent<PaperPage>();
            if (incoming != null) incoming.RevealOver(view.home.GetComponent<PaperPage>());
            else view.home.Hide();
        }
        page.status.text = "";
        string storageMessage=StorageMessage();
        if(!string.IsNullOrEmpty(storageMessage)) UiDialog.Notice(transform,"Saved progress",storageMessage);
    }
    private string StorageMessage() => progressLoad == LoadStatus.FutureSchema ? "Newer save preserved. Open it with the latest game version."
        : progressLoad == LoadStatus.RecoveredBackup ? "Recovered your saved progress." : "";
    public void ShowChooseNight()
    {
        ReloadProgress(); Open(view.chooseNight);
        for (int i=0;i<3;i++)
        {
            int night=i+1; bool cleared=Array.IndexOf(progress.completedNightIds ?? Array.Empty<int>(),night)>=0;
            view.chapterActions[i].interactable=true;
            // Midnight card surfaces use warm light lettering in every campaign state.
            view.chapterStatus[i].color=UiTheme.Current.paper;
            view.chapterStatus[i].text = cleared ? "Replay night" : "Play night";
            var best=Array.Find(progress.bestTimes ?? Array.Empty<NightBest>(),item=>item.nightId==night && item.rulesVersion=="standard-v4");
            view.chapterBests[i].text = best == null ? "Best —" : "Best " + RecordsSummary.FormatTime(best.elapsedMs);
            view.chapterActions[i].GetComponentInParent<PaperChapter>()?.Present(true);
        }
    }
    private void LoadNight(int night)
    {
        ReloadProgress(); if (night<1 || night>3) return;
        UiSessionContext.BriefingOrigin = ChooseNightVisible ? "ChooseNight" : null;
        UiSessionContext.NextMode = WayOverBedtime.Core.RunMode.Standard;
        UiSceneTransition.Load(UiSessionContext.SceneForNight(night));
    }
    public void ShowSettings()
    {
        // Help can finish after this controller loaded its copy of the preferences.
        store.LoadPreferences(out var current);
        preferences.tutorialSeen |= current.tutorialSeen;
        Open(view.settings);
        SyncPreferences();
    }
    private void CloseSettings()
    {
        FlushMix();
        view.mixPreview?.Stop();
        var page = view.settings.GetComponent<PaperPage>();
        if (page != null && view.home != null)
            page.CloseOver(view.home.GetComponent<PaperPage>(), HidePanels);
        else if (page != null) page.Close(HidePanels);
        else HidePanels();
    }
    private void SyncPreferences()
    {
        view.music.SetValueWithoutNotify(preferences.musicVolume); view.effects.SetValueWithoutNotify(preferences.effectsVolume);
        if (view.textScale != null) view.textScale.SetValueWithoutNotify(0);
        view.musicValue.text= Mathf.RoundToInt(preferences.musicVolume*100) + "%";
        view.effectsValue.text= Mathf.RoundToInt(preferences.effectsVolume*100) + "%";
        for (int i = 0; i < view.mixSliders.Length; i++)
        {
            view.mixSliders[i].SetValueWithoutNotify(preferences.soundMix[i]);
            view.mixValues[i].text = Mathf.RoundToInt(preferences.soundMix[i] * 100) + "%";
        }
        if (view.textScaleValue != null) view.textScaleValue.text = "100%";
        view.reducedMotionLabel.text=(preferences.reducedMotion ? "On" : "Off");
        view.reducedFlashLabel.text=(preferences.reducedFlash ? "On" : "Off");
        view.reducedMotion.GetComponent<PaperControl>()?.SetSelected(preferences.reducedMotion);
        view.reducedFlash.GetComponent<PaperControl>()?.SetSelected(preferences.reducedFlash);
    }
    private void SavePreferences()
    {
        mixSaveAt = null;
        var saved=store.SavePreferences(preferences);
        view.settings.status.text=saved==SaveStatus.Saved ? "" : saved==SaveStatus.FutureSchemaPreserved ? "Newer preferences preserved. These changes apply only until you leave." : "Preferences not saved. Adjust a setting to retry.";
        UiRoot.Apply(preferences); ApplyAudio(); SyncPreferences();
        if(saved!=SaveStatus.Saved) { UiDialog.Notice(transform,"Settings",view.settings.status.text); view.settings.status.text=""; }
    }
    private void ApplyAudio()
    { AudioManagerScript.Instance?.ApplyPreferences(preferences); }

    private void ChangeMixLevel(int channel, float level)
    {
        preferences.soundMix[channel] = level;
        view.mixValues[channel].text = Mathf.RoundToInt(level * 100) + "%";
        ApplyAudio();
        mixSaveAt = Time.unscaledTime + .25f;
        var preview = view.mixPreview;
        if (!preview.isActiveAndEnabled) return;
        preview.volume = level * (channel == (int)MixChannel.Phone ? preferences.effectsVolume : preferences.musicVolume);
        var clip = view.mixClips[channel];
        if (preview.clip == clip && preview.isPlaying) return;
        preview.clip = clip;
        preview.Play();
        preview.SetScheduledEndTime(AudioSettings.dspTime + Mathf.Min(4f, clip.length));
    }

    private void Update()
    {
        if (LeaderboardVisible && DateTime.UtcNow >= nextRetryRefresh) { nextRetryRefresh = DateTime.MaxValue; RenderBoard(); }
        if (mixSaveAt.HasValue && Time.unscaledTime >= mixSaveAt.Value) FlushMix();
    }

    private void FlushMix()
    {
        if (mixSaveAt.HasValue) SavePreferences();
    }

    private void OnApplicationPause(bool paused)
    {
        if (!paused) return;
        view?.mixPreview?.Stop();
        FlushMix();
    }

    private void OnDisable()
    {
        if (mixSaveAt.HasValue) { store.SavePreferences(preferences); mixSaveAt = null; }
    }
    public void ShowRecords()
    {
        ReloadProgress(); Open(view.records); RenderRecords();
    }
    private void RenderRecords()
    {
        UiFactory.Clear(view.recordRows);
        if (view.emptyHistoryArtwork != null)
            view.emptyHistoryArtwork.SetActive(progress.recentResults == null || progress.recentResults.Length == 0);
        for (int night=1;night<=3;night++)
        {
            var best=Array.Find(progress.bestTimes ?? Array.Empty<NightBest>(),item=>item.nightId==night && item.rulesVersion=="standard-v4");
            bool cleared=Array.IndexOf(progress.completedNightIds ?? Array.Empty<int>(),night)>=0;
            view.campaignViews[night-1].Present(NightBriefingPresenter.Titles[night-1],cleared,true,
                best!=null ? RecordsSummary.FormatTime(best.elapsedMs) : null,night-1);
        }
        var badges = progress.badgeIds ?? Array.Empty<string>();
        if (view.badgeStates != null && view.badgeStates.Length == BadgeNames.Length)
        {
            string[] requirements = { "Clear Night 1", "Clear Nights 1–3" };
            int earnedCount = 0;
            for (int i=0; i<BadgeNames.Length; i++)
            {
                bool earned = Array.IndexOf(badges,BadgeNames[i]) >= 0;
                if (earned) earnedCount++;
                view.badgeStates[i].text = earned ? "Earned" : requirements[i];
                view.badgeStates[i].color = earned ? UiTheme.Production.dawn : UiTheme.Production.agedPaper;
                view.badgeStamps[i].color = earned ? Color.white : new Color(.72f,.78f,.83f,.46f);
            }
            view.achievements.text = earnedCount + " / " + BadgeNames.Length + " earned";
        }
        else view.achievements.text=badges.Length==0 ? "Survive your first night to earn an achievement" : string.Join("   ",badges);

        var results = progress.recentResults ?? Array.Empty<RunRecord>();
        foreach (var result in results)
        {
            string detail = result.outcome == "Victory" ? "Night cleared" :
                result.failureCause == "Obstacle" ? "Hit an obstacle" :
                string.IsNullOrEmpty(result.failureCause) || result.failureCause == "None" ? result.outcome : "Caught by " + result.failureCause;
            Ledger(view.recordRows,"Night " + result.nightId,detail,RecordsSummary.FormatTime(result.elapsedActiveMs),
                result.outcome == "Victory" ? UiTheme.Production.dawn : UiTheme.Production.lamplight);
        }
    }
    public void ShowLeaderboard()
    {
        ReloadProgress();
        var session = GuestSession.Load();
        if (session.guestId != guestSession.guestId || session.IsRegistered != guestSession.IsRegistered)
            guestMessage = null;
        guestSession = session;
        Open(view.leaderboard);
        RenderBoard();
    }
    private void RenderBoard()
    {
        if (view.onlineArtwork != null)
        {
            view.onlineArtwork.gameObject.SetActive(busy || onlineState != 0);
            view.onlineArtwork.sprite = busy ? view.loadingArtwork : onlineState == 2 ? view.offlineArtwork : view.syncedArtwork;
        }
        bool registered=guestSession.IsRegistered;
        view.nickname.interactable = !busy;
        view.nickname.gameObject.SetActive(!registered); view.register.gameObject.SetActive(!registered);
        UpdateGuestCopy();
        view.deleteGuest.gameObject.SetActive(registered);
        view.deleteGuest.interactable=registered && !busy && DateTime.UtcNow >= requestNotBefore; view.register.interactable=!busy && DateTime.UtcNow >= requestNotBefore; view.refresh.interactable=!busy && DateTime.UtcNow >= requestNotBefore;
        var candidate = selectedSubmission ?? progress.lastVictory;
        bool canOffer = candidate != null && FindPending(candidate.runId) == null;
        view.submit.gameObject.SetActive(canOffer);
        view.submit.interactable = !busy && registered && DateTime.UtcNow >= requestNotBefore;
        view.submit.GetComponentInChildren<TMP_Text>(true).text = canOffer ? "Submit Night " + candidate.nightId : "Submit time";
        ShowMessage(view.leaderboard.status,rankingMessages[boardNight-1]);
        string offer = canOffer ? "Night " + candidate.nightId + " · " + RecordsSummary.FormatTime(candidate.elapsedMs) +
            (registered ? " ready to submit." : " · Register on Your guest to submit.") : null;
        ShowMessage(view.submissionStatus,submissionMessage ?? offer);
        for (int i=0;i<3;i++)
        {
            view.nightTabs[i].interactable=!busy && i+1!=boardNight;
            if(view.nightSelection!=null && i<view.nightSelection.Length) view.nightSelection[i].gameObject.SetActive(i+1==boardNight);
        }
        UiFactory.Clear(view.boardRows); UiFactory.Clear(view.pendingRows);
        var cache=progress.GetBoard(boardNight,"standard-v4");
        if (view.emptyRankArtwork != null)
            view.emptyRankArtwork.SetActive(cache == null || cache.nightId != boardNight || cache.entries == null || cache.entries.Length == 0);
        if (view.emptySubmissionArtwork != null)
            view.emptySubmissionArtwork.SetActive(!canOffer && (progress.pendingSubmissions == null || progress.pendingSubmissions.Length == 0));
        bool fetched = cache != null && cache.nightId == boardNight;
        view.rankEmptyTitle.text = fetched ? "No times for Night " + boardNight : "Night " + boardNight + " rankings";
        view.rankEmptyDetail.text = fetched ? "Be the first to submit a finish." : "Refresh to read this night’s times.";
        if (fetched && cache.entries != null && cache.entries.Length > 0)
        {
            Ledger(view.boardRows,"Rank","Player","Time",UiTheme.Production.lamplight,true);
            foreach (var entry in cache.entries)
                Ledger(view.boardRows,entry.rank.ToString(),entry.nickname,RecordsSummary.FormatTime(entry.elapsedMs),
                    UiTheme.Production.paper,true);
            var timestamp = UiFactory.Text(view.boardRows,"Timestamp","Updated " + FormatUtc(cache.fetchedAtUtc),22);
            timestamp.alignment = TextAlignmentOptions.MidlineRight;
            timestamp.color = UiTheme.Production.agedPaper;
        }
        nextRetryRefresh = requestNotBefore > DateTime.UtcNow ? requestNotBefore : DateTime.MaxValue;
        var submissions=progress.pendingSubmissions ?? Array.Empty<PendingSubmission>();
        foreach (var pending in submissions)
        {
            if (pending?.submission==null) continue;
            bool rejected = pending.status == PendingSubmission.Rejected;
            Ledger(view.pendingRows,"Night " + pending.submission.nightId,rejected ? "Result could not be accepted" : pending.status,
                RecordsSummary.FormatTime(pending.submission.elapsedMs), rejected ? UiTheme.Production.error : UiTheme.Production.lamplight);
            if (pending.status==PendingSubmission.Pending)
            {
                var action=UiFactory.Button(view.pendingRows,"RetrySubmission","Retry pending Night " + pending.submission.nightId);
                bool owned = string.IsNullOrEmpty(pending.guestId) || pending.guestId == guestSession.guestId;
                DateTime.TryParse(pending.retryNotBeforeUtc, null, System.Globalization.DateTimeStyles.RoundtripKind, out var retryAt);
                if (retryAt > DateTime.UtcNow && retryAt < nextRetryRefresh) nextRetryRefresh = retryAt;
                action.interactable=registered && !busy && owned && DateTime.UtcNow >= retryAt && DateTime.UtcNow >= requestNotBefore;
                if (!owned) action.GetComponentInChildren<TMP_Text>().text = "Belongs to an earlier guest";
                else if (DateTime.UtcNow < retryAt) action.GetComponentInChildren<TMP_Text>().text = "Retry after " + retryAt.ToLocalTime().ToString("T");
                var captured=pending.submission; action.onClick.AddListener(()=>Submit(captured));
                var remove = UiFactory.Button(view.pendingRows,"RemovePending","Stop retrying Night " + captured.nightId);
                remove.interactable = !busy;
                remove.onClick.AddListener(() => UiDialog.Confirm(transform,"Stop retrying?",
                    "This removes only the local pending item. It does not delete a score already accepted online or your local result.","Remove pending",() => {
                        ReloadProgress(); var items = new List<PendingSubmission>(progress.pendingSubmissions ?? Array.Empty<PendingSubmission>());
                        items.RemoveAll(item => item?.submission?.runId == captured.runId); progress.pendingSubmissions = items.ToArray();
                        SubmissionFeedback(store.SaveProgress(progress)==SaveStatus.Saved ? "Pending item removed." : "Could not save the change. Try again.");
                        ReloadProgress(); RenderBoard();
                    }));
            }
        }
    }
    private void Ledger(RectTransform parent, string title, string detail, string value, Color accent, bool ranking = false)
    {
        if (view.ledgerRow != null)
        {
            Instantiate(view.ledgerRow,parent,false).Present(title,detail,value,ranking,accent);
            return;
        }
        UiFactory.Text(parent,"Entry",title + "    " + detail + "    " + value,24);
    }
    private static void ShowMessage(TMP_Text label,string message)
    {
        label.text = message ?? "";
        label.gameObject.SetActive(!string.IsNullOrEmpty(message));
    }

    private void SetBusy(bool value)
    {
        busy=value;
        RenderBoard();
    }

    private static bool ValidNickname(string name) =>
        System.Text.RegularExpressions.Regex.IsMatch(name,@"^[A-Za-z0-9_]{3,16}$");

    private void NicknameChanged(string value)
    {
        var field = view.nickname.GetComponent<PaintedNameField>();
        if (field != null) field.invalid = guestMessage == NicknameHint && !ValidNickname(value.Trim());
        if (guestMessage != NicknameHint || !ValidNickname(value.Trim())) return;
        guestMessage = null;
        UpdateGuestCopy();
    }

    private void UpdateGuestCopy()
    {
        var field = view.nickname.GetComponent<PaintedNameField>();
        if (field != null) field.invalid = guestMessage == NicknameHint;
        string detail = guestMessage ?? "Your nickname and times are public.";
        view.guest.text = guestSession.IsRegistered ? guestSession.nickname + " · Public guest\n" + detail : detail;
    }

    private void Register()
    {
        if (busy || DateTime.UtcNow < requestNotBefore) return;
        string nickname=view.nickname.text.Trim();
        view.nickname.DeactivateInputField();
        if (!ValidNickname(nickname))
        { guestMessage = NicknameHint; RenderBoard(); return; }
        guestMessage = "Registering guest…"; SetBusy(true);
        StartCoroutine(leaderboardClient.RegisterGuest(nickname,result=>
        {
            SetBusy(false);
            if (result.Success && result.Value!=null && !string.IsNullOrEmpty(result.Value.bearerToken))
            {
                var created = new GuestSessionData { guestId=result.Value.guestId, nickname=result.Value.nickname, bearerToken=result.Value.bearerToken };
                if (!GuestSession.TrySave(created, out var error)) { guestMessage=error; RenderBoard(); return; }
                guestSession=created;
                guestMessage = "Registration complete.";
                if (registeringForSubmission && LeaderboardVisible && view.boardTabs.sections[1].activeSelf)
                    view.boardTabs.Select(2);
                registeringForSubmission = false;
            }
            else { ApplyRetryDelay(result); guestMessage = Describe(result); }
            RenderBoard();
        }));
    }
    private void RefreshBoard()
    {
        if (busy || DateTime.UtcNow < requestNotBefore) return;
        int requestedNight=boardNight;
        rankingMessages[requestedNight-1] = "Fetching Night " + requestedNight + "…"; SetBusy(true);
        StartCoroutine(leaderboardClient.FetchLeaderboard(requestedNight,"standard-v4",20,result=>
        {
            SetBusy(false); ReloadProgress();
            onlineState = result.Success ? 3 : result.Retryable || result.StatusCode == 0 ? 2 : 0;
            if (result.Success && result.Value!=null)
            {
                progress.PutBoard(new LeaderboardCache { nightId=result.Value.nightId,rulesVersion=result.Value.rulesVersion,fetchedAtUtc=result.Value.fetchedAtUtc,entries=result.Value.entries ?? Array.Empty<LeaderboardEntry>() });
                rankingMessages[requestedNight-1] = store.SaveProgress(progress)==SaveStatus.Saved ? null : "Board loaded. Refresh to retry saving the cache.";
            }
            else { ApplyRetryDelay(result); rankingMessages[requestedNight-1] = (progress.GetBoard(requestedNight,"standard-v4")!=null ? "Showing cached times. " : "Board unavailable. ") + Describe(result); }
            RenderBoard();
        }));
    }
    private PendingSubmission FindPending(string runId) => Array.Find(progress.pendingSubmissions ?? Array.Empty<PendingSubmission>(),item=>item?.submission?.runId==runId);
    private void SubmissionFeedback(string message)
    {
        submissionMessage = message;
        ShowMessage(view.submissionStatus,message);
    }
    private void Submit(RunSubmission submission)
    {
        if (busy || submission==null || DateTime.UtcNow < requestNotBefore) return;
        if (submission.mode != "Standard") { SubmissionFeedback("Only Standard victories can be submitted."); return; }
        if (!guestSession.IsRegistered) { SubmissionFeedback("Register a guest before submitting."); return; }
        ReloadProgress(); var pending=FindPending(submission.runId);
        if (pending != null && !string.IsNullOrEmpty(pending.guestId) && pending.guestId != guestSession.guestId)
        { SubmissionFeedback("This pending run belongs to an earlier guest. Play a new run to submit with this guest."); return; }
        if (pending != null && DateTime.TryParse(pending.retryNotBeforeUtc, null, System.Globalization.DateTimeStyles.RoundtripKind, out var retryAt) && DateTime.UtcNow < retryAt)
        { SubmissionFeedback("Please wait until " + retryAt.ToLocalTime().ToString("T") + " before retrying."); return; }
        if (pending?.status==PendingSubmission.Sent) { SubmissionFeedback("Sent\nThis run is already submitted."); return; }
        if (pending?.status==PendingSubmission.Rejected) { SubmissionFeedback("This result was not accepted"); return; }
        if (pending==null)
        {
            int count = Array.FindAll(progress.pendingSubmissions ?? Array.Empty<PendingSubmission>(), item => item != null && item.status == PendingSubmission.Pending).Length;
            if (count >= 20) { SubmissionFeedback("Pending queue full. Retry or remove a pending item before adding another run."); RenderBoard(); return; }
            pending=new PendingSubmission { submission=submission, guestId=guestSession.guestId };
            var list=new List<PendingSubmission>(progress.pendingSubmissions ?? Array.Empty<PendingSubmission>()); list.Add(pending); progress.pendingSubmissions=list.ToArray();
        }
        if (string.IsNullOrEmpty(pending.guestId)) pending.guestId = guestSession.guestId;
        pending.status=PendingSubmission.Pending; pending.updatedAtUtc=UtcNow();
        if (store.SaveProgress(progress)!=SaveStatus.Saved) { SubmissionFeedback("Pending not saved. Nothing uploaded. Use Submit to retry."); return; }
        submissionMessage = "Submitting time…"; SetBusy(true);
        StartCoroutine(leaderboardClient.SubmitRun(submission,guestSession.bearerToken,result=>
        {
            SetBusy(false); ReloadProgress();
            onlineState = result.Success ? 3 : result.Retryable || result.StatusCode == 0 ? 2 : 0;
            var current=FindPending(submission.runId);
            if (current==null) { SubmissionFeedback("Submission status could not be saved. Please retry."); RenderBoard(); return; }
            if (result.Success) { current.status=PendingSubmission.Sent; current.rejectionCode=null; SubmissionFeedback("Sent\nLocal progress stays saved."); }
            else if (result.StatusCode==401) { SubmissionFeedback("Guest identity rejected."); OfferGuestReplacement(); }
            else if (result.StatusCode==400 || result.StatusCode==409 || result.StatusCode==422)
            { current.status=PendingSubmission.Rejected; current.rejectionCode=result.ErrorCode; SubmissionFeedback("Rejected\n" + Describe(result)); }
            else { ApplyRetryDelay(result); current.retryNotBeforeUtc = requestNotBefore > DateTime.UtcNow ? requestNotBefore.ToString("o") : null; current.status=PendingSubmission.Pending; SubmissionFeedback("Pending\n" + Describe(result) + " Retry this result below."); }
            current.updatedAtUtc=UtcNow();
            if (store.SaveProgress(progress)!=SaveStatus.Saved) SubmissionFeedback("Submission status not saved. Please retry.");
            RenderBoard();
        }));
    }
    private void DeleteGuest()
    {
        if (busy || !guestSession.IsRegistered || DateTime.UtcNow < requestNotBefore) return;
        if (string.IsNullOrEmpty(guestSession.deletionId)) guestSession.deletionId=Guid.NewGuid().ToString();
        if (!GuestSession.TrySave(guestSession,out var error)) { guestMessage=error; RenderBoard(); return; }
        guestMessage = "Deleting online guest…"; SetBusy(true);
        StartCoroutine(leaderboardClient.DeleteGuest(guestSession.deletionId,guestSession.bearerToken,result=>
        {
            SetBusy(false);
            if (result.Success) {
                if (!DetachGuestRuns(true)) { guestMessage="Guest deleted remotely. Retry deletion to finish local cleanup."; RenderBoard(); return; }
                GuestSession.Clear(); guestSession=new GuestSessionData(); guestMessage = "Guest deleted. Your local campaign is saved.";
            }
            else { ApplyRetryDelay(result); guestMessage = "Delete failed. " + Describe(result); if (result.StatusCode==401) OfferGuestReplacement(); }
            RenderBoard();
        }));
    }
    private bool DetachGuestRuns(bool clearBoards)
    {
        ReloadProgress();
        foreach (var item in progress.pendingSubmissions ?? Array.Empty<PendingSubmission>())
            if (item != null && string.IsNullOrEmpty(item.guestId)) item.guestId = guestSession.guestId;
        if (clearBoards) { progress.leaderboardCache=null; progress.leaderboardCaches=Array.Empty<LeaderboardCache>(); }
        return store.SaveProgress(progress)==SaveStatus.Saved;
    }
    private void OfferGuestReplacement()
    {
        UiDialog.Confirm(transform,"Replace rejected guest?",
            "A new guest cannot delete or retry the earlier guest's public scores. Local progress stays. Earlier pending runs remain attached to their owner.","Replace guest",() => {
                if (!DetachGuestRuns(false)) { guestMessage="Could not preserve pending ownership. Retry later."; RenderBoard(); return; }
                GuestSession.Clear(); guestSession=new GuestSessionData(); guestMessage="Register a new guest to submit new runs.";
                registeringForSubmission=false; selectedSubmission=null; RenderBoard(); view.boardTabs.Select(1);
            });
    }
    private void ApplyRetryDelay<T>(ApiResult<T> result)
    {
        if (result.StatusCode==429) requestNotBefore=DateTime.UtcNow.AddSeconds(Math.Max(1,result.RetryAfterSeconds));
    }
    private static string Describe<T>(ApiResult<T> result)
    {
        if(result.StatusCode==0) return "Check your connection and try again.";
        if(result.StatusCode==401) return "Your guest session has expired.";
        if((result.ErrorCode ?? "").Contains("NICKNAME")) return "Try a different nickname.";
        if(result.StatusCode==400 || result.StatusCode==409 || result.StatusCode==422) return "This request could not be accepted.";
        return "Please try again shortly.";
    }

    private static string UtcNow() => DateTime.UtcNow.ToString("o");
    private static string FormatUtc(string value) => DateTime.TryParse(value,out var date) ? date.ToLocalTime().ToString("g") : value ?? "unknown time";
}
