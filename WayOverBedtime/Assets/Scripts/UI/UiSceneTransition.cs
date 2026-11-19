using System.Collections;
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
        var cover = new GameObject("Fade", typeof(RectTransform), typeof(Image));
        cover.transform.SetParent(transform, false);
        UiFactory.Stretch(cover.GetComponent<RectTransform>());
        var graphic = cover.GetComponent<Image>();
        float duration = UiRoot.ReducedMotion ? .08f : .18f;
        for (float t = 0; t < duration; t += Time.unscaledDeltaTime) { graphic.color = new Color(.07f,.067f,.059f,t/duration); yield return null; }
        graphic.color = new Color(.07f,.067f,.059f,1);
        Time.timeScale = 1;
        yield return SceneManager.LoadSceneAsync(scene);
        UiInputGate.CancelContacts();
        duration = UiRoot.ReducedMotion ? .08f : .22f;
        for (float t = 0; t < duration; t += Time.unscaledDeltaTime) { graphic.color = new Color(.07f,.067f,.059f,1-t/duration); yield return null; }
        Destroy(cover);
        IsLoading = false;
    }
    private void OnDestroy() { instance = null; IsLoading = false; }
}
