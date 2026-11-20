using System.Collections.Generic;
using UnityEngine;

/// <summary>Hide covered menu lettering while retaining the bedroom behind a dialog.</summary>
public sealed class UiDialogCover : MonoBehaviour
{
    private sealed class Covered { public int owners; public float alpha; public bool raycasts,interactable; }
    private static readonly Dictionary<CanvasGroup,Covered> states=new Dictionary<CanvasGroup,Covered>();
    private readonly List<CanvasGroup> groups=new List<CanvasGroup>();
    private GameObject previousSelection;
    public void Cover(Canvas canvas)
    {
        previousSelection=UnityEngine.EventSystems.EventSystem.current?.currentSelectedGameObject;
        foreach(var page in canvas.GetComponentsInChildren<UiPageView>())
        {
            if(page.gameObject==gameObject || transform.IsChildOf(page.transform)) continue;
            var group=page.GetComponent<PaperPage>()?.Content ?? page.GetComponent<CanvasGroup>();
            if(group==null) group=page.gameObject.AddComponent<CanvasGroup>();
            if(!states.TryGetValue(group,out var state))
            {
                state=new Covered {alpha=1,raycasts=group.blocksRaycasts,interactable=group.interactable}; states.Add(group,state);
            }
            state.owners++; groups.Add(group); group.alpha=0; group.blocksRaycasts=false; group.interactable=false;
        }
    }
    private void LateUpdate()
    {
        // A previous page's entrance animation may still be completing.
        foreach(var group in groups) if(group!=null) { group.alpha=0; group.blocksRaycasts=false; group.interactable=false; }
    }
    private void OnDestroy()
    {
        foreach(var group in groups)
        {
            if(!states.TryGetValue(group,out var state)) continue;
            if(--state.owners>0) continue;
            if(group!=null) { group.alpha=state.alpha; group.blocksRaycasts=state.raycasts; group.interactable=state.interactable; }
            states.Remove(group);
        }
        groups.Clear();
        var events=UnityEngine.EventSystems.EventSystem.current;
        if(events!=null && previousSelection!=null && (events.currentSelectedGameObject==null || events.currentSelectedGameObject.transform.IsChildOf(transform)))
        {
            var control=previousSelection.GetComponent<UnityEngine.UI.Selectable>();
            if(control!=null && control.IsInteractable()) events.SetSelectedGameObject(previousSelection);
        }
    }
}
