using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public sealed class UiButtonState : MonoBehaviour
{
    private Button button;
    private TMP_Text caption;
    private Color idle;
    private bool? last;
    private void Awake()
    {
        button=GetComponent<Button>(); caption=GetComponentInChildren<TMP_Text>(); idle=caption.color;
    }
    private void Update()
    {
        bool active=button.IsInteractable();
        if(last==active) return;
        caption.color=active ? idle : UiTheme.Current.agedPaper;
        last=active;
    }
}
