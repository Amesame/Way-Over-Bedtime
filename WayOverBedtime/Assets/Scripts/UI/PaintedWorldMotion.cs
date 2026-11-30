using UnityEngine;

/// <summary>Decorative motion follows the same active-phone clock as the actors.</summary>
public sealed class PaintedWorldMotion : MonoBehaviour
{
    public SpriteSequence sequence = new SpriteSequence();
    public SpriteRenderer target;
    public Vector2 travel;
    public float cycleSeconds = 5;
    public float phase;
    private Vector3 origin;
    private float clock;
    private void Start() { origin = transform.localPosition; }
    private void Update()
    {
        if (!PandaPresentation.CanAdvance(NightController.Instance, PlayerScript.Instance)) return;
        clock += Time.deltaTime;
        if (UiRoot.ReducedMotion) { transform.localPosition = origin; return; }
        if (target != null) target.sprite = sequence.Sample(clock + phase, target.sprite);
        float offset = Mathf.Repeat((clock + phase) / Mathf.Max(.01f, cycleSeconds), 1);
        transform.localPosition = origin + (Vector3)(travel * offset);
    }
}
