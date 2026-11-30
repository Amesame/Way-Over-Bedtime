using UnityEngine;
using WayOverBedtime.Core;

/// <summary>One active-gameplay clock shared by the three minigame presentations.</summary>
public static class PandaPresentation
{
    public static bool CanAdvance(NightController night, PlayerScript player)
    {
        return night != null && player != null && !night.IsTerminal
            && (!night.IsPractice || PracticeController.Instance == null || PracticeController.Instance.MinigameActive)
            && (night.Phase == NightPhase.Playing || night.Phase == NightPhase.MusicLeadIn)
            && player.IsHoldingPhone() && player.IsPhoneOn() && player.GetEyesOpenValue() > .1f;
    }

    public static Sprite Frame(Sprite[] frames, float time, float frameDuration, Sprite fallback)
    {
        if (frames == null || frames.Length == 0) return fallback;
        Sprite frame = frames[Mathf.FloorToInt(time / frameDuration) % frames.Length];
        return frame != null ? frame : fallback;
    }
}

/// <summary>
/// Gameplay translation belongs to Anchor; all squash, lean and recoil belong to
/// the existing renderer beneath it. No Animator or independent Update writes here.
/// </summary>
public sealed class PandaVisualRig
{
    public Transform Anchor { get; }
    private readonly Transform visual;
    private readonly SpriteRenderer renderer;
    private readonly Vector3 scale;
    private readonly Quaternion rotation;
    private readonly Vector3 foot;
    private readonly bool registered;
    public float Height { get; }

    public PandaVisualRig(SpriteRenderer renderer)
    {
        this.renderer = renderer;
        registered = renderer.GetComponent<RegisteredSpriteAnchor>() != null;
        visual = renderer.transform;
        var anchor = new GameObject(visual.name);
        visual.name = "VisualRoot";
        Anchor = anchor.transform;
        Anchor.SetParent(visual.parent, false);
        Anchor.localPosition = visual.localPosition;
        visual.SetParent(Anchor, false);
        visual.localPosition = Vector3.zero;
        scale = visual.localScale;
        rotation = visual.localRotation;
        Height = renderer.sprite != null ? renderer.sprite.bounds.size.y * Mathf.Abs(scale.y) : 1f;
        foot = !registered && renderer.sprite != null
            ? rotation * Vector3.Scale(new Vector3(renderer.sprite.bounds.center.x, renderer.sprite.bounds.min.y, 0), scale)
            : Vector3.zero;
    }

    public void Pose(Vector3 offset, float width = 1f, float height = 1f, float roll = 0f)
    {
        visual.localScale = Vector3.Scale(scale, new Vector3(width, height, 1f));
        visual.localRotation = rotation * Quaternion.Euler(0, 0, roll);
        Vector3 spriteFoot = !registered && renderer.sprite != null
            ? new Vector3(renderer.sprite.bounds.center.x, renderer.sprite.bounds.min.y, 0) : Vector3.zero;
        Vector3 posedFoot = visual.localRotation * Vector3.Scale(spriteFoot, visual.localScale);
        visual.localPosition = offset + foot - posedFoot;
    }
}

/// <summary>Interruptible active-time lane tween; row boundaries always win over easing.</summary>
public sealed class PandaLaneTransition
{
    public const float Duration = .12f;
    public Vector3 Position { get; private set; }
    public float Lean { get; private set; }
    private Vector3 from, target;
    private float elapsed = Duration;

    public PandaLaneTransition(Vector3 initial) { Position = from = target = initial; }

    public void Begin(Vector3 destination)
    {
        from = Position;
        target = destination;
        elapsed = 0f;
    }

    public void Advance(float activeDelta, bool collisionDue)
    {
        if (activeDelta <= 0f) return;
        elapsed = collisionDue ? Duration : Mathf.Min(Duration, elapsed + activeDelta);
        float t = elapsed / Duration;
        Position = Vector3.Lerp(from, target, t * t * (3f - 2f * t));
        Lean = -Mathf.Sign(target.x - from.x) * Mathf.Sin(t * Mathf.PI) * 5f;
        if (elapsed >= Duration) { Position = target; Lean = 0f; }
    }
}
