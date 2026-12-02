using TMPro;
using UnityEngine;
using WayOverBedtime.Core;

public sealed class NightHudPresenter : MonoBehaviour
{
    public TMP_Text counter;
    public TMP_Text readiness;
    public TMP_Text flashlightLabel;
    public SpriteRenderer health;
    private int previousScore = -1;
    private float feedback;
    private int flashlightPercent=-2;
    private Vector3 healthScale;
    private Vector3 healthPosition;
    private void Start()
    {
        if (health != null) { healthScale = health.transform.localScale; healthPosition = health.transform.localPosition; }
    }
    private void Update()
    {
        var night = NightController.Instance; var player = PlayerScript.Instance;
        if (night == null || player == null) return;
        int score = night.Minigame == MinigameId.FightPanda ? player.ReturnPandaHealth()
            : night.Minigame == MinigameId.JumpingPanda ? JumpingPandaHost.Instance.Model.Score : LaneRunnerHost.Instance.Model.Score;
        if (score != previousScore)
        {
            previousScore = score; feedback = .14f;
            int goal = night.Minigame == MinigameId.FightPanda ? 60 : night.Minigame == MinigameId.JumpingPanda ? 100 : 50;
            counter.text = night.Minigame == MinigameId.FightPanda
                ? "Panda " + score + " HP"
                : night.Minigame == MinigameId.JumpingPanda ? "Obstacles " + score + " / " + goal
                : "Rows " + score + " / " + goal;
        }
        if (!night.IsPaused)
        {
            feedback = Mathf.Max(0, feedback - Time.deltaTime);
            counter.transform.localScale = Vector3.one * (UiRoot.ReducedMotion ? 1 : 1 + feedback * .3f);
        }
        readiness.text = night.Minigame == MinigameId.FightPanda ? (player.AttackReady ? "Ready" : "")
            : night.Minigame == MinigameId.JumpingPanda ? (JumpingPandaHost.Instance.Model.IsGrounded ? "Tap to jump" : "") : "Tap left / right";
        if (flashlightLabel != null)
        {
            bool held = player.IsFlashlightHeld && !player.IsPhoneOn() && player.GetEyesOpenValue() > .1f;
            int percent=held ? Mathf.RoundToInt((ThreatDirector.Instance?.FlashlightProgress ?? 0) * 100) : -1;
            if(percent!=flashlightPercent)
            { flashlightPercent=percent; flashlightLabel.text=held ? percent + "%" : ""; }
        }
        if (health != null)
        {
            float fraction = player.ReturnPandaHealth()/60f;
            health.transform.localScale = new Vector3(healthScale.x * fraction, healthScale.y, healthScale.z);
            health.transform.localPosition = healthPosition + Vector3.left * healthScale.x * (1-fraction)*.5f;
        }
    }
}
