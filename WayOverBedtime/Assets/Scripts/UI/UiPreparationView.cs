using TMPro;
using UnityEngine;

/// <summary>A quiet countdown with separate heading and number.</summary>
public sealed class UiPreparationView : MonoBehaviour
{
    public TMP_Text heading;
    public TMP_Text count;
    public TMP_Text hint;
    private int previousCount=-1;
    public void Present(int seconds,bool resuming)
    {
        if(previousCount!=seconds) { previousCount=seconds; count.text=seconds.ToString(); }
        heading.text = resuming ? "Back to the night" : "Get ready";
        if (hint != null)
        {
            hint.text = "";
            hint.gameObject.SetActive(false);
        }
    }
}
