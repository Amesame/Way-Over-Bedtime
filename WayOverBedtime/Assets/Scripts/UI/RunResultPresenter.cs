using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WayOverBedtime.Data;

public sealed class RunResultPresenter : MonoBehaviour
{
    public UiPageView view;
    public TMP_Text objective, enlargedSummary;
    public GameObject composition,emptyState;
    public Button replay, choose, retrySave, help, submit;
    public NightBriefingPresenter guidance;
    public GameObject[] variants;
    public GameObject dawnArtwork;
    public GameObject scorePaper;
    public GameObject noteStats;
    public Image nightSlip;
    public TMP_Text resultHint;
    public TMP_Text noteGame, noteTime, noteObjective, noteProgress;
    public Image sceneArtwork;
    public Sprite[] resultPlates = System.Array.Empty<Sprite>();
    private RunUiSummary run;
    private int recommendedNight;
    private void Start()
    {
        run = UiSessionContext.Result;
        view.primary.onClick.AddListener(Primary); replay.onClick.AddListener(Replay);
        choose.onClick.AddListener(() => Leave("ChooseNight"));
        submit.onClick.AddListener(() => Leave("Leaderboard"));
        retrySave.onClick.AddListener(() => { if (run != null) RunResultStore.Save(run); Render(); });
        help.onClick.AddListener(() =>
        {
            if (run == null) return;
            Navigate(() =>
            {
                UiSessionContext.NextMode = WayOverBedtime.Core.RunMode.Practice;
                UiSessionContext.PracticeFocus = run.defeatCause.ToString();
                UiSceneTransition.Load(UiSessionContext.SceneForNight(run.night));
            });
        });
        help.GetComponentInChildren<TMP_Text>().text = "Practice";
        submit.GetComponentInChildren<TMP_Text>().text="Submit time";
        Render();
    }
    private void Render()
    {
        bool valid = run != null;
        if (nightSlip != null) nightSlip.enabled = valid && sceneArtwork == null;
        if (dawnArtwork != null) dawnArtwork.SetActive(valid && run.victory);
        if (scorePaper != null) scorePaper.SetActive(valid && (sceneArtwork != null || !run.victory));
        composition.SetActive(valid); emptyState.SetActive(!valid);
        view.title.text = valid ? (run.victory ? "Night cleared" : Explanation(run)) : "No recent run";
        view.kicker.text=valid ? "NIGHT " + run.night.ToString("00") : "";
        view.description.text = valid ? NightBriefingPresenter.Games[run.night-1] + "\nTime " + RecordsSummary.FormatTime(run.elapsedMs)
             : "Choose a night to begin.";
        if(objective!=null)
        {
            int goal=valid ? (run.night==1 ? 60 : run.night==2 ? 100 : 50) : 0;
            var progress = valid ? Mathf.Clamp(run.objectiveProgress,0,goal)+" / "+goal : "";
            var units = valid ? (run.night==1 ? "Hits" : run.night==2 ? "Obstacles" : "Rows") : "";
            objective.text=valid ? progress+"\n"+units.ToLowerInvariant() : "";
            if (noteStats != null)
            {
                noteGame.text = valid ? NightBriefingPresenter.Games[run.night-1] : "Choose a night to begin.";
                noteTime.text = valid ? RecordsSummary.FormatTime(run.elapsedMs) : "";
                noteObjective.text = units;
                noteProgress.text = progress;
            }
        }
        bool saved = valid && run.saveOutcome == SaveStatus.Saved;
        recommendedNight = 0;
        if (valid && run.victory && saved)
        {
            new LocalStore().LoadProgress(out var progress);
            for (int n = 1; n <= 3; n++)
                if (System.Array.IndexOf(progress.completedNightIds ?? System.Array.Empty<int>(), n) < 0) { recommendedNight = n; break; }
        }
        string outcome = "Progress saved";
        if (saved && run.victory)
        {
            outcome = run.campaignComplete ? "Campaign complete" : run.replayedClear ? "Replay saved" : "Chapter cleared";
        }
        view.status.text = !valid ? "" : saved ? outcome
            : run.saveOutcome == SaveStatus.FutureSchemaPreserved ? "Newer save preserved" : "Progress not saved";
        string advice = !valid ? "" : run.saveOutcome == SaveStatus.FutureSchemaPreserved
            ? "Update the game to save this result." : !saved ? "Retry saving before you leave."
            : !run.victory ? FailureHint(run)
            : run.awardedBadges?.Length > 0 ? "Badge earned · " + string.Join(" · ",run.awardedBadges) : "";
        if (resultHint != null) resultHint.text = advice;
        view.status.color = saved ? UiTheme.Production.dawn : UiTheme.Production.error;
        if (enlargedSummary != null)
        {
            enlargedSummary.text = valid ? noteGame.text + "   " + noteTime.text + "\n" +
                noteObjective.text + "   " + noteProgress.text + "\n" + view.status.text +
                (advice.Length > 0 ? "\n" + advice : "") : "";
        }
        retrySave.gameObject.SetActive(valid && run.saveOutcome == SaveStatus.Failed);
        submit.gameObject.SetActive(saved && run.mode == WayOverBedtime.Core.RunMode.Standard && run.submissionEligible);
        replay.gameObject.SetActive(valid && run.victory);
        choose.gameObject.SetActive(valid && !(run.victory && (run.night==3 || !saved)));
        help.gameObject.SetActive(valid && !run.victory);
        view.primary.GetComponentInChildren<TMP_Text>().text = !valid ? "Nights" : !run.victory ? "Retry night" : recommendedNight > 0 ? "Next Night" : "Nights";
        for (int i=0;i<variants.Length;i++) variants[i].SetActive(valid && i == Variant(run));
        if (sceneArtwork != null)
        {
            sceneArtwork.gameObject.SetActive(valid);
            if (valid && Variant(run) < resultPlates.Length) sceneArtwork.sprite = resultPlates[Variant(run)];
        }
    }
    private static int Variant(RunUiSummary result) => result.victory ? result.night-1 : result.defeatCause == WayOverBedtime.Core.DefeatCause.Mother ? 3
        : result.defeatCause == WayOverBedtime.Core.DefeatCause.Father ? 4 : result.defeatCause == WayOverBedtime.Core.DefeatCause.Shadow ? 5 : result.night == 2 ? 6 : 7;
    private static string Explanation(RunUiSummary result) => result.defeatCause == WayOverBedtime.Core.DefeatCause.Obstacle ? "Hit an obstacle" : "Caught by " + result.defeatCause;
    private static string FailureHint(RunUiSummary result) => result.defeatCause == WayOverBedtime.Core.DefeatCause.Shadow ? "Phone hidden, eyes open. Hold Flashlight for two seconds."
        : result.defeatCause == WayOverBedtime.Core.DefeatCause.Father ? "Stay asleep through Father’s false departure and recheck."
        : result.defeatCause == WayOverBedtime.Core.DefeatCause.Mother ? "Phone hidden, hold two fingers until normal music returns."
        : result.night == 2 ? "Time the jump so Panda clears the rock." : "Move to an open lane before the row reaches Panda.";
    public void Primary()
    {
        if (run != null && run.victory && run.saveOutcome != SaveStatus.Saved) { Leave("ChooseNight"); return; }
        if (run == null || (run.victory && recommendedNight == 0)) { Leave("ChooseNight"); return; }
        Navigate(() => { UiSessionContext.NextMode = WayOverBedtime.Core.RunMode.Standard; UiSceneTransition.Load(UiSessionContext.SceneForNight(run.victory ? recommendedNight : run.night)); });
    }
    public void Replay() { if (run != null) Navigate(() => UiSceneTransition.Load(UiSessionContext.SceneForNight(run.night))); }
    private void Leave(string destination) => Navigate(() => { UiSessionContext.TitleDestination = destination; UiSceneTransition.Load("TitleScene"); });
    private void Navigate(UnityEngine.Events.UnityAction action)
    {
        if (run != null && run.saveOutcome != SaveStatus.Saved)
        {
            string message = run.saveOutcome == SaveStatus.FutureSchemaPreserved
                ? "Your newer campaign save is protected. Leaving discards this run’s unsaved result."
                : "This result has not been saved. Cancel to retry saving, or discard this run.";
            UiDialog.Confirm(transform, "Leave without saving?", message, "Discard run",
                () => { UiSessionContext.Result = null; action(); });
        }
        else action();
    }
}
