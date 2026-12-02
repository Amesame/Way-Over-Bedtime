using UnityEngine;

public class PlayerVisualScript : MonoBehaviour
{
    private static readonly int HoldPhoneStateHash = Animator.StringToHash("HoldPhoneAnimation");

    private Animator animator;
    [SerializeField] private PhoneScreenSurface phoneSurface;
    public Vector3 revealedPosition = new Vector3(-0.0264f, -1.47f, -2f);
    public Vector3 hiddenPosition = new Vector3(-14.89f, -12.19f, -2f);
    public PhoneScreenSurface Surface => phoneSurface;
    private bool isPhoneOn = false;
    private const float PANDA_HEALTH_UI_WIDTH = 2.0f;
    [SerializeField] private GameObject phoneVisual;
    [SerializeField] private GameObject phoneOffVisual;
    [SerializeField] private GameObject pandaHealthUI;
    [SerializeField] private SpriteRenderer gameUI;

    [SerializeField] private Sprite rabbitAndPandaSprite;
    [SerializeField] private Sprite rabbitStabPandaSprite;

    void Awake()
    {
        animator = GetComponent<Animator>();
        if (animator != null) animator.enabled = true;
    }

    // Update is called once per frame
    void Update()
    {
        phoneVisual.SetActive(isPhoneOn);
        phoneOffVisual.SetActive(!isPhoneOn);
    }

    public void SetPhone(bool isHoldingPhone)
    {
        if (animator == null) animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetBool("IsHoldingPhone", isHoldingPhone);
        }
    }

    public void SetPhonePower(bool isPhoneOn)
    {
        this.isPhoneOn = isPhoneOn;
        if (phoneVisual != null) phoneVisual.SetActive(isPhoneOn);
        if (phoneOffVisual != null) phoneOffVisual.SetActive(!isPhoneOn);
    }

    public bool IsPhoneFullyPulledOut
    {
        get
        {
            if (animator == null) animator = GetComponent<Animator>();
            if (animator == null || !animator.isActiveAndEnabled || animator.runtimeAnimatorController == null)
            {
                return true;
            }

            if (animator.IsInTransition(0))
            {
                return false;
            }

            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
            return state.shortNameHash == HoldPhoneStateHash && state.normalizedTime >= 1f;
        }
    }

    public void SetPandaHealth(float healthPercent)
    {
        if (pandaHealthUI == null) return;
        pandaHealthUI.transform.localScale = new Vector3(healthPercent * PANDA_HEALTH_UI_WIDTH, pandaHealthUI.transform.localScale.y, pandaHealthUI.transform.localScale.z);
    }

    public void SetGameUIToNormal()
    {
        gameUI.sprite = rabbitAndPandaSprite;
    }

    public void SetGameUIToStabbed()
    {
        gameUI.sprite = rabbitStabPandaSprite;
    }

    public Bounds PhoneScreenBounds => phoneSurface != null ? phoneSurface.WorldBounds : new Bounds();

    public bool IsPointOnPhoneScreen(Vector2 worldPosition, float padding = 0)
    {
        return isPhoneOn && phoneVisual != null && phoneVisual.activeInHierarchy
            && phoneSurface != null && phoneSurface.TryNormalize(worldPosition, out _);
    }
}
