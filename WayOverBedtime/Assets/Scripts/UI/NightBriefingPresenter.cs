using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using WayOverBedtime.Data;

public sealed class NightBriefingPresenter : MonoBehaviour
{
    public UiPageView briefing;
    public UiPageView help;
    public TMP_Text pageCounter;
    public Image lessonIllustration;
    public Image[] playingMarks;
    public Sprite[] lessonPlates;
    public Sprite[] objectivePlates;
    public Button[] musicExamples;
    public AudioClip[] motifs;
    public Sprite[] gameArt;
    private int page;
    private Action returnFromHelp;
    private AudioSource exampleSource;
    private UiPageView origin;
    private GameObject priorSelection;
    private int playingExample = -1;
    private static readonly string[] CueNames = { "Normal", "Mother", "Father", "Shadow" };
    private static readonly MixChannel[] ThreatExamples = { MixChannel.Mother, MixChannel.Father, MixChannel.Shadow };
    public static readonly string[] Titles = { "Past Bedtime", "Something in the Room", "One Last Game" };
    public static readonly string[] Games = { "Fight Panda", "Jumping Panda", "Panda Lane Runner" };
    public static readonly string[] Objectives = { "Land 60 hits. Tap once per second.", "Clear 100 obstacles. Tap to jump after landing.", "Pass 50 rows. Tap either half to move one lane." };
    private static readonly string[] HelpTitles = { "The forbidden phone", "Pretend to be asleep", "Keep your eyes open" };
    private static readonly string[] HelpCopy = {
        "Swipe up from below the top edge. Tap the glass to play.\nSwipe down to hide it. Play freezes with your phone hidden or eyes closed.",
        "Hide the phone. Hold two fingers to close your eyes.\nMother: wait for normal music. Father: hold through his false exit until his second cue ends.",
        "Hear Shadow on Night 3? Hide the phone. Keep your eyes open.\nHold Flashlight for two full seconds. A second finger closes your eyes and cancels defence."
    };
    private void Awake()
    {
        exampleSource = gameObject.AddComponent<AudioSource>(); exampleSource.playOnAwake = false;
        for (int i=0;i<musicExamples.Length;i++) { int index=i; SetCueLabel(index, false); musicExamples[i].onClick.AddListener(() => PlayExample(index)); }
        help.primary.onClick.AddListener(NextPage);
        help.back.onClick.AddListener(PreviousPage);
        if (briefing != null)
        {
            briefing.primary.onClick.AddListener(StartRun);
            if (briefing.back != null) briefing.back.onClick.AddListener(ReturnBeforeNight);
            briefing.secondary.onClick.AddListener(() => OpenHelpFrom(briefing));
            var view = briefing.GetComponent<NightBriefingView>();
        }
    }
    private void Start()
    {
        if (NightController.Instance == null || briefing == null) return;
        int night = NightController.Instance.NightId - 1;
        briefing.title.text = Titles[night];
        briefing.kicker.text="NIGHT " + (night+1).ToString("00");
        briefing.description.text = Games[night] + "\n" + Objectives[night];
        var view = briefing.GetComponent<NightBriefingView>();
        view.ShowThreats(night);
        // Threat rows carry the per-threat response; this line is the rule that applies to all of them.
        view.controls.text = night == 2
            ? "A second finger closes your eyes and cancels defence."
            : "Hide phone or close eyes to pause play.";
        briefing.status.text="Sound required";
        // The enlarged briefing pages carry the same content as the illustrated layout.
        var large = briefing.GetComponentInChildren<BriefingPages>(true);
        if (large != null)
        {
            large.game = Games[night]; large.objective = Objectives[night]; large.rule = view.controls.text;
            large.names = NightBriefingView.ThreatNames; large.actions = NightBriefingView.ThreatActions;
            large.poses = view.threatRows.Where(row => row != null && row.pose != null).Select(row => row.pose.sprite).ToArray();
            large.overviewPlate = objectivePlates != null && night < objectivePlates.Length ? objectivePlates[night] : gameArt[night];
            large.Show(0);
        }
        briefing.illustration.sprite = objectivePlates != null && night < objectivePlates.Length
            ? objectivePlates[night] : gameArt[night];
        briefing.Show();
        new LocalStore().LoadPreferences(out var preferences);
    }
    public void ShowHelp(Action onReturn)
    {
        var menu = FindFirstObjectByType<MetaMenuController>();
        OpenHelpFrom(briefing != null ? briefing : menu?.view.home, onReturn);
    }

