using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Contact marks follow the illustrated glass, including its letterboxing.</summary>
public sealed class LessonGestureDemo : MonoBehaviour
{
    public AspectRatioFitter plateBounds;
    public Image firstContact, secondContact;
    [Min(.1f)] public float swipeSeconds = .85f;
    [Min(.1f)] public float pauseSeconds = .65f;
    public Vector2 phoneLow = new Vector2(.565f, .46f);
    public Vector2 phoneHigh = new Vector2(.565f, .69f);
    public Vector2 leftFinger = new Vector2(.365f, .43f);
    public Vector2 rightFinger = new Vector2(.60f, .44f);
    public Vector2 flashlight = new Vector2(.77f, .86f);
    private int lesson;
    private Tween cycle;
    private bool reduced;

    public void Show(int index, Sprite plate)
    {
        lesson = index;
        plateBounds.aspectRatio = plate.rect.width / plate.rect.height;
        if (isActiveAndEnabled) Begin();
    }

    private void OnEnable() => Begin();

    private void Update()
    {
        if (reduced != UiRoot.ReducedMotion) Begin();
    }

    private void Begin()
    {
        if (cycle.isAlive) cycle.Stop();
        reduced = UiRoot.ReducedMotion;
        secondContact.gameObject.SetActive(lesson == 1);
        float duration = lesson == 0 ? 2 * (swipeSeconds + pauseSeconds) :
            lesson == 2 ? 2 + pauseSeconds : 2.8f;
        Draw(reduced ? duration : 0);
        if (!reduced)
            cycle = Tween.Custom(this, 0f, duration, duration, (demo, seconds) => demo.Draw(seconds),
                Ease.Linear, cycles: -1, useUnscaledTime: true);
    }

    private void Draw(float seconds)
    {
        if (lesson == 0)
        {
            float up = Mathf.SmoothStep(0, 1, seconds / swipeSeconds);
            float down = Mathf.SmoothStep(0, 1, (seconds - swipeSeconds - pauseSeconds) / swipeSeconds);
            Place(firstContact, Vector2.Lerp(phoneLow, phoneHigh, reduced ? .5f : up - down), .065f);
        }
        else if (lesson == 1)
        {
            // Both contacts stay on the glass throughout the parent's visit.
            float breath = reduced ? 0 : .003f * (1 - Mathf.Cos(seconds * 2 * Mathf.PI / 2.8f));
            Place(firstContact, leftFinger, .11f + breath);
            Place(secondContact, rightFinger, .11f + breath);
        }
        else
        {
            Place(firstContact, flashlight, .105f);
            firstContact.fillAmount = reduced ? 1 : Mathf.Clamp01(seconds / 2);
        }
    }

    private void Place(Image mark, Vector2 point, float diameter)
    {
        var half = new Vector2(diameter, diameter * plateBounds.aspectRatio) * .5f;
        var rect = mark.rectTransform;
        rect.anchorMin = point - half;
        rect.anchorMax = point + half;
        if (lesson != 2) mark.fillAmount = 1;
    }

    private void OnDisable()
    {
        if (cycle.isAlive) cycle.Stop();
    }
}
