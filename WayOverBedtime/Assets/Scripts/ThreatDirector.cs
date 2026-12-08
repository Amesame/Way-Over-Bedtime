using System.Collections;
using UnityEngine;
using WayOverBedtime.Audio;
using WayOverBedtime.Core;

/// <summary>
/// C7: standard-v4 threat clocks and Mother/Father/Shadow encounter phases.
/// Clocks run only in Playing with no active threat; the scheduler owns the
/// approach lists, tie order, index advance and 4 s post-encounter grace.
/// </summary>
public sealed class ThreatDirector : MonoBehaviour
{
    public static ThreatDirector Instance { get; private set; }

    [SerializeField] private int nightId = 1;
    [SerializeField] private float leadInSeconds = 4f;
    [SerializeField] private float checkDelaySeconds = 1.4f;
    [SerializeField] private float inspectionSeconds = 5f;
    [SerializeField] private float fakeDepartureSeconds = 2f;
    [SerializeField] private float recheckSeconds = 3f;
    [SerializeField] private float shadowDefenceSeconds = 6f;
    [SerializeField] private float shadowHoldSeconds = 2f;

    private ThreatScheduler scheduler;
    private bool encounterActive;
    private bool encounterSurvived;

    public bool IsEncounterActive => encounterActive;
    public ThreatKind? ActiveThreat => scheduler?.ActiveThreat;
    public int MotherSurvivals { get; private set; }
    public int FatherSurvivals { get; private set; }
    public int ShadowDefences { get; private set; }
    public float FlashlightProgress { get; private set; }
    public event System.Action<ThreatKind, bool> EncounterCompleted;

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
        scheduler = new ThreatScheduler(Mathf.Clamp(nightId, 1, 3));
        MotherSurvivals = 0;
        FatherSurvivals = 0;
        ShadowDefences = 0;
    }

    private void Update()
    {
        if (scheduler == null || encounterActive || NightController.Instance == null)
        {
            return;
        }

        NightController night = NightController.Instance;
        if (night.IsTerminal || night.Phase != NightPhase.Playing)
        {
            return;
        }

        scheduler.Tick(Time.deltaTime);
        ThreatKind? due = scheduler.PickDue();
        if (due.HasValue)
        {
            StartEncounter(due.Value);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void StartEncounter(ThreatKind kind)
    {
        encounterActive = true;
        scheduler.BeginEncounter(kind);
        StartCoroutine(RunEncounter(kind));
    }

    private IEnumerator RunEncounter(ThreatKind kind)
    {
        NightController night = NightController.Instance;
        AudioManagerScript audio = AudioManagerScript.Instance;

        night.SetPhase(NightPhase.MusicLeadIn);
        if (audio != null)
        {
            audio.PlayEnemyMusic(kind);
            if (kind != ThreatKind.Shadow)
            {
                audio.PlaySFX(SoundIds.ParentFootsteps);
            }
        }

        yield return new WaitForSeconds(leadInSeconds);
        while(night.IsPaused && !night.IsTerminal) yield return null;

        if (night.IsTerminal)
        {
            EndEncounter(false, kind);
            yield break;
        }

        encounterSurvived = false;
        switch (kind)
        {
            case ThreatKind.Mother:
                yield return StartCoroutine(MotherEncounter());
                break;
            case ThreatKind.Father:
                yield return StartCoroutine(FatherEncounter());
                break;
            case ThreatKind.Shadow:
                yield return StartCoroutine(ShadowEncounter());
                break;
        }

        while (night.IsPaused && !night.IsTerminal) yield return null;
        EndEncounter(encounterSurvived, kind);
    }

    private IEnumerator MotherEncounter()
    {
        NightController night = NightController.Instance;
        ParentScript parent = ParentScript.Instance;
        AudioManagerScript audio = AudioManagerScript.Instance;

        night.SetPhase(NightPhase.Inspection);
        if (parent != null)
        {
            parent.SetChecking(true);
        }

        if (audio != null)
        {
            audio.PlaySFX(SoundIds.ParentCheck);
        }

        yield return new WaitForSeconds(checkDelaySeconds);
        while (night.IsPaused && !night.IsTerminal) yield return null;
        if (night.IsTerminal)
        {
            encounterSurvived = false;
            yield break;
        }

        if (audio != null)
        {
            audio.PlaySFX(SoundIds.ParentBreathe);
        }

        yield return StartCoroutine(SafetyPhase(inspectionSeconds));
        while (night.IsPaused && !night.IsTerminal) yield return null;
        encounterSurvived = phaseSafe;
    }

    private IEnumerator FatherEncounter()
    {
        NightController night = NightController.Instance;
        ParentScript parent = ParentScript.Instance;
        AudioManagerScript audio = AudioManagerScript.Instance;

        night.SetPhase(NightPhase.Inspection);
        if (parent != null)
        {
            parent.SetChecking(true);
        }

        if (audio != null)
        {
            audio.PlaySFX(SoundIds.ParentCheck);
        }

        yield return new WaitForSeconds(checkDelaySeconds);
        while (night.IsPaused && !night.IsTerminal) yield return null;
        if (night.IsTerminal)
        {
            encounterSurvived = false;
            yield break;
        }

        if (audio != null)
        {
            audio.PlaySFX(SoundIds.ParentBreathe);
        }

        yield return StartCoroutine(SafetyPhase(inspectionSeconds));
        while (night.IsPaused && !night.IsTerminal) yield return null;
        if (!phaseSafe)
        {
            encounterSurvived = false;
            yield break;
        }

        night.SetPhase(NightPhase.FakeDeparture);
        if (parent != null)
        {
            parent.SetChecking(false);
        }

        if (audio != null)
        {
            audio.PlaySFX(SoundIds.ParentLeave);
            audio.PlaySFX(SoundIds.ParentRunningFootsteps);
        }

        yield return StartCoroutine(WaitEncounterDuration(fakeDepartureSeconds));
        while (night.IsPaused && !night.IsTerminal) yield return null;
        if (night.IsTerminal)
        {
            encounterSurvived = false;
            yield break;
        }

        night.SetPhase(NightPhase.Recheck);
        if (parent != null)
        {
            parent.SetChecking(true);
        }

        if (audio != null)
        {
            audio.PlaySFX(SoundIds.ParentCheck);
        }

        yield return new WaitForSeconds(checkDelaySeconds);
        while (night.IsPaused && !night.IsTerminal) yield return null;
        if (night.IsTerminal)
        {
            encounterSurvived = false;
            yield break;
        }

        if (audio != null)
        {
            audio.PlaySFX(SoundIds.ParentBreathe);
        }

        yield return StartCoroutine(SafetyPhase(recheckSeconds));
        encounterSurvived = phaseSafe;
    }

    private IEnumerator ShadowEncounter()
    {
        NightController night = NightController.Instance;
        night.SetPhase(NightPhase.Defence);

        float elapsed = 0f;
        float held = 0f;
        while (elapsed < shadowDefenceSeconds || night.IsPaused)
        {
            if (night.IsTerminal)
            {
                encounterSurvived = false;
                yield break;
            }

            if (night.IsPaused || night.Phase == NightPhase.Menu) { yield return null; continue; }
            PlayerScript player = PlayerScript.Instance;
            bool validFrame = player != null
                && !player.IsPhoneOn()
                && player.GetEyesOpenValue() > 0.1f
                && player.IsFlashlightHeld;

            float step = Mathf.Min(Time.deltaTime, Mathf.Max(0, shadowDefenceSeconds - elapsed));
            held = validFrame ? held + step : 0f;
            FlashlightProgress = Mathf.Clamp01(held / shadowHoldSeconds);
            if (held >= shadowHoldSeconds || Mathf.Approximately(held, shadowHoldSeconds))
            {
                encounterSurvived = true;
                yield break;
            }

            elapsed += step;
            yield return null;
        }

        encounterSurvived = false;
    }

    private IEnumerator WaitEncounterDuration(float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration || (NightController.Instance != null && NightController.Instance.IsPaused))
        {
            if (NightController.Instance == null || NightController.Instance.IsTerminal)
            {
                yield break;
            }

            if (NightController.Instance.IsPaused || NightController.Instance.Phase == NightPhase.Menu)
            {
                yield return null;
                continue;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }
    }

    private IEnumerator SafetyPhase(float duration)
    {
        phaseSafe = true;
        float elapsed = 0f;
        while (elapsed < duration || (NightController.Instance != null && NightController.Instance.IsPaused))
        {
            if (NightController.Instance == null || NightController.Instance.IsTerminal)
            {
                phaseSafe = false;
                yield break;
            }

            if (NightController.Instance.IsPaused || NightController.Instance.Phase == NightPhase.Menu) { yield return null; continue; }
            PlayerScript player = PlayerScript.Instance;
            if (player == null || !IsSafe(player))
            {
                phaseSafe = false;
                yield break;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }
    }

    private bool phaseSafe;

    private static bool IsSafe(PlayerScript player)
    {
        return player.GetEyesOpenValue() <= 0.1f
            && !player.IsPhoneOn()
            && !player.IsHoldingPhone();
    }

    private void EndEncounter(bool survived, ThreatKind kind)
    {
        encounterActive = false;
        FlashlightProgress = 0;
        scheduler.EndEncounter(survived);

        if (survived)
        {
            switch (kind)
            {
                case ThreatKind.Mother:
                    MotherSurvivals++;
                    break;
                case ThreatKind.Father:
                    FatherSurvivals++;
                    break;
                case ThreatKind.Shadow:
                    ShadowDefences++;
                    break;
            }
        }

        if (ParentScript.Instance != null)
        {
            ParentScript.Instance.SetChecking(false);
        }

        AudioManagerScript audio = AudioManagerScript.Instance;
        if (audio != null)
        {
            audio.StopEnemyMusic();
            if (survived && kind != ThreatKind.Shadow)
            {
                audio.PlaySFX(SoundIds.ParentLeave);
            }
        }

        NightController night = NightController.Instance;
        if (night == null || night.IsTerminal)
        {
            return;
        }

        if (survived)
        {
            night.SetPhase(NightPhase.Playing);
        }
        else
        {
            DefeatCause cause = kind == ThreatKind.Mother
                ? DefeatCause.Mother
                : kind == ThreatKind.Father ? DefeatCause.Father : DefeatCause.Shadow;
            night.ReportEnemyFailure(cause);
        }
    }
}
