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

    public NightPhase Phase { get; private set; } = NightPhase.Playing;
    public MinigameId Minigame => minigame;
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
        runId = Guid.NewGuid().ToString();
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
            return JumpingPandaHost.Instance != null && JumpingPandaHost.Instance.TryJump();
        }

        if (minigame == MinigameId.LaneRunner)
        {
            LaneRunnerHost host = LaneRunnerHost.Instance;
            if (host == null)
            {
                return false;
            }

            Bounds bounds = player.PlayerVisual.PhoneScreenBounds;
            return host.TryMove(worldPoint.x < bounds.center.x ? -1 : 1);
        }

        player.Attack();
        return true;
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

    private void SaveVictoryProgress()
    {
        try
        {
            LocalStore store = new LocalStore();
            LoadStatus load = store.LoadProgress(out ProgressData progress);
            if (load == LoadStatus.FutureSchema)
            {
                Debug.LogWarning("Progress was not saved because the file uses a newer schema.");
                return;
            }

            int night = Mathf.Clamp(nightId, 1, 3);
            List<int> completed = new List<int>(progress.completedNightIds ?? Array.Empty<int>());
            if (!completed.Contains(night))
            {
                completed.Add(night);
            }
            completed.Sort();
            progress.completedNightIds = completed.ToArray();
            progress.unlockedNight = Mathf.Clamp(Mathf.Max(progress.unlockedNight, night + 1), 1, 3);

            long elapsedMs = (long)Math.Round(ActiveElapsed * 1000f);
            List<NightBest> bestTimes = new List<NightBest>(progress.bestTimes ?? Array.Empty<NightBest>());
            NightBest existing = bestTimes.Find(best => best.nightId == night && best.rulesVersion == "standard-v4");
            if (existing == null)
            {
                bestTimes.Add(new NightBest
                {
                    nightId = night,
                    rulesVersion = "standard-v4",
                    elapsedMs = elapsedMs
                });
            }
            else if (elapsedMs < existing.elapsedMs)
            {
                existing.elapsedMs = elapsedMs;
            }
            progress.bestTimes = bestTimes.ToArray();

            List<string> badges = new List<string>(progress.badgeIds ?? Array.Empty<string>());
            if (night == 1 && !badges.Contains("First Night"))
            {
                badges.Add("First Night");
            }
            if (completed.Count >= 3 && !badges.Contains("Wide Awake"))
            {
                badges.Add("Wide Awake");
            }
            progress.badgeIds = badges.ToArray();

            ThreatDirector threat = ThreatDirector.Instance;
            int objective = minigame == MinigameId.FightPanda ? 60
                : minigame == MinigameId.JumpingPanda ? 100 : 50;
            progress.lastVictory = new RunSubmission
            {
                runId = runId,
                nightId = night,
                elapsedMs = elapsedMs,
                minigameId = minigame.ToString(),
                objectiveProgress = objective,
                motherSurvivals = threat != null ? threat.MotherSurvivals : 0,
                fatherSurvivals = threat != null ? threat.FatherSurvivals : 0,
                shadowDefences = threat != null ? threat.ShadowDefences : 0
            };

            List<RunRecord> results = new List<RunRecord>(progress.recentResults ?? Array.Empty<RunRecord>());
            results.Insert(0, new RunRecord
            {
                runId = runId,
                nightId = night,
                rulesVersion = "standard-v4",
                outcome = "Victory",
                failureCause = "None",
                elapsedActiveMs = elapsedMs,
                endedAtUtc = DateTime.UtcNow.ToString("o")
            });
            if (results.Count > 20)
            {
                results.RemoveRange(20, results.Count - 20);
            }
            progress.recentResults = results.ToArray();

            SaveStatus save = store.SaveProgress(progress);
            if (save != SaveStatus.Saved)
            {
                Debug.LogWarning($"Progress save failed: {store.LastError}");
            }
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Progress save failed: {exception.Message}");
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
        SaveVictoryProgress();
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
