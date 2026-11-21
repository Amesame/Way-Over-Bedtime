using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>A reusable ruled entry for local records and online times.</summary>
public sealed class PaperLedgerRow : MonoBehaviour
{
    [SerializeField] private TMP_Text first, middle, last;
    [SerializeField] private LayoutElement firstColumn, lastColumn;

    public void Configure(TMP_Text start, TMP_Text detail, TMP_Text end, LayoutElement startColumn, LayoutElement endColumn)
    {
        first = start;
        middle = detail;
        last = end;
        firstColumn = startColumn;
        lastColumn = endColumn;
    }

    public void Present(string label, string detail, string value, bool ranking, Color accent)
    {
        first.text = label;
        first.color = accent;
        middle.text = detail;
        last.text = value;
        firstColumn.flexibleWidth = ranking ? .20f : .24f;
        lastColumn.flexibleWidth = ranking ? .25f : .21f;
    }
}
