using TMPro;
using UnityEngine;

/// <summary>A quiet countdown with separate heading, number and hold guidance.</summary>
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
        hint.text = resuming ? "The night resumes after the count" : "Listen for the music";
    }
}
