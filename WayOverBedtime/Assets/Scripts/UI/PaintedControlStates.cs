using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Matching painted silhouettes for each interaction state.</summary>
public sealed class PaintedControlStates : MonoBehaviour, IPointerDownHandler, IPointerUpHandler,
    IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    public Selectable control;
    public Image artwork;
    public Sprite normal, pressed, focused, disabled;
    private bool down, focus;
    private Sprite previous;
    private void LateUpdate()
    {
        if (control == null || artwork == null) return;
        var sprite = !control.IsInteractable() ? disabled : down ? pressed : focus ? focused : normal;
        if (sprite != null && sprite != previous) { artwork.sprite = sprite; previous = sprite; }
    }
    public void OnPointerDown(PointerEventData e) { if (e.button == PointerEventData.InputButton.Left) down = true; }
    public void OnPointerUp(PointerEventData e) => down = false;
    public void OnPointerEnter(PointerEventData e) => focus = true;
    public void OnPointerExit(PointerEventData e) { down = false; focus = false; }
    public void OnSelect(BaseEventData e) => focus = true;
    public void OnDeselect(BaseEventData e) { focus = false; down = false; }
    private void OnDisable() { down = focus = false; previous = null; if (artwork != null && normal != null) artwork.sprite = normal; }
}
