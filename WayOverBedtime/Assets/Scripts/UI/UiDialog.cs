using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
public static class UiDialog
{
    private static UiPageView Create(Transform parent)
    {
        var canvas=parent.GetComponentInParent<Canvas>().rootCanvas;
        var root=canvas.GetComponent<UiRoot>();
        var view=Object.Instantiate(Resources.Load<UiPageView>("UI/Confirmation"),root!=null && root.safeArea!=null ? root.safeArea : canvas.transform);
        view.gameObject.AddComponent<UiDialogCover>().Cover(canvas);
        return view;
    }
    public static UiPageView Notice(Transform parent,string title,string message,bool waiting=false)
    {
        var view=Create(parent);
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
        var view = Create(parent);
        view.title.text = title; view.description.text = message;
        view.primary.GetComponentInChildren<TMPro.TMP_Text>().text = action;
        view.primary.onClick.AddListener(() => { Object.Destroy(view.gameObject); confirmed(); });
        view.back.onClick.AddListener(() => Object.Destroy(view.gameObject));
        view.Show();
        UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(view.back.gameObject);
        UiInputGate.CancelContacts();
    }
}
