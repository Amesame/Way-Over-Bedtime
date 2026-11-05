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
}
