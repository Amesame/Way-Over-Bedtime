using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public static PlayerScript Instance { get; private set; }

    [SerializeField] private PlayerVisualScript playerVisual;

    private float eyesOpenValue = 1f;
    private bool isHoldingPhone = false;
    private bool isPhoneOn = false;
    private int pandaHealth = 60;
    private float attackCooldown = 1f;
    private bool canAttack = true;
    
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
        isHoldingPhone = !isHoldingPhone;
        AudioManagerScript.Instance.PlaySFX(AudioManagerScript.Instance.phoneToggleClip);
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
            AudioManagerScript.Instance.PlayMusic(AudioManagerScript.Instance.phonePowerToggleClip);
        } else
        {
            AudioManagerScript.Instance.PauseMusic();
        }
    }

    public bool IsPhoneOn()
    {
        return isPhoneOn;
    }

    public void Attack()
    {
        if (isHoldingPhone && isPhoneOn && canAttack)
        {
            pandaHealth -= 1;
            //AudioManagerScript.Instance.PlaySFX(AudioManagerScript.Instance.jumpScareClip);
            playerVisual.SetPandaHealth((float)pandaHealth / 50f);
            playerVisual.SetGameUIToStabbed();

            canAttack = false;
            Invoke("ResetAttackCooldown", attackCooldown);

            Debug.Log("Attacked panda! Health now: " + pandaHealth);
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
