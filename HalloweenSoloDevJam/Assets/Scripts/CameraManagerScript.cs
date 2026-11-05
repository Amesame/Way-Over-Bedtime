using UnityEngine;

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
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OpenEyelids()
    {
        if (!animator.GetBool("IsEyeOpen"))
        {
            AudioManagerScript.Instance.PlaySFX(AudioManagerScript.Instance.breatheClip2);
        }
        
        animator.SetBool("IsEyeOpen", true);
    }
    
    public void CloseEyelids()
    {
        if (animator.GetBool("IsEyeOpen"))
        {
            AudioManagerScript.Instance.PlaySFX(AudioManagerScript.Instance.breatheClip1);
        }
        
        animator.SetBool("IsEyeOpen", false);
    }
}
