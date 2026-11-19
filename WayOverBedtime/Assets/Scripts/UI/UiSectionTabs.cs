using UnityEngine;
using UnityEngine.UI;
public sealed class UiSectionTabs : MonoBehaviour
{
    public Button[] buttons;
    public GameObject[] sections;
    public Image[] indicators;
    public PaperControl[] paperTabs;
    private void Awake()
    {
        for(int i=0;i<buttons.Length;i++) { int index=i; buttons[i].onClick.AddListener(()=>Select(index)); }
        Select(0);
    }
    public void Select(int index)
    {
        for(int i=0;i<sections.Length;i++)
        { sections[i].SetActive(i==index); buttons[i].interactable=i!=index;
          if(indicators!=null && i<indicators.Length) indicators[i].gameObject.SetActive(i==index);
          if(paperTabs!=null && i<paperTabs.Length) paperTabs[i]?.SetSelected(i==index); }
    }
}
