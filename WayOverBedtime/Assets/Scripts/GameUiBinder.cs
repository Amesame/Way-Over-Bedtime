using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WayOverBedtime.Core;

/// <summary>Coordinates authored gameplay views without hierarchy-name discovery.</summary>
public sealed class GameUiBinder : MonoBehaviour
{
    public UiPageView pause;
    public Button pauseAction, settingsAction, helpAction, retryAction;
    public NightBriefingPresenter guidance;
    public UiPreparationView preparation;
    public GameObject eyesOcclusion;
    public bool IsPauseVisible => pause != null && pause.gameObject.activeSelf;
    private void Start()
    {
        // Closed eyes paint above the room but under every HUD and modal page.
        var root = GetComponentInParent<UiRoot>();
        if (root != null && root.safeArea != null && eyesOcclusion != null &&
            eyesOcclusion.transform.parent == root.safeArea.parent &&
            eyesOcclusion.transform.GetSiblingIndex() > root.safeArea.GetSiblingIndex())
            eyesOcclusion.transform.SetSiblingIndex(root.safeArea.GetSiblingIndex());
        pause.Hide();
        pauseAction.onClick.AddListener(TogglePause);
        pause.primary.onClick.AddListener(Resume);
        retryAction.onClick.AddListener(() => UiDialog.Confirm(pause.transform.parent,
            "Restart this night?", "Start this night again from the beginning. Your saved campaign progress is safe.", "Restart night", Retry));
        pause.back.onClick.AddListener(() => UiDialog.Confirm(pause.transform.parent,
            "End this night?", "Leave this unfinished run and return to the chapter cards. Your saved campaign progress is safe.", "End night", NightSelect));
        settingsAction.onClick.AddListener(() => { pause.Hide(); FindFirstObjectByType<MetaMenuController>()?.ShowSettings(); });
        helpAction.onClick.AddListener(() => guidance.OpenHelpFrom(pause));
    }
    private void Update()
    {
        var night = NightController.Instance;
        bool preparing = night != null && night.Phase == NightPhase.Preparation;
        preparation.gameObject.SetActive(preparing);
        if (preparing) preparation.Present(night.PreparationCount,night.IsResumingRun);
        bool playing = night != null && night.Phase != NightPhase.Menu && !night.IsTerminal;
        pauseAction.gameObject.SetActive(playing && !UiInputGate.HasModal);
        eyesOcclusion.SetActive(playing && PlayerScript.Instance != null && PlayerScript.Instance.GetEyesOpenValue() <= .1f);
    }
    public void TogglePause() { if (IsPauseVisible) Resume(); else ShowPause(); }
    public void ShowPause()
    {
        if (NightController.Instance == null || NightController.Instance.Phase == NightPhase.Menu || NightController.Instance.IsTerminal) return;
        NightController.Instance.SetPaused(true); guidance.StopExamples(); pause.Show();
    }
    public void Resume() { guidance.StopExamples(); pause.Hide(); NightController.Instance?.SetPaused(false); }
    public void CloseTutorial() => guidance.CloseHelp();
    public void Retry()
    {
        UiSessionContext.NextMode = NightController.Instance != null ? NightController.Instance.Mode : RunMode.Standard;
        UiSceneTransition.Load(UiSessionContext.SceneForNight(NightController.Instance != null ? NightController.Instance.NightId : UiSessionContext.Result?.night ?? 1));
    }
    public void NightSelect() { UiSessionContext.TitleDestination = "ChooseNight"; UiSceneTransition.Load("TitleScene"); }
    public void PrimaryResult() => FindFirstObjectByType<RunResultPresenter>()?.Primary();
    public void SecondaryResult() => FindFirstObjectByType<RunResultPresenter>()?.Replay();
}
