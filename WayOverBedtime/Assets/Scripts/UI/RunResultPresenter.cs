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
    public GameObject noteStats;
    public Image nightSlip;
    public TMP_Text noteGame, noteTime, noteObjective, noteProgress;
    private RunUiSummary run;
    private void Start()
    {
        run = UiSessionContext.Result;
        view.primary.onClick.AddListener(Primary); replay.onClick.AddListener(Replay);
        choose.onClick.AddListener(() => Leave("ChooseNight"));
        submit.onClick.AddListener(() => Leave("Leaderboard"));
        retrySave.onClick.AddListener(() => { if (run != null) RunResultStore.Save(run); Render(); });
        help.onClick.AddListener(() => guidance.ShowHelp(null));
        submit.GetComponentInChildren<TMP_Text>().text="Submit time";
        Render();
    }
    private void Render()
    {
        bool valid = run != null;
        if (nightSlip != null) nightSlip.enabled = valid;
        if (dawnArtwork != null) dawnArtwork.SetActive(valid && run.victory);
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
        view.status.text = !valid ? "" : saved ? "Progress saved" + (run.victory ? "\n" + (run.night < 3 ? "Night " + (run.night+1) + " available" : "Campaign complete") : "")
            + (run.awardedBadges.Length > 0 ? "\nEarned: " + string.Join(", ",run.awardedBadges) : "")
            : run.saveOutcome==SaveStatus.FutureSchemaPreserved ? "Newer save preserved\nUpdate the game to save this result" : "Progress not saved\nRetry before leaving";
        view.status.color = saved ? UiTheme.Production.dawn : UiTheme.Production.error;
        if (enlargedSummary != null)
        {
            enlargedSummary.text = valid ? noteGame.text + "   " + noteTime.text + "\n" +
                noteObjective.text + "   " + noteProgress.text + "\n" + view.status.text : "";
        }
        retrySave.gameObject.SetActive(valid && !saved);
        submit.gameObject.SetActive(saved && run.submissionEligible);
        replay.gameObject.SetActive(valid && run.victory);
        choose.gameObject.SetActive(valid && !(run.victory && (run.night==3 || !saved)));
        help.gameObject.SetActive(valid && !run.victory);
        view.primary.GetComponentInChildren<TMP_Text>().text = !valid ? "Nights" : !run.victory ? "Retry night" : run.night < 3 && saved ? "Next Night" : "Nights";
        for (int i=0;i<variants.Length;i++) variants[i].SetActive(valid && i == Variant(run));
    }
    private static int Variant(RunUiSummary result) => result.victory ? result.night-1 : result.defeatCause == WayOverBedtime.Core.DefeatCause.Mother ? 3
        : result.defeatCause == WayOverBedtime.Core.DefeatCause.Father ? 4 : result.defeatCause == WayOverBedtime.Core.DefeatCause.Shadow ? 5 : result.night == 2 ? 6 : 7;
    private static string Explanation(RunUiSummary result) => result.defeatCause == WayOverBedtime.Core.DefeatCause.Obstacle ? "Hit an obstacle" : "Caught by " + result.defeatCause;
    private static string FailureHint(RunUiSummary result) => result.defeatCause == WayOverBedtime.Core.DefeatCause.Shadow ? "Hide the phone. Keep eyes open. Hold Flashlight for two continuous seconds."
        : result.defeatCause == WayOverBedtime.Core.DefeatCause.Father ? "Stay asleep through Father’s false departure and recheck."
        : result.defeatCause == WayOverBedtime.Core.DefeatCause.Mother ? "Hide the phone and hold two fingers until the music returns to normal."
        : result.night == 2 ? "Time the jump so Panda clears the rock." : "Move to an open lane before the row reaches Panda.";
    public void Primary()
    {
        if (run != null && run.victory && run.saveOutcome != SaveStatus.Saved) { Leave("ChooseNight"); return; }
        if (run == null || (run.victory && run.night == 3)) { Leave("ChooseNight"); return; }
        Navigate(() => UiSceneTransition.Load(UiSessionContext.SceneForNight(run.victory ? run.night+1 : run.night)));
    }
    public void Replay() { if (run != null) Navigate(() => UiSceneTransition.Load(UiSessionContext.SceneForNight(run.night))); }
    private void Leave(string destination) => Navigate(() => { UiSessionContext.TitleDestination = destination; UiSceneTransition.Load("TitleScene"); });
    private void Navigate(UnityEngine.Events.UnityAction action)
    {
        if (run != null && run.saveOutcome != SaveStatus.Saved)
            UiDialog.Confirm(transform,"Leave without saving?","This result and its unlocks have not been saved. Retry Save to keep them, or explicitly discard this result.","Discard run",() => { UiSessionContext.Result = null; action(); });
        else action();
    }
}
