using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class UiCampaignEntry : MonoBehaviour
{
    public TMP_Text chapterTitle,state,best;
    public Image stateIcon;
    public Sprite clearedIcon,lockedIcon;
    public void Present(string title,bool cleared,bool available,string bestTime,int prerequisite)
    {
        chapterTitle.text=title;
        state.text=cleared ? "Cleared" : available ? "" : "Locked";
        state.color=cleared ? UiTheme.Current.dawn : available ? UiTheme.Current.lamplight : UiTheme.Current.agedPaper;
        stateIcon.sprite=cleared ? clearedIcon : lockedIcon;
        stateIcon.gameObject.SetActive(cleared || !available);
        stateIcon.color=state.color;
        best.text=bestTime==null ? "Best —" : "Best " + bestTime;
    }
}
