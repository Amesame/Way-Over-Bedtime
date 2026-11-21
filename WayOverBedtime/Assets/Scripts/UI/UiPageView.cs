using TMPro;
using UnityEngine;
using UnityEngine.UI;
public sealed class UiPageView : MonoBehaviour
{
    public TMP_Text title;
    public TMP_Text kicker;
    public TMP_Text description;
    public TMP_Text status;
    public RectTransform content;
    public Button primary;
    public Button secondary;
    public Button back;
    public Image illustration;
    public Image consequenceStock;
    public void Show() { gameObject.SetActive(true); transform.SetAsLastSibling(); }
    public void Hide() { gameObject.SetActive(false); }
}
