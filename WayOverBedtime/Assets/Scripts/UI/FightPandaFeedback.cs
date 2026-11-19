using UnityEngine;

public sealed class FightPandaFeedback : MonoBehaviour
{
    public SpriteRenderer rabbit,panda;
    public Sprite idle,strike,normal,hurt;
    public SpriteRenderer impact;
    private float remaining;
    private void Start() { if(PlayerScript.Instance!=null) PlayerScript.Instance.AcceptedAttack+=OnHit; }
    private void OnDestroy() { if(PlayerScript.Instance!=null) PlayerScript.Instance.AcceptedAttack-=OnHit; }
    private void OnHit() { remaining=.14f; }
    private void Update()
    {
        if (NightController.Instance!=null && NightController.Instance.IsPaused) return;
        remaining=Mathf.Max(0,remaining-Time.deltaTime);
        rabbit.sprite=remaining>0 ? strike : idle; panda.sprite=remaining>0 ? hurt : normal;
        if(impact!=null) impact.enabled=remaining>0;
    }
}
