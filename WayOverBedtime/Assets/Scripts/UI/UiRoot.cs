using UnityEngine;
using UnityEngine.UI;
using WayOverBedtime.Data;

/// <summary>One scaler per scene; controls fit the safe area, art remains full bleed.</summary>
[RequireComponent(typeof(Canvas), typeof(CanvasScaler))]
public sealed class UiRoot : MonoBehaviour
{
    public RectTransform safeArea;
    public static float TextScale { get; private set; } = 1;
    public static bool ReducedMotion { get; private set; }
    public static bool ReducedFlash { get; private set; }
    public static float InterfaceEffectsVolume { get; private set; }
    public static int Revision { get; private set; }
    private Rect lastSafe;
    private Vector2 lastSize;
    private float lastKeyboard;
    private Canvas sceneCanvas;
    private float lastScale, lastPixelsPerDp;
#if UNITY_EDITOR
    public static float EditorDpiOverride;
    public static Rect? EditorSafeAreaOverride;
    public static float? EditorKeyboardHeight;
#endif
    public static Rect ScreenSafeArea
    {
        get
        {
#if UNITY_EDITOR
            if (EditorSafeAreaOverride.HasValue) return EditorSafeAreaOverride.Value;
#endif
            return Screen.safeArea;
        }
    }
    public static float KeyboardHeight
    {
        get
        {
#if UNITY_EDITOR
            if (EditorKeyboardHeight.HasValue) return EditorKeyboardHeight.Value;
#endif
            return TouchScreenKeyboard.visible ? TouchScreenKeyboard.area.height : 0;
        }
    }
    public static float PixelsPerDp
    {
        get
        {
            float dpi=Screen.dpi;
#if UNITY_EDITOR
            if(EditorDpiOverride>0) dpi=EditorDpiOverride;
#endif
            return dpi>0 ? dpi/160f : 1;
        }
    }
    public static void Apply(PreferencesData preferences)
    {
        // Text size is fixed: the layout targets one device and one scale.
        TextScale = 1f;
        ReducedMotion = preferences.reducedMotion;
        ReducedFlash = preferences.reducedFlash;
        InterfaceEffectsVolume = Mathf.Clamp01(preferences.effectsVolume);
        Revision++;
    }
    private void Awake()
    {
        sceneCanvas = GetComponent<Canvas>();
        var scaler = GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = .5f;
        new LocalStore().LoadPreferences(out var preferences);
        Apply(preferences);
        Refresh();
    }
    private void Update()
    {
        float keyboard = KeyboardHeight;
        // CanvasScaler can change after the first safe-area refresh for a resize.
        // Invalidate both physical touch minima and density-dependent text measurements.
        if (lastSafe != ScreenSafeArea || lastSize != new Vector2(Screen.width, Screen.height) || keyboard != lastKeyboard
            || !Mathf.Approximately(lastScale, sceneCanvas.scaleFactor) || !Mathf.Approximately(lastPixelsPerDp, PixelsPerDp))
            Refresh();
    }
    public void Refresh()
    {
        lastSafe = ScreenSafeArea;
        lastSize = new Vector2(Screen.width, Screen.height);
        lastKeyboard = KeyboardHeight;
        lastScale = sceneCanvas != null ? sceneCanvas.scaleFactor : 1;
        lastPixelsPerDp = PixelsPerDp;
        if (safeArea == null || Screen.width == 0 || Screen.height == 0) return;
        Rect area = lastSafe;
        if (lastKeyboard > 0) area.yMin = Mathf.Max(area.yMin, lastKeyboard);
        safeArea.anchorMin = new Vector2(area.xMin / Screen.width, area.yMin / Screen.height);
        safeArea.anchorMax = new Vector2(area.xMax / Screen.width, area.yMax / Screen.height);
        safeArea.offsetMin = safeArea.offsetMax = Vector2.zero;
        Revision++;
    }
}
