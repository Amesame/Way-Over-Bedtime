using TMPro;
using UnityEngine;

[CreateAssetMenu(menuName = "Way Over Bedtime/UI Theme")]
public sealed class UiTheme : ScriptableObject
{
    public TMP_FontAsset headingFont;
    public TMP_FontAsset bodyFont;
    public TMP_FontAsset semiboldFont;
    public Sprite panelSlice;
    public Sprite primaryPaper;
    public Sprite secondaryPaper;
    public Sprite pencilRule;
    public Sprite transitionBackdrop;
    public Color night = new Color32(18, 17, 15, 255);
    public Color charcoal = new Color32(32, 29, 25, 255);
    public Color raised = new Color32(43, 39, 33, 255);
    public Color paper = new Color32(240, 225, 198, 255);
    public Color agedPaper = new Color32(203, 184, 159, 255);
    public Color lamplight = new Color32(214, 174, 115, 255);
    public Color border = new Color32(125, 106, 83, 255);
    public Color dawn = new Color32(183, 195, 154, 255);
    public Color error = new Color32(219, 154, 141, 255);
    public Color ink = new Color32(34, 28, 23, 255);
    public float buttonHeight = 80;
    public float modalOpenSeconds = .18f;
    public float modalCloseSeconds = .14f;
    [Header("Paper control motion")]
    [Min(0)] public float pressSeconds = .07f;
    [Min(0)] public float releaseSeconds = .11f;
    [Range(.9f, 1)] public float pressedScale = .98f;
    public PrimeTween.Ease pressEase = PrimeTween.Ease.OutQuad;
    public PrimeTween.Ease releaseEase = PrimeTween.Ease.OutCubic;
    [Min(.1f)] public float moonlightCycleSeconds = 8f;
    private static UiTheme current;
    private static UiTheme production;
    // Existing screens keep their serialized resources until explicitly migrated.
    public static UiTheme Production => production != null ? production :
        (production = Resources.Load<UiTheme>("UI/UnderTheCoversTheme")) ?? Current;
    public static UiTheme Current => current != null ? current : current = Resources.Load<UiTheme>("UI/UiTheme");
}
