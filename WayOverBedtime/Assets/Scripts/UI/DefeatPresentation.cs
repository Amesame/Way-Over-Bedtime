using UnityEngine;
using WayOverBedtime.Core;

/// <summary>One two-second presentation for every failure, with no extra terminal action.</summary>
public sealed class DefeatPresentation : MonoBehaviour
{
    public GameObject overlay;
    public GameObject[] variants;
    public TMPro.TMP_Text heading;
    public UnityEngine.UI.Image sceneArtwork;
    public Sprite[] scenePlates = System.Array.Empty<Sprite>();
    public void Show(DefeatCause cause,int night)
    {
        int index=cause==DefeatCause.Mother ? 0 : cause==DefeatCause.Father ? 1 : cause==DefeatCause.Shadow ? 2 : night==2 ? 3 : 4;
        for(int i=0;i<variants.Length;i++) variants[i].SetActive(i==index);
        heading.text=cause==DefeatCause.Obstacle ? "Hit an obstacle" : "Caught by " + cause;
        if (sceneArtwork != null && index < scenePlates.Length) sceneArtwork.sprite = scenePlates[index];
        overlay.transform.SetAsLastSibling();
        if (overlay.TryGetComponent(out UiPageView page)) page.Show();
        else overlay.SetActive(true);
    }
}
