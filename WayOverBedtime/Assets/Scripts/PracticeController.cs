using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WayOverBedtime.Core;
using WayOverBedtime.Data;

/// <summary>Short lessons reuse shipping inputs/encounters, with no ranked result path.</summary>
public sealed class PracticeController : MonoBehaviour
{
    public static PracticeController Instance { get; private set; }
    public TMP_Text hint;
    public Button coaching;
    public UiPageView sheet;
    public PracticeLesson Lesson { get; private set; }
    public bool VisualCues { get; private set; } = true;
    public bool MinigameActive => Lesson != null && Lesson.Step == PracticeStep.Minigame && !sheet.gameObject.activeSelf;
    private bool pendingEncounter, started, wroteCompletion, showFocusedIntroduction;
    private Action continueAction;
    private ThreatDirector director;
    private PracticeStep previousStep;
    private string previousHint;

    private void Awake() { Instance = this; }
    private void Start()
    {
        sheet.Hide();
        if (NightController.Instance == null || !NightController.Instance.IsPractice)
        { hint.transform.parent.gameObject.SetActive(false); coaching.gameObject.SetActive(false); enabled = false; return; }
        Lesson = new PracticeLesson(NightController.Instance.NightId);
        showFocusedIntroduction = !string.IsNullOrEmpty(UiSessionContext.PracticeFocus);
        UiSessionContext.PracticeFocus = null;
        director = ThreatDirector.Instance;
        if (director != null) director.EncounterCompleted += EncounterFinished;
        coaching.onClick.AddListener(() => { VisualCues = !VisualCues; UpdateCoaching(); });
        sheet.primary.onClick.AddListener(() => { sheet.Hide(); UiInputGate.CancelContacts(); continueAction?.Invoke(); });
        sheet.secondary.onClick.AddListener(Repeat);
        sheet.back.onClick.AddListener(Nights);
        UpdateCoaching();
        StartCoroutine(BeginAfterSceneStart());
    }
    private System.Collections.IEnumerator BeginAfterSceneStart()
    {
        yield return null;
        if (NightController.Instance != null && NightController.Instance.Phase == NightPhase.Menu)
            NightController.Instance.StartNight();
    }
    private void OnDestroy()
    {
        if (director != null) director.EncounterCompleted -= EncounterFinished;
        if (Instance == this) Instance = null;
    }
    private void UpdateCoaching() => coaching.GetComponentInChildren<TMP_Text>().text = VisualCues ? "Coaching: on" : "Coaching: off";
    private void Update()
    {
        var night = NightController.Instance;
        var player = PlayerScript.Instance;
        if (Lesson == null || night == null || player == null) return;
        bool live = night.Phase != NightPhase.Menu;
        hint.transform.parent.gameObject.SetActive(live && !night.IsPaused && !sheet.gameObject.activeSelf);
        coaching.gameObject.SetActive(live && !sheet.gameObject.activeSelf && !night.IsPaused && !UiInputGate.HasModal);
        if (!live || night.IsPaused || UiInputGate.HasModal || Lesson.Complete) return;
        if (!started)
        {
            started = true;
            if (showFocusedIntroduction)
            {
                ShowSheet("Practice", "First warm up with the controls, then rehearse the threats for this night.",
                    () => night.SetPaused(false));
                return;
            }
        }
        previousStep = Lesson.Step;
        int score = night.NightId == 1 ? 60 - player.ReturnPandaHealth()
            : night.NightId == 2 ? JumpingPandaHost.Instance?.Model.Score ?? 0 : LaneRunnerHost.Instance?.Model.Score ?? 0;
        Lesson.Observe(player.IsHoldingPhone(), player.GetEyesOpenValue() <= .1f, score);
        if (Lesson.Step != previousStep)
        {
            UiInputGate.CancelContacts();
            if (Lesson.Step == PracticeStep.Minigame) ResetExercise();
            else if (Lesson.Step >= PracticeStep.Mother) PrepareThreat();
        }
        if (pendingEncounter && night.Phase == NightPhase.Playing)
        {
            pendingEncounter = false;
            director.BeginPracticeEncounter(Kind());
        }
        string instruction = Instruction();
        string label = "PRACTICE · " + (VisualCues ? instruction : "Coaching off · unranked");
        if (previousHint != label) { hint.text = label; previousHint = label; }
    }
    private string Instruction()
    {
        switch (Lesson.Step)
        {
            case PracticeStep.RaisePhone: return "Swipe up from the lower or right half to raise the phone.";
            case PracticeStep.HidePhone: return "Swipe down to hide the phone. Your game waits.";
            case PracticeStep.CloseEyes: return "With the phone hidden, hold two fingers to close your eyes.";
            case PracticeStep.Minigame: return NightController.Instance.NightId == 1 ? "Raise the phone. Land 10 hits, one per second."
                : NightController.Instance.NightId == 2 ? "Raise the phone. Clear 8 obstacles; tap to jump." : "Raise the phone. Pass 8 rows; tap left or right.";
            case PracticeStep.Father: return "Hide the phone; hold two fingers through the false departure AND recheck.";
            case PracticeStep.Shadow: return "Hide the phone. Eyes open. Hold Flashlight for two seconds during defence.";
            default: return "Hide the phone; hold two fingers until normal music returns.";
        }
    }
    private ThreatKind Kind() => Lesson.Step == PracticeStep.Mother ? ThreatKind.Mother
        : Lesson.Step == PracticeStep.Father ? ThreatKind.Father : ThreatKind.Shadow;
    private void PrepareThreat()
    {
        if (Lesson.Complete) { Complete(); return; }
        PlayerScript.Instance.PutPhoneAway();
        ShowSheet("Listen for " + Kind(), Instruction() + "\nThe real music cue plays after preparation. Mistakes retry this lesson.",
            () => { pendingEncounter = true; NightController.Instance.SetPaused(false); });
    }
    private void EncounterFinished(ThreatKind kind, bool survived)
    {
        Lesson.EncounterFinished(kind, survived);
        if (!survived) Mistake(kind == ThreatKind.Mother ? DefeatCause.Mother : kind == ThreatKind.Father ? DefeatCause.Father : DefeatCause.Shadow, false);
        else PrepareThreat();
    }
    public void Mistake(DefeatCause cause, bool countAttempt = true)
    {
        if (Lesson == null || sheet.gameObject.activeSelf) return;
        if (countAttempt) Lesson.Retry();
        string message = cause == DefeatCause.Obstacle
            ? (Lesson.Night == 2 ? "Jump so Panda clears the obstacle as it reaches your feet." : "Choose an open lane before the obstacle reaches Panda.")
            : Instruction();
        ShowSheet("Try this lesson again", message, () =>
        {
            if (Lesson.Step == PracticeStep.Minigame) ResetExercise(); else pendingEncounter = true;
            NightController.Instance.SetPaused(false);
        });
    }
    private void ResetExercise()
    {
        PlayerScript.Instance.ResetPracticeExercise();
        JumpingPandaHost.Instance?.ResetPracticeExercise();
        LaneRunnerHost.Instance?.ResetPracticeExercise();
    }
    private void ShowSheet(string title, string copy, Action next)
    {
        NightController.Instance.SetPaused(true);
        UiInputGate.CancelContacts();
        sheet.title.text = title;
        sheet.description.text = copy;
        sheet.primary.GetComponentInChildren<TMP_Text>().text = "Continue";
        sheet.secondary.gameObject.SetActive(false);
        continueAction = next;
        sheet.Show();
    }
    private void Complete()
    {
        if (!wroteCompletion)
        {
            wroteCompletion = true;
            var store = new LocalStore(); store.LoadPreferences(out var preferences);
            var completed = new System.Collections.Generic.List<int>(preferences.practiceCompletedNightIds ?? Array.Empty<int>());
            if (!completed.Contains(Lesson.Night)) completed.Add(Lesson.Night);
            preferences.practiceCompletedNightIds = completed.ToArray();
            store.SavePreferences(preferences);
        }
        ShowSheet("Practice complete", "You have rehearsed this night. Standard uses sound cues without visual coaching.\nPractice does not affect campaign progress, best times or rankings.", () => Launch(RunMode.Standard));
        sheet.primary.GetComponentInChildren<TMP_Text>().text = "Start Standard";
        sheet.secondary.gameObject.SetActive(true);
    }
    public void Repeat() => Launch(RunMode.Practice);
    private void Launch(RunMode mode)
    {
        UiSessionContext.NextMode = mode;
        UiSceneTransition.Load(UiSessionContext.SceneForNight(Lesson.Night));
    }
    private void Nights()
    {
        UiSessionContext.NextMode = RunMode.Standard;
        UiSessionContext.TitleDestination = "ChooseNight";
        UiSceneTransition.Load("TitleScene");
    }
}
