using UnityEngine;

/// <summary>Accepted attacks change HP immediately; this adapter only presents the result.</summary>
public sealed class FightPandaFeedback : MonoBehaviour
{
    public SpriteRenderer rabbit, panda;
    public Sprite idle, strike, normal, hurt;
    public SpriteRenderer impact;
    public Sprite rabbitRecovery, pandaRecovery;
    public Sprite[] rabbitIdleFrames, pandaIdleFrames;
    public SpriteSequence rabbitIdleSequence = new SpriteSequence(), pandaIdleSequence = new SpriteSequence();
    public SpriteSequence rabbitAttackSequence = new SpriteSequence(), pandaHitSequence = new SpriteSequence();

    private const float StrikeEnd = .09f;
    private const float ImpactEnd = .16f;
    private const float RecoveryEnd = .40f;
    private float attackTime = RecoveryEnd;
    private float activeTime;
    private PlayerScript subscribedPlayer;
    private PandaVisualRig rabbitVisual, pandaVisual;
    private Vector3 impactScale;

    private void Start()
    {
        if (rabbit != null) rabbitVisual = new PandaVisualRig(rabbit);
        if (panda != null) pandaVisual = new PandaVisualRig(panda);
        if (impact != null) { impactScale = impact.transform.localScale; impact.enabled = false; }
        Subscribe();
        ApplyView();
    }

    private void Subscribe()
    {
        if (subscribedPlayer == PlayerScript.Instance) return;
        if (subscribedPlayer != null) subscribedPlayer.AcceptedAttack -= OnHit;
        subscribedPlayer = PlayerScript.Instance;
        if (subscribedPlayer != null) subscribedPlayer.AcceptedAttack += OnHit;
    }

    private void OnDestroy()
    {
        if (subscribedPlayer != null) subscribedPlayer.AcceptedAttack -= OnHit;
    }

    private void OnHit()
    {
        attackTime = 0f;
        // The accepted hit is visible in the same frame, including a final blow.
        ApplyView();
    }

    private void Update()
    {
        Subscribe();
        if (!PandaPresentation.CanAdvance(NightController.Instance, PlayerScript.Instance)) return;
        activeTime += Time.deltaTime;
        attackTime = Mathf.Min(RecoveryEnd, attackTime + Time.deltaTime);
        ApplyView();
    }

    private void ApplyView()
    {
        bool attacking = attackTime < RecoveryEnd;
        bool contact = attackTime < ImpactEnd;
        float recovery = Mathf.Clamp01((attackTime - ImpactEnd) / (RecoveryEnd - ImpactEnd));
        float recoil = contact ? 1f - .35f * Mathf.Clamp01(attackTime / ImpactEnd) : (1f - recovery) * .65f;
        float strikeWeight = attackTime < StrikeEnd ? 1f : 1f - Mathf.Clamp01((attackTime - StrikeEnd) / (RecoveryEnd - StrikeEnd));
        if (!attacking) recoil = strikeWeight = 0f;
        if (rabbit != null)
        {
            Sprite pose = attacking ? (contact ? strike : (rabbitRecovery != null ? rabbitRecovery : idle))
                : PandaPresentation.Frame(rabbitIdleFrames, activeTime, .22f, idle);
            pose = attacking ? rabbitAttackSequence.Sample(attackTime / RecoveryEnd * rabbitAttackSequence.Duration, pose, false)
                : rabbitIdleSequence.Sample(activeTime, pose);
            if (pose != null) rabbit.sprite = pose;
        }
        if (panda != null)
        {
            Sprite pose = attacking ? (contact ? hurt : (pandaRecovery != null ? pandaRecovery : normal))
                : PandaPresentation.Frame(pandaIdleFrames, activeTime, .24f, normal);
            pose = attacking ? pandaHitSequence.Sample(attackTime / RecoveryEnd * pandaHitSequence.Duration, pose, false)
                : pandaIdleSequence.Sample(activeTime, pose);
            if (pose != null) panda.sprite = pose;
        }
        if (rabbitVisual != null)
        {
            float breath = attacking ? 0 : Mathf.Sin(activeTime * 3f) * .012f;
            rabbitVisual.Pose(UiRoot.ReducedMotion ? Vector3.zero : Vector3.right * rabbitVisual.Height * .045f * strikeWeight,
                UiRoot.ReducedMotion ? 1 : 1 + strikeWeight * .035f,
                UiRoot.ReducedMotion ? 1 : 1 - strikeWeight * .025f + breath,
                UiRoot.ReducedMotion ? 0 : -strikeWeight * 4f);
        }
        if (pandaVisual != null)
        {
            float breath = attacking ? 0 : Mathf.Sin(activeTime * 2.6f + .7f) * .012f;
            pandaVisual.Pose(UiRoot.ReducedMotion ? Vector3.zero : Vector3.right * pandaVisual.Height * .045f * recoil,
                UiRoot.ReducedMotion ? 1 : 1 + recoil * .05f,
                UiRoot.ReducedMotion ? 1 : 1 - recoil * .07f + breath,
                UiRoot.ReducedMotion ? 0 : -recoil * 5f);
        }
        if (impact != null)
        {
            impact.enabled = contact && !UiRoot.ReducedFlash;
            impact.transform.localScale = impactScale * (UiRoot.ReducedMotion ? 1f : Mathf.Lerp(.8f, 1.08f, attackTime / ImpactEnd));
        }
    }
}
