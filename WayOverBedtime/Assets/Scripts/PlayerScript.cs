using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public static PlayerScript Instance { get; private set; }

    [SerializeField] private PlayerVisualScript playerVisual;
    public PlayerVisualScript PlayerVisual => playerVisual;

    private float eyesOpenValue = 1f;
    private bool isHoldingPhone = false;
    private bool isPhoneOn = false;
    private bool flashlightHeld = false;
    private int pandaHealth = 60;
    private float attackCooldown = 1f;
    private bool canAttack = true;
    private float cooldownRemaining;

    public bool IsFlashlightHeld => flashlightHeld;
    public bool AttackReady => canAttack;
    public float AttackProgress => canAttack ? 1f : 1f - cooldownRemaining / attackCooldown;
    public event System.Action AcceptedAttack;

    private void OnDestroy() { if (Instance == this) Instance = null; }

    public void SetFlashlightHeld(bool held)
    {
        flashlightHeld = held;
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (!canAttack && isHoldingPhone && isPhoneOn && eyesOpenValue > .1f
            && NightController.Instance != null && NightController.Instance.CanAcceptMinigameTap)
        {
            cooldownRemaining = Mathf.Max(0, cooldownRemaining - Time.deltaTime);
            if (cooldownRemaining <= 0) ResetAttackCooldown();
        }
        playerVisual.SetPhone(isHoldingPhone);
        playerVisual.SetPhonePower(isPhoneOn);
    }

    public void SetEyesOpenValue(float value)
    {
        eyesOpenValue = value;
    }

    public float GetEyesOpenValue()
    {
        return eyesOpenValue;
    }

    public void ToggleHoldingPhone()
    {
        if (isHoldingPhone)
        {
            PutPhoneAway();
        }
        else
        {
            PullPhoneOut();
        }
    }

    public void PullPhoneOut()
    {
        if (!isHoldingPhone)
        {
            isHoldingPhone = true;
            AudioManagerScript.Instance.PlaySFX(AudioManagerScript.Instance.phoneToggleClip);
        }

        if (!isPhoneOn)
        {
            isPhoneOn = true;
            AudioManagerScript.Instance.PlayPhoneAudio(AudioManagerScript.Instance.phonePowerToggleClip);
        }
    }

    public void PutPhoneAway()
    {
        if (isHoldingPhone)
        {
            isHoldingPhone = false;
            AudioManagerScript.Instance.PlaySFX(AudioManagerScript.Instance.phoneToggleClip);
        }

        if (isPhoneOn)
        {
            isPhoneOn = false;
            AudioManagerScript.Instance.PausePhoneAudio();
        }
    }

    public bool IsHoldingPhone()
    {
        return isHoldingPhone;
    }

    public void TogglePhonePower()
    {
        isPhoneOn = !isPhoneOn;

        if (isPhoneOn)
        {
            AudioManagerScript.Instance.PlayPhoneAudio(AudioManagerScript.Instance.phonePowerToggleClip);
        } else
        {
            AudioManagerScript.Instance.PausePhoneAudio();
        }
    }

    public bool IsPhoneOn()
    {
        return isPhoneOn;
    }

    public void Attack()
    {
        if (isHoldingPhone && isPhoneOn && canAttack && (NightController.Instance == null || NightController.Instance.CanAcceptMinigameTap))
        {
            pandaHealth -= 1;
            //AudioManagerScript.Instance.PlaySFX(AudioManagerScript.Instance.jumpScareClip);
            playerVisual.SetPandaHealth((float)pandaHealth / 60f);
            playerVisual.SetGameUIToStabbed();

            canAttack = false;
            cooldownRemaining = attackCooldown;

            AcceptedAttack?.Invoke();
        }
    }

    void ResetAttackCooldown()
    {
        canAttack = true;
        playerVisual.SetGameUIToNormal();
    }

    public int ReturnPandaHealth()
    {
        return pandaHealth;
    }

    public void ResetPracticeExercise()
    {
        pandaHealth = 60;
        cooldownRemaining = 0;
        canAttack = true;
        SetFlashlightHeld(false);
        playerVisual.SetPandaHealth(1);
        playerVisual.SetGameUIToNormal();
    }
}
