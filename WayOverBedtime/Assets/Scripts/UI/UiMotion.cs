using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public sealed class UiMotion : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler, IPointerEnterHandler, ISelectHandler, IDeselectHandler
{
    private Coroutine motion;
    private TMPro.TMP_Text caption;
    private Color idleColor;
    private void OnEnable()
    {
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
    public void OnPointerDown(PointerEventData data) { if(GetComponent<UnityEngine.UI.Selectable>()==null) return; Replace(Scale(.97f, .07f)); }
    public void OnPointerUp(PointerEventData data) { if(GetComponent<UnityEngine.UI.Selectable>()==null) return; Replace(Scale(1, .11f)); }
    public void OnPointerExit(PointerEventData data) { if(caption!=null) caption.color=idleColor; if(GetComponent<UnityEngine.UI.Selectable>()==null) return; Replace(Scale(1, .11f)); }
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
    private void OnDisable() { if (motion != null) StopCoroutine(motion); transform.localScale = Vector3.one; }
}
