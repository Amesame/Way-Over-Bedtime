using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>One enlarged entry at a time; primary actions stay in the fixed action region.</summary>
public sealed class UiEntryPager : MonoBehaviour
{
    public GameObject[] entries;
    public GameObject[] actions;
    public Button previous,next;
    public TMP_Text position;
    public UiAdaptivePage page;
    private int index;
    private bool? wasLarge;
    private void Awake() { previous.onClick.AddListener(()=>Move(-1)); next.onClick.AddListener(()=>Move(1)); }
    private void Move(int direction) { index=Mathf.Clamp(index+direction,0,entries.Length-1); Render(); }
    private void OnEnable() { wasLarge=null; }
    private void LateUpdate() { if(wasLarge!=page.Large) Render(); }
    private void Render()
    {
        bool large=page.Large; wasLarge=large;
        for(int i=0;i<entries.Length;i++) { entries[i].SetActive(!large || i==index); if(actions!=null && i<actions.Length) actions[i].SetActive(!large || i==index); }
        previous.gameObject.SetActive(large); next.gameObject.SetActive(large); position.gameObject.SetActive(large);
        PaperControl.SetPageAvailable(previous, index > 0);
        PaperControl.SetPageAvailable(next, index + 1 < entries.Length);
        position.text=(index+1)+" / "+entries.Length;
    }
}
