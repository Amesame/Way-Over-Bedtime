using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public static PlayerScript Instance { get; private set; }

    [SerializeField] private PlayerVisualScript playerVisual;
    [SerializeField] private float phonePowerOnDelay = 0.2f;
    public PlayerVisualScript PlayerVisual => playerVisual;
    public float PhonePowerOnDelay => phonePowerOnDelay;

    private float eyesOpenValue = 1f;
    private bool isHoldingPhone = false;
    private bool isPhoneOn = false;
    private bool pendingPhonePowerOn = false;
    private float phonePowerOnTimer = 0f;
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
        if (playerVisual != null)
        {
            playerVisual.SetPhone(isHoldingPhone);
        }

        if (isHoldingPhone && pendingPhonePowerOn && !isPhoneOn)
        {
            if (playerVisual == null || playerVisual.IsPhoneFullyPulledOut)
            {
                phonePowerOnTimer += Time.deltaTime;
                if (phonePowerOnTimer >= phonePowerOnDelay)
                {
                    TurnPhoneOn();
                }
            }
            else
            {
                phonePowerOnTimer = 0f;
            }
        }

        if (!canAttack && isHoldingPhone && isPhoneOn && eyesOpenValue > .1f
            && NightController.Instance != null && NightController.Instance.CanAcceptMinigameTap)
        {
            cooldownRemaining = Mathf.Max(0, cooldownRemaining - Time.deltaTime);
            if (cooldownRemaining <= 0) ResetAttackCooldown();
        }

        if (playerVisual != null)
        {
            playerVisual.SetPhonePower(isPhoneOn);
        }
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
            if (playerVisual != null)
            {
                playerVisual.SetPhone(true);
            }
            AudioManagerScript.Instance.PlaySFX(AudioManagerScript.Instance.phoneToggleClip);
        }

        if (!isPhoneOn && !pendingPhonePowerOn)
        {
            pendingPhonePowerOn = true;
            phonePowerOnTimer = 0f;
        }
    }

    public void PutPhoneAway()
    {
        pendingPhonePowerOn = false;
        phonePowerOnTimer = 0f;

        if (isHoldingPhone)
        {
            isHoldingPhone = false;
            if (playerVisual != null)
            {
                playerVisual.SetPhone(false);
            }
            AudioManagerScript.Instance.PlaySFX(AudioManagerScript.Instance.phoneToggleClip);
        }

        if (isPhoneOn)
        {
            isPhoneOn = false;
            if (playerVisual != null)
            {
                playerVisual.SetPhonePower(false);
            }
            AudioManagerScript.Instance.PausePhoneAudio();
        }
    }

    private void TurnPhoneOn()
    {
        pendingPhonePowerOn = false;
        phonePowerOnTimer = 0f;

        if (!isPhoneOn)
        {
            isPhoneOn = true;
            if (playerVisual != null)
            {
                playerVisual.SetPhonePower(true);
            }
            AudioManagerScript.Instance.PlayPhoneAudio(AudioManagerScript.Instance.phonePowerToggleClip);
        }
    }

    public bool IsHoldingPhone()
    {
        return isHoldingPhone;
    }

    public void TogglePhonePower()
    {
        pendingPhonePowerOn = false;
        phonePowerOnTimer = 0f;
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

    
}
