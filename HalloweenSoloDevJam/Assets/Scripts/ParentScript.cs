using UnityEngine;
using System.Collections;

public class ParentScript : MonoBehaviour
{
    public static ParentScript Instance { get; private set; }
    
    [SerializeField] private float checkDuration = 5f;
    [SerializeField] private ParentVisualScript parentVisual;
    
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

    }
    
    public IEnumerator CheckCoroutine()
    {
        Debug.Log("Parent is checking...");

        parentVisual.SetChecking(true);
        AudioManagerScript.Instance.PlaySFX(AudioManagerScript.Instance.parentCheckClip);
        yield return new WaitForSeconds(1.4f); // Small delay before checking

        GameManagerScript.Instance.Check();
        AudioManagerScript.Instance.PlaySFX(AudioManagerScript.Instance.parentBreatheClip);
        yield return new WaitForSeconds(checkDuration); // Simulate check duration

        parentVisual.SetChecking(false);
        GameManagerScript.Instance.EndCheck();
        AudioManagerScript.Instance.PlaySFX(AudioManagerScript.Instance.parentLeaveClip);
    }
}
