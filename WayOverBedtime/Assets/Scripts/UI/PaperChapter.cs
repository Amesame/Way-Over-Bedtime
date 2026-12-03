using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class PaperChapter : MonoBehaviour
{
    [SerializeField] private Image stock;
    [SerializeField] private Sprite unlockedStock, lockedStock;
    [SerializeField] private TMP_Text[] labels;

    public void Configure(Image image, Sprite unlocked, Sprite locked, TMP_Text[] captions)
    {
        stock = image;
        unlockedStock = unlocked;
        lockedStock = locked;
        labels = captions;
    }

    public void Present(bool unlocked)
    {
        stock.sprite = unlocked ? unlockedStock : lockedStock;
        var theme = UiTheme.Production;
        foreach (var caption in labels) caption.color = unlocked ? theme.ink : theme.paper;
    }
}
