using UnityEngine;

/// <summary>One sprite writer for full-canvas, registered thumb feedback.</summary>
public sealed class PaintedPhoneFeedback : MonoBehaviour
{
    public SpriteRenderer target;
    public Sprite idle;
    public SpriteSequence left = new SpriteSequence(), right = new SpriteSequence();
    private SpriteSequence active;
    private float elapsed;
    public void AcceptedTap(bool leftSide) { active = leftSide ? left : right; elapsed = 0; }
    private void LateUpdate()
    {
        if (target == null) return;
        if (active != null && PandaPresentation.CanAdvance(NightController.Instance, PlayerScript.Instance)) elapsed += Time.deltaTime;
        if (UiRoot.ReducedMotion || active == null || elapsed >= active.Duration) { target.sprite = idle; active = null; }
        else target.sprite = active.Sample(elapsed, idle, false);
    }
}
