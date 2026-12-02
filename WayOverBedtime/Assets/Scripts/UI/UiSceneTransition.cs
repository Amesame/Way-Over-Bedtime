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
        if (IsLoading) return false;
        if (string.IsNullOrEmpty(scene) || !Application.CanStreamedLevelBeLoaded(scene))
        {
            var root = Object.FindFirstObjectByType<UiRoot>();
            if (root != null) UiDialog.Confirm(root.transform,"Could not open this night", "Return Home and choose a night again.","Home",() => Load("TitleScene"));
            return false;
        }
        var curtain = Resources.Load<CanvasGroup>("UI/SceneCurtain");
        if (curtain == null)
        {
            Debug.LogError("SceneCurtain prefab is missing. Author the Under the Covers play presentation in Edit Mode.");
            var root = Object.FindFirstObjectByType<UiRoot>();
            if (root != null) UiDialog.Notice(root.transform,"Unable to load", "The transition resource is missing. Restart the game.");
            return false;
        }
        if (instance == null)
        {
            var go = new GameObject("SceneTransition", typeof(Canvas), typeof(GraphicRaycaster));
            instance = go.AddComponent<UiSceneTransition>();
            var canvas = go.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 32000;
            DontDestroyOnLoad(go);
        }
        IsLoading = true;
        UiInputGate.CancelContacts();
        instance.StartCoroutine(instance.Change(scene,curtain));
        return true;
    }
    private IEnumerator Change(string scene,CanvasGroup curtain)
    {
        var group = Instantiate(curtain,transform,false);
        group.alpha = 0;
        var theme = UiTheme.Production;
        if (!UiRoot.ReducedMotion)
        {
            var fade = Tween.Alpha(group, 1, theme.modalOpenSeconds, Ease.OutCubic, useUnscaledTime: true);
            while (fade.isAlive) yield return null;
        }
        group.alpha = 1;
        Time.timeScale = 1;
        yield return SceneManager.LoadSceneAsync(scene);
        UiInputGate.CancelContacts();
        if (!UiRoot.ReducedMotion)
        {
            var fade = Tween.Alpha(group, 0, theme.modalCloseSeconds, Ease.InOutSine, useUnscaledTime: true);
            while (fade.isAlive) yield return null;
        }
        Destroy(group.gameObject);
        IsLoading = false;
    }
    private void OnDestroy() { instance = null; IsLoading = false; }
}
