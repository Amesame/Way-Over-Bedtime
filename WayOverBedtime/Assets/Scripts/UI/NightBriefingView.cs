using TMPro;
using UnityEngine;
using UnityEngine.UI;
public sealed class NightBriefingView : MonoBehaviour
{
    public TMP_Text controls;
    public Image[] threatPortraits;
    public Button practice;

    public void ShowThreats(int nightIndex)
    {
        if (threatPortraits == null) return;
        for (int i = 0; i < threatPortraits.Length; i++)
            threatPortraits[i].gameObject.SetActive(i <= nightIndex);
    }
}
