using UnityEngine;

public class PlayerVisualScript : MonoBehaviour
{
    private Animator animator;
    [SerializeField] private PhoneScreenSurface phoneSurface;
    public PhoneScreenSurface Surface => phoneSurface;
    private bool isPhoneOn = false;
    public Vector3 revealedPosition = new Vector3(-.0264f,-1.47f,-2);
    public Vector3 hiddenPosition = new Vector3(-.0264f,-12,-2);
    private bool targetHolding;
    private float movementTime;
    private Vector3 moveStart;
    private const float PANDA_HEALTH_UI_WIDTH = 2.0f;
    [SerializeField] private GameObject phoneVisual;
    [SerializeField] private GameObject phoneOffVisual;
    [SerializeField] private GameObject pandaHealthUI;
    [SerializeField] private SpriteRenderer gameUI;

    [SerializeField] private Sprite rabbitAndPandaSprite;
    [SerializeField] private Sprite rabbitStabPandaSprite;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        if (animator != null) animator.enabled = false;
        transform.localPosition = hiddenPosition;
        moveStart = hiddenPosition; movementTime = .18f;
        transform.localRotation = Quaternion.identity;
    }

    // Update is called once per frame
    void Update()
    {
        if (!Mathf.Approximately(Time.timeScale,0))
        {
            float duration = targetHolding ? .24f : .18f;
            movementTime = Mathf.Min(duration, movementTime+Time.deltaTime);
            transform.localPosition = UiRoot.ReducedMotion ? (targetHolding ? revealedPosition : hiddenPosition)
                : Vector3.Lerp(moveStart,targetHolding ? revealedPosition : hiddenPosition,Mathf.SmoothStep(0,1,movementTime/duration));
        }
        phoneVisual.SetActive(isPhoneOn);
        phoneOffVisual.SetActive(!isPhoneOn);
    }

    public void SetPhone(bool isHoldingPhone)
    {
        if (targetHolding == isHoldingPhone) return;
        targetHolding = isHoldingPhone;
        moveStart = transform.localPosition; movementTime = 0;
    }

    public void SetPhonePower(bool isPhoneOn)
    {
        this.isPhoneOn = isPhoneOn;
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
