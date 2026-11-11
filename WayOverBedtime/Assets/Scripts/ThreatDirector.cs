using System.Collections;
using UnityEngine;
using WayOverBedtime.Core;

/// <summary>
/// C7: owns Mother/Father/Shadow clocks, safety evaluation and encounter phases.
/// The baseline extraction implements the Mother encounter; Father and Shadow
/// are added in the threat work package without moving logic back into C3.
/// </summary>
public sealed class ThreatDirector : MonoBehaviour
{
    public static ThreatDirector Instance { get; private set; }

    [SerializeField] private float minParentCheckInterval = 15f;
    [SerializeField] private float maxParentCheckInterval = 30f;
    [SerializeField] private float leadInSeconds = 4f;
    [SerializeField] private float inspectionSeconds = 5f;
    [SerializeField] private float postEncounterGraceSeconds = 4f;

    private Coroutine threatLoop;
    private bool encounterActive;

    public bool IsEncounterActive => encounterActive;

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
        threatLoop = StartCoroutine(ThreatLoop());
    }

    private void OnDestroy()
    {
        if (threatLoop != null)
        {
            StopCoroutine(threatLoop);
        }

        if (Instance == this)
        {
            Instance = null;
        }
    }

    private IEnumerator ThreatLoop()
    {
        while (true)
        {
            if (NightController.Instance == null)
            {
                yield return null;
                continue;
            }

            if (NightController.Instance.IsTerminal)
            {
                yield break;
            }

            yield return new WaitForSeconds(Random.Range(minParentCheckInterval, maxParentCheckInterval));

            if (NightController.Instance.IsTerminal)
            {
                yield break;
            }

            AudioManagerScript audio = AudioManagerScript.Instance;
            if (audio != null)
            {
                audio.PlaySFX(audio.parentFootstepsClip);
                audio.PlayEnemyMusic(audio.parentCheckClip);
            }

            NightController.Instance.SetPhase(NightPhase.MusicLeadIn);
            yield return new WaitForSeconds(leadInSeconds);

            if (NightController.Instance.IsTerminal)
            {
                if (audio != null)
                {
                    audio.StopEnemyMusic();
                }

                yield break;
            }

            yield return StartCoroutine(MotherEncounter());

            if (NightController.Instance == null || NightController.Instance.IsTerminal)
            {
                yield break;
            }

            yield return new WaitForSeconds(postEncounterGraceSeconds);
        }
    }

    private IEnumerator MotherEncounter()
    {
        NightController night = NightController.Instance;
        ParentScript parent = ParentScript.Instance;

        encounterActive = true;
        night.SetPhase(NightPhase.Inspection);
        if (parent != null)
        {
            parent.SetChecking(true);
        }

        float elapsed = 0f;
        while (elapsed < inspectionSeconds)
        {
            if (night == null || night.IsTerminal)
            {
                EndEncounter(false);
                yield break;
            }

            PlayerScript player = PlayerScript.Instance;
            if (player == null || !IsSafe(player))
            {
                EndEncounter(false);
                night.ReportEnemyFailure(DefeatCause.Mother);
                yield break;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        EndEncounter(true);
        night.SetPhase(NightPhase.Playing);
    }

    private static bool IsSafe(PlayerScript player)
    {
        return player.GetEyesOpenValue() <= 0.1f
            && !player.IsPhoneOn()
            && !player.IsHoldingPhone();
    }

    private void EndEncounter(bool survived)
    {
        encounterActive = false;

        if (ParentScript.Instance != null)
        {
            ParentScript.Instance.SetChecking(false);
        }

        AudioManagerScript audio = AudioManagerScript.Instance;
        if (audio != null)
        {
            audio.StopEnemyMusic();
            if (survived)
            {
                audio.PlaySFX(audio.parentLeaveClip);
            }
        }
    }
}
