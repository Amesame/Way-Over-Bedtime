using UnityEngine;

public class PlayerVisualScript : MonoBehaviour
{
    private Animator animator;
    private bool isPhoneOn = false;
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
    }

    // Update is called once per frame
    void Update()
    {
        phoneVisual.SetActive(isPhoneOn);
        phoneOffVisual.SetActive(!isPhoneOn);
    }

    public void SetPhone(bool isHoldingPhone)
    {
        animator.SetBool("IsHoldingPhone", isHoldingPhone);
    }

    public void SetPhonePower(bool isPhoneOn)
    {
        this.isPhoneOn = isPhoneOn;
    }

    public void SetPandaHealth(float healthPercent)
    {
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

    public Bounds PhoneScreenBounds
    {
        get
        {
            if (gameUI != null)
            {
                Bounds gameBounds = gameUI.bounds;
                if (gameBounds.size.sqrMagnitude > 0.0001f)
                {
                    return gameBounds;
                }
            }

            if (phoneVisual != null)
            {
                SpriteRenderer renderer = phoneVisual.GetComponentInChildren<SpriteRenderer>();
                if (renderer != null)
                {
                    return renderer.bounds;
                }
            }

            return new Bounds();
        }
    }

    public bool IsPointOnPhoneScreen(Vector2 worldPosition, float padding = 0.2f)
    {
        if (!isPhoneOn || phoneVisual == null || !phoneVisual.activeInHierarchy)
        {
            return false;
        }

        Bounds bounds = PhoneScreenBounds;
        if (bounds.size.sqrMagnitude <= 0.0001f)
        {
            return false;
        }

        return (worldPosition.x >= bounds.min.x - padding && worldPosition.x <= bounds.max.x + padding &&
                worldPosition.y >= bounds.min.y - padding && worldPosition.y <= bounds.max.y + padding);
    }
}
