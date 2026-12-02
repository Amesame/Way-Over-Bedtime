using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Form artwork reflects the existing validator, focus and request state.</summary>
public sealed class PaintedNameField : MonoBehaviour
{
    public TMP_InputField input;
    public Image artwork;
    public Sprite normal, focused, invalidArtwork, disabled;
    public bool invalid;
    private Sprite previous;
    private void LateUpdate()
    {
        if (input == null || artwork == null) return;
        var sprite = !input.IsInteractable() ? disabled : invalid ? invalidArtwork : input.isFocused ? focused : normal;
        if (sprite != null && previous != sprite) { artwork.sprite = sprite; previous = sprite; }
    }
}
