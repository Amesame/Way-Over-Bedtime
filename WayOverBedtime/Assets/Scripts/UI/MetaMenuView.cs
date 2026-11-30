using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class MetaMenuView : MonoBehaviour
{
    public UiPageView home, chooseNight, settings, records, leaderboard;
    public Button play, choose, settingsAction, recordsAction, leaderboardAction, helpAction;
    public Button[] chapterActions;
    public TMP_Text[] chapterStatus;
    public TMP_Text[] chapterBests;
    public Slider music, effects, textScale;
    public TMP_Text musicValue, effectsValue, textScaleValue;
    public Slider[] mixSliders = System.Array.Empty<Slider>();
    public TMP_Text[] mixValues = System.Array.Empty<TMP_Text>();
    public AudioSource mixPreview;
    public AudioClip[] mixClips;
    public Button reducedMotion, reducedFlash;
    public TMP_Text reducedMotionLabel, reducedFlashLabel;
    public TMP_InputField nickname;
    public TMP_Text guest;
    public TMP_Text[] campaignEntries;
    public UiCampaignEntry[] campaignViews;
    public TMP_Text achievements;
    public RectTransform boardRows, pendingRows, recordRows;
    public Button register, refresh, submit, deleteGuest;
    public Button[] nightTabs;
    public Image[] nightSelection;
    public GameObject emptyHistoryArtwork, emptyRankArtwork, emptySubmissionArtwork;
    public UiSectionTabs boardTabs;
    public TMP_Text rankEmptyTitle, rankEmptyDetail, submissionStatus;
    public PaperLedgerRow ledgerRow;
    public Image[] badgeStamps;
    public TMP_Text[] badgeStates;
    public Image onlineArtwork;
    public Sprite loadingArtwork, offlineArtwork, syncedArtwork;
}
