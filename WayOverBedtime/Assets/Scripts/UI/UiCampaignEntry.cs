using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class UiCampaignEntry : MonoBehaviour
{
    public TMP_Text chapterTitle,state,best;
    public Image stateIcon;
    public Sprite clearedIcon,availableIcon,lockedIcon;
    public void Present(string title,bool cleared,bool available,string bestTime,int prerequisite)
    {
        chapterTitle.text=title;
        state.text=cleared ? "Cleared" : available ? "Available" : "Locked";
        state.color=cleared ? UiTheme.Current.dawn : available ? UiTheme.Current.lamplight : UiTheme.Current.agedPaper;
        stateIcon.sprite=cleared ? clearedIcon : available ? availableIcon : lockedIcon;
        stateIcon.color=state.color;
        best.text=bestTime==null ? "No best time yet" : "Best " + bestTime;
    }
}
