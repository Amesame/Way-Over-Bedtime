using UnityEngine;
using WayOverBedtime.Audio;

public class CameraManagerScript : MonoBehaviour
{
    public static CameraManagerScript Instance { get; private set; }

    private Animator animator;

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

        animator = GetComponent<Animator>();
        foreach (var renderer in GetComponentsInChildren<SpriteRenderer>(true))
        {
            renderer.enabled = true;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (animator == null) animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OpenEyelids()
    {
        if (animator == null) animator = GetComponent<Animator>();
        if (animator == null) return;

        if (!animator.GetBool("IsEyeOpen") && AudioManagerScript.Instance != null)
        {
            AudioManagerScript.Instance.PlaySFX(SoundIds.Breathe2);
        }
        
        animator.SetBool("IsEyeOpen", true);
    }
    
    public void CloseEyelids()
    {
        if (animator == null) animator = GetComponent<Animator>();
        if (animator == null) return;

        if (animator.GetBool("IsEyeOpen") && AudioManagerScript.Instance != null)
        {
            AudioManagerScript.Instance.PlaySFX(SoundIds.Breathe1);
        }
        
        animator.SetBool("IsEyeOpen", false);
    }
}
