using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WayOverBedtime.Data;

public sealed class NightBriefingPresenter : MonoBehaviour
{
    public UiPageView briefing;
    public UiPageView help;
    public TMP_Text pageCounter;
    public Image helpArt;
    public Image secondGesture;
    public Sprite[] gestureArt;
    public Button[] musicExamples;
    public AudioClip[] motifs;
    public Sprite[] gameArt;
    private int page;
    private Action returnFromHelp;
    private AudioSource exampleSource;
    public static readonly string[] Titles = { "Past Bedtime", "Something in the Room", "One Last Game" };
    public static readonly string[] Games = { "Fight Panda", "Jumping Panda", "Panda Lane Runner" };
    public static readonly string[] Objectives = { "Reduce Panda’s 60 HP to zero. One accepted hit per second.", "Pass 100 obstacles. Tap to jump; you can jump again after landing.", "Pass 50 rows. Tap the left or right half to move one adjacent lane." };
    private static readonly string[] HelpTitles = { "The forbidden phone", "Pretend to be asleep", "Keep your eyes open" };
    private static readonly string[] HelpCopy = {
        "Swipe up from below the top edge to reveal the phone. Tap inside its glass to play. Swipe down to hide it. The game freezes while the phone is hidden or your eyes are closed.",
        "Listen for Mother or Father’s music. Hide the phone, then hold two fingers to close your eyes. Keep holding until the music returns to normal. Father only pretends to leave: stay still through his recheck.",
        "Shadow appears in Night 3. Hide the phone, keep your eyes OPEN, and hold Flashlight for two continuous seconds during defence. A second finger closes your eyes and cancels the hold. Sound is required; silent play has no equivalent threat cue."
    };
    private void Awake()
    {
        exampleSource = gameObject.AddComponent<AudioSource>(); exampleSource.playOnAwake = false;
        for (int i=0;i<musicExamples.Length;i++) { int index=i; musicExamples[i].onClick.AddListener(() => PlayExample(index)); }
        help.primary.onClick.AddListener(NextPage);
        help.back.onClick.AddListener(CloseHelp);
        if (briefing != null)
        {
            briefing.primary.onClick.AddListener(StartRun);
            briefing.secondary.onClick.AddListener(() => ShowHelp(null));
        }
    }
    private void Start()
    {
        if (NightController.Instance == null || briefing == null) return;
        int night = NightController.Instance.NightId - 1;
        briefing.title.text = Titles[night];
        briefing.kicker.text="NIGHT " + (night+1).ToString("00");
        briefing.description.text = Games[night] + "\n" + Objectives[night];
        briefing.GetComponent<NightBriefingView>().controls.text =
            (night == 0 ? "Mother: hide your phone and hold two fingers until her music ends." : "Mother and Father: hide the phone and hold two fingers until normal music returns. Keep holding through Father’s false departure and recheck.") +
            (night == 2 ? "\nShadow: hide your phone. Keep your eyes open. Hold Flashlight for two seconds." : "");
        briefing.status.text="Sound required";
        briefing.illustration.sprite = gameArt[night];
        briefing.Show();
        new LocalStore().LoadPreferences(out var preferences);
        if (!preferences.tutorialSeen) ShowHelp(null);
    }
    public void ShowHelp(Action onReturn)
    {
        StopExamples();
        var menu=FindFirstObjectByType<MetaMenuController>();
        if(menu!=null && menu.view.home!=null) menu.view.home.Hide();
        returnFromHelp = onReturn ?? (menu!=null && menu.view.home!=null ? (Action)(()=>menu.HidePanels()) : null); page = 0; RenderPage(); help.Show();
    }
    private void RenderPage()
    {
        help.title.text = HelpTitles[page]; help.description.text = HelpCopy[page];
        pageCounter.text = (page+1) + " / 3";
        helpArt.sprite = gestureArt[page];
        if (secondGesture != null) secondGesture.gameObject.SetActive(page == 0);
        for (int i=0;i<musicExamples.Length;i++) musicExamples[i].gameObject.SetActive(page==0 ? i==0 : page==1 ? i==1 || i==2 : i==3);
        help.primary.GetComponentInChildren<TMP_Text>().text = page == 2 ? "Finish" : "Next";
    }
    private void NextPage() { StopExamples(); if (page < 2) { page++; RenderPage(); } else CloseHelp(); }
    public void CloseHelp()
    {
        StopExamples(); help.Hide();
        var store = new LocalStore(); store.LoadPreferences(out var preferences); preferences.tutorialSeen = true;
        if (store.SavePreferences(preferences) != SaveStatus.Saved && briefing != null) briefing.status.text = "Help preference could not be saved. You can still start the night.";
        returnFromHelp?.Invoke(); returnFromHelp = null;
    }
    private void StartRun() { StopExamples(); help.Hide(); briefing.Hide(); NightController.Instance?.StartNight(); }
    public void StopExamples() { if (exampleSource != null) exampleSource.Stop(); }
    private void PlayExample(int index)
    {
        if (NightController.Instance != null && !NightController.Instance.IsPaused && NightController.Instance.Phase != WayOverBedtime.Core.NightPhase.Menu) return;
        StopExamples(); new LocalStore().LoadPreferences(out var preferences); exampleSource.volume = preferences.musicVolume;
        exampleSource.clip = motifs[index]; exampleSource.Play();
    }
    private void OnDisable() { StopExamples(); }
    private void OnApplicationFocus(bool focus) { if (!focus) StopExamples(); }
    private void OnApplicationPause(bool paused) { if (paused) StopExamples(); }
}
