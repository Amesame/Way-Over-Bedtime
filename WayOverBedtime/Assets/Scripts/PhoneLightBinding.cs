using UnityEngine;
[DisallowMultipleComponent]
public sealed class PhoneLightBinding : MonoBehaviour
{
    private SpriteRenderer target;
    private void Awake() { target=GetComponent<SpriteRenderer>(); }
    private void Update()
    {
        if (target==null) return;
        var player=PlayerScript.Instance;
        float goal=player!=null && player.IsPhoneOn() && player.IsHoldingPhone() ? 1 : 0;
        var color=target.color; color.a=Mathf.MoveTowards(color.a,goal,Time.deltaTime/ .18f);
        target.color=color; target.enabled=color.a>0;
    }
}