    public void OpenHelpFrom(UiPageView source, Action onReturn = null)
    {
        if (help.gameObject.activeInHierarchy) return;
        priorSelection = EventSystem.current?.currentSelectedGameObject;
        origin = source;
        returnFromHelp = onReturn;
        origin?.Hide();
        transform.SetAsLastSibling();
        page = 0;
        RenderPage();
        help.Show();
        UiInputGate.CancelContacts();
        EventSystem.current?.SetSelectedGameObject(help.primary.gameObject);
    }

    private void RenderPage()
    {
        help.title.text = HelpTitles[page]; help.description.text = HelpCopy[page];
        pageCounter.text = (page+1) + " / 3";
        if (lessonIllustration != null && lessonPlates != null && page < lessonPlates.Length)
        {
            lessonIllustration.sprite = lessonPlates[page];
            // One illustration per lesson; the frame follows the plate instead of cropping it.
            if (lessonIllustration.TryGetComponent<AspectRatioFitter>(out var fit))
                fit.aspectRatio = lessonPlates[page].rect.width / lessonPlates[page].rect.height;
        }
        var scroll = help.description.GetComponentInParent<ScrollRect>(true);
        if (scroll != null) { scroll.StopMovement(); scroll.verticalNormalizedPosition = 1; }
        for (int i=0;i<musicExamples.Length;i++) musicExamples[i].gameObject.SetActive(page==0 ? i==0 : page==1 ? i==1 || i==2 : i==3);
        help.primary.GetComponentInChildren<TMP_Text>().text = page == 2 ? "Finish" : "Next";
    }
    private void PreviousPage()
    {
        StopExamples();
        if (page == 0) { CloseHelp(); return; }
        page--;
        RenderPage();
    }

    private void NextPage()
    {
        StopExamples();
        if (page < HelpTitles.Length - 1)
        {
            page++;
            RenderPage();
            return;
        }
        var store = new LocalStore();
        store.LoadPreferences(out var preferences);
        preferences.tutorialSeen = true;
        if (store.SavePreferences(preferences) != SaveStatus.Saved && briefing != null)
            briefing.status.text = "Help preference could not be saved. You can still start the night.";
        CloseHelp();
    }

    public void CloseHelp()
    {
        if (!help.gameObject.activeSelf) return;
        StopExamples();
        help.Hide();
        UiInputGate.CancelContacts();
        origin?.Show();
        origin = null;
        var completed = returnFromHelp;
        returnFromHelp = null;
        completed?.Invoke();
        if (priorSelection != null && priorSelection.activeInHierarchy)
            EventSystem.current?.SetSelectedGameObject(priorSelection);
        priorSelection = null;
    }

    private void ReturnBeforeNight()
    {
        UiSessionContext.TitleDestination = UiSessionContext.BriefingOrigin;
        UiSceneTransition.Load("TitleScene");
    }

    private void StartRun()
    {
        if (help.gameObject.activeInHierarchy) return;
        StopExamples();
        briefing.Hide();
        UiInputGate.CancelContacts();
        NightController.Instance?.StartNight();
    }

    public void StopExamples()
    {
        if (exampleSource != null) exampleSource.Stop();
        if (playingExample < 0) return;
        SetCueLabel(playingExample, false);
        playingExample = -1;
    }

    private void SetCueLabel(int index, bool playing)
    {
        var label = musicExamples[index].GetComponentInChildren<TMP_Text>(true);
        // The playing stroke carries the state; the caption stays one short word.
        label.text = CueNames[index];
        if (playingMarks != null && index < playingMarks.Length)
            playingMarks[index].gameObject.SetActive(playing);
    }

    private void Update()
    {
        if (playingExample >= 0 && !exampleSource.isPlaying) StopExamples();
    }

    private void PlayExample(int index)
    {
        if (NightController.Instance != null && !NightController.Instance.IsPaused &&
            NightController.Instance.Phase != WayOverBedtime.Core.NightPhase.Menu) return;
        bool stop = playingExample == index;
        StopExamples();
        if (stop) return;
        new LocalStore().LoadPreferences(out var preferences);
        exampleSource.volume = preferences.musicVolume * (index == 0 ? 1f : preferences.soundMix[(int)ThreatExamples[index - 1]]);
        exampleSource.clip = motifs[index];
        exampleSource.Play();
        playingExample = index;
        SetCueLabel(index, true);
    }

    private void OnDisable() { StopExamples(); }
    private void OnApplicationFocus(bool focus) { if (!focus) StopExamples(); }
    private void OnApplicationPause(bool paused) { if (paused) StopExamples(); }
}
