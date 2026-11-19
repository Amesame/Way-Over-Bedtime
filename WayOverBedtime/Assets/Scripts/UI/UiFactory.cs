using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Shared construction used by the editor authoring tools and dynamic list rows.</summary>
public static class UiFactory
{
    public static RectTransform Rect(Transform parent, string name)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false); rect.localScale = Vector3.one; return rect;
    }
    public static void Stretch(RectTransform rect)
    { rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero; }
    public static LayoutElement Layout(GameObject go, float height = -1, float width = -1, float flexible = 0)
    {
        var element = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
        element.preferredHeight = height; element.preferredWidth = width; element.flexibleWidth = flexible; return element;
    }
    public static RectTransform Stack(Transform parent, string name, int padding = 0, int gap = 16)
    {
        var rect = Rect(parent, name); var group = rect.gameObject.AddComponent<VerticalLayoutGroup>();
        group.padding = new RectOffset(padding,padding,padding,padding); group.spacing = gap;
        group.childControlHeight = group.childControlWidth = true; group.childForceExpandHeight = false; group.childForceExpandWidth = true;
        return rect;
    }
    public static RectTransform Row(Transform parent, string name, int gap = 16)
    {
        var rect = Rect(parent, name); var group = rect.gameObject.AddComponent<HorizontalLayoutGroup>();
        group.spacing = gap; group.childControlHeight = group.childControlWidth = true;
        group.childForceExpandHeight = false; group.childForceExpandWidth = true;
        return rect;
    }
    public static Image Fill(Transform parent, string name, Color color)
    {
        var rect = Rect(parent,name); var image = rect.gameObject.AddComponent<Image>();
        image.color = color; image.raycastTarget = false;

        return image;
    }
    public static TMP_Text Text(Transform parent, string name, string value, float size = 28, bool heading = false)
    {
        var rect = Rect(parent, name); var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
        var theme = parent != null && parent.GetComponentInParent<PaperPage>(true) != null
            ? UiTheme.Production : UiTheme.Current;
        if (theme != null)
        {
            text.font = heading ? theme.headingFont : theme.bodyFont;
            if (text.font != null) text.fontSharedMaterial = text.font.material;
        }
        text.text = value; text.fontSize = size; text.color = theme != null ? theme.paper : Color.white;
        text.raycastTarget = false; text.enableAutoSizing = false; text.richText = false;
        text.textWrappingMode = TextWrappingModes.Normal; text.overflowMode = TextOverflowModes.Overflow;
        var metrics = rect.gameObject.AddComponent<UiText>(); metrics.baseSize = size;
        return text;
    }
    public static Button Button(Transform parent, string name, string value, bool primary = false)
    {
        var theme = parent != null && parent.GetComponentInParent<PaperPage>(true) != null
            ? UiTheme.Production : UiTheme.Current;
        var image = Fill(parent, name, theme != null ? (primary ? new Color(.94f,.88f,.77f,.12f) : new Color(0,0,0,.04f)) : Color.gray);
        image.raycastTarget = true;
        var button = image.gameObject.AddComponent<Button>(); button.targetGraphic = image;
        var colors = button.colors;
        colors.highlightedColor = new Color(1,.94f,.82f); colors.pressedColor = new Color(.8f,.7f,.55f);
        colors.disabledColor = new Color(.5f,.5f,.5f); button.colors = colors;
        var text = Text(image.transform,"Label",value);
        if (theme == UiTheme.Production && theme.primaryPaper != null)
        {
            image.sprite = primary ? theme.primaryPaper : theme.secondaryPaper;
            image.color = Color.white;
            text.font = theme.headingFont;
            text.fontSharedMaterial = text.font.material;
        }
        else if (theme != null && theme.semiboldFont != null) text.font=theme.semiboldFont;
        text.color = theme != null ? (primary && theme.primaryPaper != null ? theme.ink : theme.paper) : Color.white;
        text.alignment = TextAlignmentOptions.Center;
        Stretch(text.rectTransform); text.rectTransform.offsetMin = new Vector2(16,4); text.rectTransform.offsetMax = new Vector2(-16,-4);
        Layout(image.gameObject,64,-1,0);
        image.gameObject.AddComponent<UiButtonState>(); image.gameObject.AddComponent<UiTouchTarget>().baseHeight=64; image.gameObject.AddComponent<UiMotion>();
        return button;
    }
    public static ScrollRect Scroll(Transform parent, string name, out RectTransform content)
    {
        var rect = Rect(parent,name); Stretch(rect);
        var scroll = rect.gameObject.AddComponent<ScrollRect>(); scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped; scroll.scrollSensitivity = 40;
        var viewport = Fill(rect,"Viewport",new Color(0,0,0,.01f)); viewport.raycastTarget = true;
        Stretch(viewport.rectTransform); viewport.gameObject.AddComponent<RectMask2D>();
        content = Stack(viewport.transform,"Content",0,24);
        content.anchorMin = new Vector2(0,1); content.anchorMax = Vector2.one; content.pivot = new Vector2(.5f,1);
        content.sizeDelta = Vector2.zero;
        content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.viewport = viewport.rectTransform; scroll.content = content; return scroll;
    }
    public static Slider Slider(Transform parent, string name)
    {
        var rect = Rect(parent,name); Layout(rect.gameObject,80); rect.gameObject.AddComponent<UiTouchTarget>();
        var slider = rect.gameObject.AddComponent<Slider>();
        var track = Fill(rect,"Track",UiTheme.Current.border); track.sprite=null; Stretch(track.rectTransform);
        track.rectTransform.anchorMin = new Vector2(0,.45f); track.rectTransform.anchorMax = new Vector2(1,.55f);
        var hit = rect.gameObject.AddComponent<Image>(); hit.color = Color.clear; hit.raycastTarget = true;
        var fillArea = Rect(rect,"FillArea"); Stretch(fillArea); fillArea.anchorMin=new Vector2(0,.45f); fillArea.anchorMax=new Vector2(1,.55f); fillArea.offsetMin = new Vector2(16,0); fillArea.offsetMax = new Vector2(-16,0);
        var fill = Fill(fillArea,"Fill",UiTheme.Current.lamplight); fill.sprite=null; Stretch(fill.rectTransform);
        var area = Rect(rect,"HandleArea"); Stretch(area); area.anchorMin=new Vector2(0,.5f); area.anchorMax=new Vector2(1,.5f); area.offsetMin = new Vector2(16,0); area.offsetMax = new Vector2(-16,0);
        var handle = Fill(area,"Handle",UiTheme.Current.paper); handle.sprite=null; handle.raycastTarget = true; handle.rectTransform.sizeDelta = new Vector2(24,48);
        slider.fillRect = fill.rectTransform; slider.handleRect = handle.rectTransform; slider.targetGraphic = handle;
        return slider;
    }
    public static TMP_InputField Input(Transform parent, string name)
    {
        var image = Fill(parent,name,UiTheme.Current.raised); image.raycastTarget = true;
        Layout(image.gameObject,88); image.gameObject.AddComponent<UiTouchTarget>();
        var input = image.gameObject.AddComponent<TMP_InputField>(); input.characterLimit = 16;
        var viewport = Rect(image.transform,"TextArea"); Stretch(viewport); viewport.offsetMin = new Vector2(24,6); viewport.offsetMax = new Vector2(-24,-6);
        viewport.gameObject.AddComponent<RectMask2D>();
        var text = Text(viewport,"Text",""); Stretch(text.rectTransform); text.alignment = TextAlignmentOptions.MidlineLeft;
        var placeholder = Text(viewport,"Placeholder","Nickname (3–16)",24); Stretch(placeholder.rectTransform); placeholder.color = UiTheme.Current.agedPaper;
        input.textViewport = viewport; input.textComponent = text; input.placeholder = placeholder; input.richText = false;
        image.gameObject.AddComponent<UiKeyboardFocus>();
        return input;
    }
    public static void Clear(Transform parent)
    {
        for (int i=parent.childCount-1;i>=0;i--)
        { var child = parent.GetChild(i).gameObject; child.SetActive(false); if (Application.isPlaying) Object.Destroy(child); else Object.DestroyImmediate(child); }
    }
}
