using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class PaperControl : MonoBehaviour, IPointerDownHandler, IPointerUpHandler,
    IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    [SerializeField] private Selectable control;
    [SerializeField] private Image artwork;
    [SerializeField] private CanvasGroup focusMark;
    [SerializeField] private Sprite pressedArtwork;
    [SerializeField] private Image selectionMark;
    [SerializeField] private TMP_Text tabCaption;
    [SerializeField] private AudioSource feedback;
    private Tween pressTween, focusTween, markTween;
    private Sprite normal;
    private Vector3 restScale;
    private bool? selectedState;

    public void Configure(Selectable target, Image art, CanvasGroup focus,
        Sprite pressed, Image selection, TMP_Text caption, AudioSource sound)
    {
        control = target;
        artwork = art;
        focusMark = focus;
        pressedArtwork = pressed;
        selectionMark = selection;
        tabCaption = caption;
        feedback = sound;
    }

    private void Awake()
    {
        if (artwork != null)
        {
            normal = artwork.sprite;
            restScale = artwork.transform.localScale;
        }
        if (control is Button button) button.onClick.AddListener(PlayFeedback);
    }

    // A boundary keeps its place in the footer. Only a usable direction has a paper slip.
    public static void SetPageAvailable(Button button, bool available)
    {
        button.interactable = available;
        if (!button.TryGetComponent<PaperControl>(out var paper)) return;
        if (paper.artwork != null) paper.artwork.enabled = available;
        var caption = button.GetComponentInChildren<TMP_Text>(true);
        if (caption != null) caption.alpha = available ? 1f : .62f;
        if (!available && paper.isActiveAndEnabled) paper.Focus(false);
    }

    public void SetSelected(bool selected)
    {
        if (selectionMark == null || selectedState == selected) return;
        selectedState = selected;
        if (markTween.isAlive) markTween.Stop();
        if (tabCaption != null)
            tabCaption.color = selected ? UiTheme.Production.ink : UiTheme.Production.paper;
        var color = selectionMark.color;
        float opacity = selected ? 1 : 0;
        if (!isActiveAndEnabled || UiRoot.ReducedMotion || Mathf.Approximately(color.a, opacity))
        {
            color.a = opacity;
            selectionMark.color = color;
            return;
        }
        markTween = Tween.Alpha(selectionMark, opacity, .12f, Ease.OutQuad, useUnscaledTime: true);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left && control.IsInteractable()) Press(true);
    }
    public void OnPointerUp(PointerEventData eventData) => Press(false);
    public void OnPointerEnter(PointerEventData eventData) => Focus(control.IsInteractable());
    public void OnPointerExit(PointerEventData eventData)
    {
        Press(false);
        Focus(EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject);
    }
    public void OnSelect(BaseEventData eventData) => Focus(control.IsInteractable());
    public void OnDeselect(BaseEventData eventData) => Focus(false);

    private void Press(bool pressed)
    {
        if (artwork == null) return;
        if (pressTween.isAlive) pressTween.Stop();
        if (pressedArtwork != null) artwork.sprite = pressed ? pressedArtwork : normal;
        if (UiRoot.ReducedMotion)
        {
            artwork.transform.localScale = restScale;
            return;
        }
        var theme = UiTheme.Production;
        var scale = restScale * (pressed ? theme.pressedScale : 1);
        if ((artwork.transform.localScale - scale).sqrMagnitude < .000001f) return;
        pressTween = Tween.Scale(artwork.transform, scale,
            pressed ? theme.pressSeconds : theme.releaseSeconds,
            pressed ? theme.pressEase : theme.releaseEase, useUnscaledTime: true);
    }

    private void Focus(bool focused)
    {
        if (focusMark == null) return;
        if (focusTween.isAlive) focusTween.Stop();
        float alpha = focused ? 1 : 0;
        if (UiRoot.ReducedMotion || Mathf.Approximately(focusMark.alpha, alpha)) focusMark.alpha = alpha;
        else focusTween = Tween.Alpha(focusMark, alpha, .12f, Ease.OutQuad, useUnscaledTime: true);
    }

    private void PlayFeedback()
    {
        if (feedback != null && feedback.isActiveAndEnabled && UiRoot.InterfaceEffectsVolume > 0)
            feedback.PlayOneShot(feedback.clip, UiRoot.InterfaceEffectsVolume * .22f);
    }

    private void OnDisable()
    {
        if (pressTween.isAlive) pressTween.Stop();
        if (focusTween.isAlive) focusTween.Stop();
        if (markTween.isAlive) markTween.Complete();
        if (focusMark != null) focusMark.alpha = 0;
        if (artwork == null) return;
        if (pressedArtwork != null) artwork.sprite = normal;
        artwork.transform.localScale = restScale;
    }
}
