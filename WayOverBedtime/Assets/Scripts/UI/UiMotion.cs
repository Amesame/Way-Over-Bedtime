using System.Collections;
using PrimeTween;
using UnityEngine;
using UnityEngine.EventSystems;

public sealed class UiMotion : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler, IPointerEnterHandler, ISelectHandler, IDeselectHandler
{
    [SerializeField] private RectTransform paperArtwork;
    private Tween paperTween;
    private Vector3 paperRestScale;
    private Coroutine motion;
    private TMPro.TMP_Text caption;
    private Color idleColor;
    private void OnEnable()
    {
        if (paperArtwork != null) paperRestScale = paperArtwork.localScale;
        if(GetComponent<UnityEngine.UI.Selectable>()==null) return;
        caption=GetComponentInChildren<TMPro.TMP_Text>();
        if(caption!=null) idleColor=caption.color;
    }
    public void OnPointerEnter(PointerEventData data) { if(caption!=null && GetComponent<UnityEngine.UI.Selectable>().IsInteractable()) caption.color=UiTheme.Current.lamplight; }
    public void OnSelect(BaseEventData data) { if(caption!=null && GetComponent<UnityEngine.UI.Selectable>().IsInteractable()) caption.color=UiTheme.Current.lamplight; }
    public void OnDeselect(BaseEventData data) { if(caption!=null) caption.color=idleColor; }
    public static void Reveal(GameObject target)
    {
        var motion = target.GetComponent<UiMotion>();
        if (motion == null) motion = target.AddComponent<UiMotion>();
        motion.Replace(motion.Fade());
    }
    private void Replace(IEnumerator next) { if (motion != null) StopCoroutine(motion); motion = StartCoroutine(next); }
    public void OnPointerDown(PointerEventData data) => SetPressed(true);
    public void OnPointerUp(PointerEventData data) => SetPressed(false);
    public void OnPointerExit(PointerEventData data)
    {
        if (caption != null) caption.color = idleColor;
        SetPressed(false);
    }

    private void SetPressed(bool pressed)
    {
        var control = GetComponent<UnityEngine.UI.Selectable>();
        if (control == null || (pressed && !control.IsInteractable())) return;
        if (paperArtwork == null)
        {
            Replace(Scale(pressed ? .97f : 1, pressed ? .07f : .11f));
            return;
        }

        if (paperTween.isAlive) paperTween.Stop();
        if (UiRoot.ReducedMotion)
        {
            paperArtwork.localScale = paperRestScale;
            return;
        }

        var theme = UiTheme.Current;
        if (theme == null) return;
        paperTween = Tween.Scale(paperArtwork, paperRestScale * (pressed ? theme.pressedScale : 1),
            pressed ? theme.pressSeconds : theme.releaseSeconds,
            pressed ? theme.pressEase : theme.releaseEase, useUnscaledTime: true);
    }
    private IEnumerator Scale(float target, float duration)
    {
        Vector3 start = transform.localScale;
        for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
        { transform.localScale = Vector3.Lerp(start, Vector3.one * (UiRoot.ReducedMotion ? 1 : target), t / duration); yield return null; }
        transform.localScale = Vector3.one * (UiRoot.ReducedMotion ? 1 : target);
    }
    private IEnumerator Fade()
    {
        var group = GetComponent<CanvasGroup>();
        if (group == null) group = gameObject.AddComponent<CanvasGroup>();
        float duration = UiRoot.ReducedMotion ? .08f : .18f;
        for (float t = 0; t < duration; t += Time.unscaledDeltaTime) { group.alpha = t / duration; yield return null; }
        group.alpha = 1;
    }
    private void OnDisable()
    {
        if (motion != null) StopCoroutine(motion);
        if (paperTween.isAlive) paperTween.Stop();
        if (paperArtwork != null) paperArtwork.localScale = paperRestScale;
        else transform.localScale = Vector3.one;
    }
}
