using UnityEngine;

/// <summary>Shows the phone-light layer only while the player holds a lit phone.</summary>
public sealed class PhoneLightBinding : MonoBehaviour
{
    private SpriteRenderer target;

    private void Awake()
    {
        target = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        PlayerScript player = PlayerScript.Instance;
        bool lit = player != null && player.IsPhoneOn() && player.IsHoldingPhone();
        if (target != null && target.enabled != lit)
        {
            target.enabled = lit;
        }
    }
}
