using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class NightBriefingView : MonoBehaviour
{
    public TMP_Text controls;
    [Tooltip("One row per threat the night reveals: Mother, Father, Shadow.")]
    public NightThreatCell[] threatRows = System.Array.Empty<NightThreatCell>();
    public Sprite[] poses = System.Array.Empty<Sprite>();

    public static readonly string[] ThreatNames = { "Mother", "Father", "Shadow" };

    /// <summary>Each cell names its threat and the exact response, so the rules are scannable.</summary>
    public static readonly string[] ThreatActions =
    {
        "Hide phone. Hold two fingers until she leaves.",
        "Keep holding until his second cue ends.",
        "Phone hidden, eyes open. Hold Light for two seconds."
    };

    public void ShowThreats(int nightIndex)
    {
        int revealed = Mathf.Clamp(nightIndex, 0, ThreatActions.Length - 1);
        for (int i = 0; i < threatRows.Length; i++)
            if (threatRows[i] != null) threatRows[i].gameObject.SetActive(i <= revealed);
    }
}
