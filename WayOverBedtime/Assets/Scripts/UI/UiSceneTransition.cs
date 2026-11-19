using System.Collections;
using PrimeTween;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class UiSceneTransition : MonoBehaviour
{
    public static bool IsLoading { get; private set; }
    private static UiSceneTransition instance;
    public static bool Load(string scene)
    {
        if (IsLoading || string.IsNullOrEmpty(scene) || !Application.CanStreamedLevelBeLoaded(scene)) return false;
        if (instance == null)
        {
            var go = new GameObject("SceneTransition", typeof(Canvas), typeof(GraphicRaycaster));
            instance = go.AddComponent<UiSceneTransition>();
            var canvas = go.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 32000;
            DontDestroyOnLoad(go);
        }
        IsLoading = true;
        UiInputGate.CancelContacts();
        instance.StartCoroutine(instance.Change(scene));
        return true;
    }
    private IEnumerator Change(string scene)
    {
        var cover = new GameObject("Charcoal Curtain", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        cover.transform.SetParent(transform, false);
        UiFactory.Stretch(cover.GetComponent<RectTransform>());
        var backing = cover.GetComponent<Image>();
        var group = cover.GetComponent<CanvasGroup>();
        group.alpha = 0;
        var theme = UiTheme.Production;
        backing.color = theme.night;
        if (theme.transitionBackdrop != null)
        {
            var plate = UiFactory.Fill(cover.transform, "Moonlit room", new Color(1,1,1,.82f));
            plate.sprite = theme.transitionBackdrop;
            plate.raycastTarget = false;
            var fit = plate.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = theme.transitionBackdrop.rect.width / theme.transitionBackdrop.rect.height;
        }
        if (!UiRoot.ReducedMotion)
        {
            var fade = Tween.Alpha(group, 1, .18f, Ease.OutCubic, useUnscaledTime: true);
            while (fade.isAlive) yield return null;
        }
        group.alpha = 1;
        Time.timeScale = 1;
        yield return SceneManager.LoadSceneAsync(scene);
        UiInputGate.CancelContacts();
        if (!UiRoot.ReducedMotion)
        {
            var fade = Tween.Alpha(group, 0, .22f, Ease.InOutSine, useUnscaledTime: true);
            while (fade.isAlive) yield return null;
        }
        Destroy(cover);
        IsLoading = false;
    }
    private void OnDestroy() { instance = null; IsLoading = false; }
}
