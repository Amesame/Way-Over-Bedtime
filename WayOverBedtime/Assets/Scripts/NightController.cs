using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using WayOverBedtime.Core;

/// <summary>
/// C3: owns the run phase, active elapsed time and the single committed result.
/// Input lives in MobileGestureManager; threats live in ThreatDirector.
/// </summary>
public sealed class NightController : MonoBehaviour
{
    public static NightController Instance { get; private set; }

    [SerializeField] private GameObject jumpScare;
    [SerializeField] private GameObject mainGame;
    [SerializeField] private GameObject tutorialUI;

    private readonly RunClock clock = new RunClock();
    private bool resultCommitted;

    public NightPhase Phase { get; private set; } = NightPhase.Playing;
    public float ActiveElapsed => clock.ActiveElapsed;
    public bool IsTerminal => resultCommitted || Phase == NightPhase.Victory || Phase == NightPhase.Defeat;
    public bool CanAcceptMinigameTap => !IsTerminal && (Phase == NightPhase.Playing || Phase == NightPhase.MusicLeadIn);
    public bool IsPaused => Phase == NightPhase.Paused || Phase == NightPhase.Preparation;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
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

        Phase = NightPhase.Playing;
        clock.Reset();
        resultCommitted = false;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        if (IsTerminal)
        {
            return;
        }

        clock.Tick(Time.deltaTime, CountsActiveTime(Phase));
        EvaluateOutcome(false, DefeatCause.None, false);
    }

    public void SetPhase(NightPhase phase)
    {
        if (IsTerminal)
        {
            return;
        }

        Phase = phase;
    }

    public void SetPaused(bool paused)
    {
        if (IsTerminal)
        {
            return;
        }

        Phase = paused ? NightPhase.Paused : NightPhase.Playing;
        Time.timeScale = paused ? 0f : 1f;

        if (AudioManagerScript.Instance != null)
        {
            if (paused)
            {
                AudioManagerScript.Instance.PauseSessionAudio();
            }
            else
            {
                AudioManagerScript.Instance.ResumeSessionAudio();
            }
        }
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
        if (!CanAcceptMinigameTap)
        {
            return false;
        }

        PlayerScript player = PlayerScript.Instance;
        Camera mainCamera = Camera.main;
        if (player == null || mainCamera == null || !player.IsPhoneOn() || player.GetEyesOpenValue() <= 0.1f)
        {
            return false;
        }

        Vector3 worldPoint = mainCamera.ScreenToWorldPoint(screenPosition);
        if (player.PlayerVisual != null && player.PlayerVisual.IsPointOnPhoneScreen(worldPoint))
        {
            player.Attack();
            return true;
        }

        return false;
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
        if (IsTerminal)
        {
            return;
        }

        PlayerScript player = PlayerScript.Instance;
        bool objectiveComplete = player != null && player.ReturnPandaHealth() <= 0;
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

    private void CommitVictory()
    {
        if (resultCommitted)
        {
            return;
        }

        resultCommitted = true;
        Phase = NightPhase.Victory;
        Time.timeScale = 1f;
        SceneManager.LoadScene("WinScene");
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
            jumpScare.SetActive(true);
        }

        if (tutorialUI != null)
        {
            tutorialUI.SetActive(false);
        }

        if (AudioManagerScript.Instance != null)
        {
            AudioManagerScript.Instance.JumpScare();
        }

        yield return new WaitForSeconds(2f);
        Debug.Log($"Night ended: {cause}");
        SceneManager.LoadScene("DeathScene");
    }
}
