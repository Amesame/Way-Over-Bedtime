using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
public static class UiDialog
{
    private static UiPageView Create(Transform parent,string prefab)
    {
        var canvas=parent.GetComponentInParent<Canvas>().rootCanvas;
        var root=canvas.GetComponent<UiRoot>();
        var view=Object.Instantiate(Resources.Load<UiPageView>("UI/"+prefab),root!=null && root.safeArea!=null ? root.safeArea : canvas.transform);
        view.gameObject.AddComponent<UiDialogCover>().Cover(canvas);
        return view;
    }
    public static UiPageView Notice(Transform parent,string title,string message,bool waiting=false)
    {
        var view=Create(parent,waiting ? "WaitingNote" : "Notice");
        view.title.text=title; view.description.text=message;
        view.back.gameObject.SetActive(false);
        view.primary.gameObject.SetActive(!waiting);
        view.primary.GetComponentInChildren<TMPro.TMP_Text>().text="OK";
        view.primary.onClick.AddListener(()=>Object.Destroy(view.gameObject));
        view.Show(); UiInputGate.CancelContacts();
        UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(waiting ? null : view.primary.gameObject);
        return view;
    }
    public static void Confirm(Transform parent, string title, string message, string action, UnityAction confirmed)
    {
        var view = Create(parent,"Confirmation");
        view.title.text = title; view.description.text = message;
        view.primary.GetComponentInChildren<TMPro.TMP_Text>().text = action;
        if (view.consequenceStock != null) view.consequenceStock.color = UiTheme.Production.error;
        // Destroy is deferred until the end of the frame. Two fingers can release
        // on a confirmation in the same input update.
        bool decided = false;
        void Decide(bool accept)
        {
            if (decided) return;
            decided = true;
            view.primary.interactable = false;
            view.back.interactable = false;
            Object.Destroy(view.gameObject);
            if (accept) confirmed();
        }
        view.primary.onClick.AddListener(() => Decide(true));
        view.back.onClick.AddListener(() => Decide(false));
        view.Show();
        UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(view.back.gameObject);
        UiInputGate.CancelContacts();
    }
}
