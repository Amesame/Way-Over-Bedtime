using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using WayOverBedtime.Core;
using WayOverBedtime.Data;

/// <summary>
/// C3: owns the run phase, active elapsed time and the single committed result.
/// Input lives in MobileGestureManager; threats live in ThreatDirector.
/// </summary>
public sealed class NightController : MonoBehaviour
{
    public static NightController Instance { get; private set; }

    [SerializeField] private int nightId = 1;
    [SerializeField] private MinigameId minigame = MinigameId.FightPanda;
    [SerializeField] private GameObject jumpScare;
    [SerializeField] private GameObject mainGame;
    [SerializeField] private GameObject tutorialUI;

    private readonly RunClock clock = new RunClock();
    private bool resultCommitted;
    private string runId;
    private NightPhase phaseBeforePause = NightPhase.Playing;
    private Coroutine preparation;
    public int NightId => Mathf.Clamp(nightId, 1, 3);
    public int PreparationCount { get; private set; }
    public bool IsResumingRun { get; private set; }
    public RunMode Mode { get; private set; }
    public bool IsPractice => Mode == RunMode.Practice;
    public event Action<NightPhase> PhaseChanged;

    public NightPhase Phase { get; private set; } = NightPhase.Menu;
    public MinigameId Minigame => minigame;
    public float ActiveElapsed => clock.ActiveElapsed;
    public bool IsTerminal => resultCommitted || Phase == NightPhase.Victory || Phase == NightPhase.Defeat;
    public bool CanAcceptMinigameTap => !IsTerminal && (Phase == NightPhase.Playing || Phase == NightPhase.MusicLeadIn)
        && (!IsPractice || PracticeController.Instance != null && PracticeController.Instance.MinigameActive);
    public bool IsPaused => Phase == NightPhase.Paused || Phase == NightPhase.Preparation;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Mode = UiSessionContext.NextMode;
        UiSessionContext.NextMode = RunMode.Standard;
    }

    private void Start()
    {
        if (mainGame != null)
        {
            mainGame.SetActive(true);
        }

        if (jumpScare != null)
        {
            jumpScare.SetActive(false);
        }

        Phase = NightPhase.Menu;
        Time.timeScale = 0;
        clock.Reset();
        resultCommitted = false;
        runId = Guid.NewGuid().ToString();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Time.timeScale = 1;
            Instance = null;
        }
    }

    private void Update()
    {
        if (IsTerminal || Phase == NightPhase.Menu || IsPaused)
        {
            return;
        }

        clock.Tick(Time.deltaTime, CountsActiveTime(Phase));
    }

    private void LateUpdate()
    {
        // Threat coroutines and minigame hosts report failures before objective polling.
        if (!IsTerminal && !IsPaused && Phase != NightPhase.Menu) EvaluateOutcome(false, DefeatCause.None, false);
    }

    public void SetPhase(NightPhase phase)
    {
        if (IsTerminal || IsPaused) return;
        Phase = phase;
        PhaseChanged?.Invoke(phase);
    }

    public void StartNight()
    {
        if (Phase != NightPhase.Menu || IsTerminal) return;
        phaseBeforePause = NightPhase.Playing;
        IsResumingRun = false;
        AudioManagerScript.Instance?.PauseSessionAudio();
        BeginPreparation();
    }

    public void StartPractice()
    {
        if (Phase != NightPhase.Menu) return;
        UiSessionContext.PracticeFocus = null;
        UiSessionContext.NextMode = RunMode.Practice;
        UiSceneTransition.Load(UiSessionContext.SceneForNight(NightId));
    }

    public void SetPaused(bool paused)
    {
        if (IsTerminal || Phase == NightPhase.Menu) return;
        if (paused)
        {
            if (Phase == NightPhase.Paused) return;
            IsResumingRun = true;
            if (Phase != NightPhase.Preparation) phaseBeforePause = Phase;
            if (preparation != null) { StopCoroutine(preparation); preparation = null; }
            Phase = NightPhase.Paused;
            Time.timeScale = 0;
            AudioManagerScript.Instance?.PauseSessionAudio();
            UiInputGate.CancelContacts();
            PlayerScript.Instance?.SetFlashlightHeld(false);
            PhaseChanged?.Invoke(Phase);
        }
        else if (Phase == NightPhase.Paused) BeginPreparation();
    }

    private void BeginPreparation()
    {
        if (preparation != null) return;
        Phase = NightPhase.Preparation;
        Time.timeScale = 0;
        PhaseChanged?.Invoke(Phase);
        preparation = StartCoroutine(Prepare());
    }

    private IEnumerator Prepare()
    {
        float deadline = Time.realtimeSinceStartup + 3f;
        while (Time.realtimeSinceStartup < deadline)
        {
            PreparationCount = Mathf.CeilToInt(deadline - Time.realtimeSinceStartup);
            yield return null;
        }
        PreparationCount = 0;
        Phase = phaseBeforePause;
        Time.timeScale = 1;
        preparation = null;
        AudioManagerScript.Instance?.ResumeSessionAudio();
        PhaseChanged?.Invoke(Phase);
    }

    public void ReportEnemyFailure(DefeatCause cause)
    {
        EvaluateOutcome(true, cause, false);
    }

    public void ReportMinigameCollision()
    {
        EvaluateOutcome(false, DefeatCause.None, true);
    }

    public bool HandleTap(Vector2 screenPosition)
    {
        if (!CanAcceptMinigameTap || UiInputGate.HasModal)
        {
            return false;
        }

        PlayerScript player = PlayerScript.Instance;
        Camera mainCamera = Camera.main;
        if (player == null || mainCamera == null || !player.IsPhoneOn() || player.GetEyesOpenValue() <= 0.1f)
        {
            return false;
        }

        float cameraDistance = Mathf.Abs(mainCamera.transform.position.z);
        if (cameraDistance <= 0.001f)
        {
            cameraDistance = 1f;
        }

        Vector3 worldPoint = mainCamera.ScreenToWorldPoint(
            new Vector3(screenPosition.x, screenPosition.y, cameraDistance));
        if (player.PlayerVisual == null || !player.PlayerVisual.IsPointOnPhoneScreen(worldPoint))
        {
            return false;
        }

        if (minigame == MinigameId.JumpingPanda)
        {
            bool jumped = JumpingPandaHost.Instance != null && JumpingPandaHost.Instance.TryJump();
            if (jumped) player.PlayerVisual.GetComponent<PaintedPhoneFeedback>()?.AcceptedTap(false);
            return jumped;
        }

        if (minigame == MinigameId.LaneRunner)
        {
            LaneRunnerHost host = LaneRunnerHost.Instance;
            if (host == null)
            {
                return false;
            }

            player.PlayerVisual.Surface.TryNormalize(worldPoint, out Vector2 normalized);
            bool moved = host.TryMove(normalized.x < .5f ? -1 : 1);
            if (moved) player.PlayerVisual.GetComponent<PaintedPhoneFeedback>()?.AcceptedTap(normalized.x < .5f);
            return moved;
        }

        bool ready = player.AttackReady;
        player.Attack();
        if (ready) player.PlayerVisual.GetComponent<PaintedPhoneFeedback>()?.AcceptedTap(false);
        return ready;
    }

    private static bool CountsActiveTime(NightPhase phase)
    {
        return phase == NightPhase.Playing
            || phase == NightPhase.MusicLeadIn
            || phase == NightPhase.Inspection
            || phase == NightPhase.FakeDeparture
            || phase == NightPhase.Recheck
            || phase == NightPhase.Defence;
    }

    private void EvaluateOutcome(bool enemyUnsafe, DefeatCause enemyCause, bool minigameCollision)
    {
        if (IsPractice)
        {
            if (enemyUnsafe || minigameCollision)
                PracticeController.Instance?.Mistake(enemyUnsafe ? enemyCause : DefeatCause.Obstacle);
            return;
        }
        if (IsTerminal)
        {
            return;
        }

        PlayerScript player = PlayerScript.Instance;
        bool objectiveComplete;
        switch (minigame)
        {
            case MinigameId.JumpingPanda:
                objectiveComplete = JumpingPandaHost.Instance != null && JumpingPandaHost.Instance.Won;
                break;
            case MinigameId.LaneRunner:
                objectiveComplete = LaneRunnerHost.Instance != null && LaneRunnerHost.Instance.Won;
                break;
            default:
                objectiveComplete = player != null && player.ReturnPandaHealth() <= 0;
                break;
        }
        RunResult result = ResultResolver.Resolve(
            false,
            enemyUnsafe,
            enemyCause,
            minigameCollision,
            objectiveComplete);

        if (!result.IsTerminal)
        {
            return;
        }

        if (result.Victory)
        {
            CommitVictory();
        }
        else
        {
            CommitDefeat(result.Cause);
        }
    }

    private void CaptureResult(bool victory, DefeatCause cause)
    {
        ThreatDirector threat = ThreatDirector.Instance;
        int progress = minigame == MinigameId.FightPanda ? 60 - (PlayerScript.Instance?.ReturnPandaHealth() ?? 60)
            : minigame == MinigameId.JumpingPanda ? (JumpingPandaHost.Instance?.Model.Score ?? 0)
            : (LaneRunnerHost.Instance?.Model.Score ?? 0);
        var summary = new RunUiSummary
        {
            mode = Mode,
            runId = runId, night = NightId, minigame = minigame, victory = victory, defeatCause = cause,
            elapsedMs = (long)Math.Round(ActiveElapsed * 1000), objectiveProgress = progress,
            endedAtUtc = DateTime.UtcNow.ToString("o"), submissionEligible = victory,
            submission = victory ? new RunSubmission
            {
                runId = runId, nightId = NightId, minigameId = minigame.ToString(),
                elapsedMs = (long)Math.Round(ActiveElapsed * 1000), objectiveProgress = progress,
                motherSurvivals = threat != null ? threat.MotherSurvivals : 0,
                fatherSurvivals = threat != null ? threat.FatherSurvivals : 0,
                shadowDefences = threat != null ? threat.ShadowDefences : 0
            } : null
        };
        UiSessionContext.Result = summary;
        RunResultStore.Save(summary);
    }

    private void CommitVictory()
    {
        if (resultCommitted)
        {
            return;
        }

        resultCommitted = true;
        Phase = NightPhase.Victory;
        Time.timeScale = 1f;
        CaptureResult(true, DefeatCause.None);
        UiSceneTransition.Load("WinScene");
    }

    private void CommitDefeat(DefeatCause cause)
    {
        if (resultCommitted)
        {
            return;
        }

        resultCommitted = true;
        Phase = NightPhase.Defeat;
        Time.timeScale = 1f;
        CaptureResult(false, cause);
        UiInputGate.CancelContacts();
        StartCoroutine(DefeatSequence(cause));
    }

    private IEnumerator DefeatSequence(DefeatCause cause)
    {
        if (mainGame != null)
        {
            mainGame.SetActive(false);
        }

        if (jumpScare != null)
        {
            jumpScare.SetActive(false);
        }

        FindFirstObjectByType<DefeatPresentation>()?.Show(cause, NightId);
        if (tutorialUI != null) tutorialUI.SetActive(false);

        if (AudioManagerScript.Instance != null)
        {
            AudioManagerScript.Instance.JumpScare();
        }

        yield return new WaitForSeconds(2f);
        Debug.Log($"Night ended: {cause}");
        UiSceneTransition.Load("DeathScene");
    }
}
