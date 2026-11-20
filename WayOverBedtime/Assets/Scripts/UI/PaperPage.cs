using System;
using PrimeTween;
using UnityEngine;

public sealed class PaperPage : MonoBehaviour
{
    [SerializeField] private CanvasGroup content;
    [SerializeField] private CanvasGroup light;
    [SerializeField] private CanvasGroup presentation;
    private Tween entrance, drift, transition;
    private PaperPage underlay;
    private int revision;
    private bool closing;
    public CanvasGroup Content => content;

    private void OnEnable()
    {
        if (presentation != null) presentation.alpha = 1;
        if (content != null)
        {
            content.alpha = UiRoot.ReducedMotion ? 1 : .08f;
            if (!UiRoot.ReducedMotion)
                entrance = Tween.Alpha(content, 1, UiTheme.Production.modalOpenSeconds,
                    Ease.OutCubic, useUnscaledTime: true);
        }
        ApplyMotion();
    }

    private void LateUpdate()
    {
        if (revision == UiRoot.Revision) return;
        ApplyMotion();
        if (UiRoot.ReducedMotion && transition.isAlive) transition.Complete();
    }

    private void ApplyMotion()
    {
        revision = UiRoot.Revision;
        if (light == null) return;
        if (drift.isAlive) drift.Stop();
        light.alpha = .12f;
        if (UiRoot.ReducedMotion) return;
        drift = Tween.Alpha(light, .27f, UiTheme.Production.moonlightCycleSeconds,
            Ease.InOutSine, cycles: -1, cycleMode: CycleMode.Yoyo, useUnscaledTime: true);
    }

    public void RevealOver(PaperPage outgoing)
    {
        if (presentation == null || outgoing == null || UiRoot.ReducedMotion)
        {
            if (outgoing != null) outgoing.gameObject.SetActive(false);
            return;
        }
        KeepBehind(outgoing);
        FinishContent();
        presentation.alpha = 0;
        presentation.interactable = false;
        transition = Tween.Alpha(presentation, 1, UiTheme.Production.modalOpenSeconds,
            Ease.OutCubic, useUnscaledTime: true).OnComplete(() =>
            {
                ReleaseUnderlay();
                outgoing.gameObject.SetActive(false);
                presentation.interactable = true;
            });
    }

    public void CloseOver(PaperPage incoming, Action completed)
    {
        if (closing) return;
        if (presentation == null || incoming == null || UiRoot.ReducedMotion)
        {
            completed();
            return;
        }
        if (transition.isAlive) transition.Stop();
        ReleaseUnderlay();
        closing = true;
        incoming.gameObject.SetActive(true);
        transform.SetAsLastSibling();
        KeepBehind(incoming);
        incoming.FinishContent();
        FinishContent();
        presentation.interactable = false;
        if (Mathf.Approximately(presentation.alpha, 0))
        {
            completed();
            return;
        }
        transition = Tween.Alpha(presentation, 0, UiTheme.Production.modalCloseSeconds,
            Ease.InOutSine, useUnscaledTime: true).OnComplete(completed);
    }

    private void KeepBehind(PaperPage page)
    {
        underlay = page;
        if (page.presentation == null) return;
        page.presentation.interactable = false;
        page.presentation.blocksRaycasts = false;
    }

    private void ReleaseUnderlay()
    {
        if (underlay != null && underlay.presentation != null)
        {
            underlay.presentation.interactable = true;
            underlay.presentation.blocksRaycasts = true;
        }
        underlay = null;
    }

    private void FinishContent()
    {
        if (entrance.isAlive) entrance.Stop();
        if (content != null) content.alpha = 1;
    }

    public void Close(Action completed)
    {
        if (closing) return;
        if (content == null || !isActiveAndEnabled || UiRoot.ReducedMotion)
        {
            completed();
            return;
        }

        closing = true;
        content.interactable = false;
        if (entrance.isAlive) entrance.Stop();
        if (Mathf.Approximately(content.alpha, 0))
        {
            completed();
            return;
        }
        entrance = Tween.Alpha(content, 0, UiTheme.Production.modalCloseSeconds,
            Ease.InQuad, useUnscaledTime: true).OnComplete(completed);
    }

    private void OnDisable()
    {
        if (entrance.isAlive) entrance.Stop();
        if (drift.isAlive) drift.Stop();
        if (transition.isAlive) transition.Stop();
        ReleaseUnderlay();
        closing = false;
        if (presentation != null)
        {
            presentation.alpha = 1;
            presentation.interactable = true;
            presentation.blocksRaycasts = true;
        }
        if (content != null)
        {
            content.alpha = 1;
            content.interactable = true;
        }
    }

    public void Configure(CanvasGroup frame, CanvasGroup moonlight, CanvasGroup page = null)
    {
        content = frame;
        light = moonlight;
        presentation = page;
    }
}
