using UnityEngine;

/// <summary>
/// Presentation adapter for the parent character. Timing and safety decisions
/// belong to ThreatDirector; this script only drives the visuals.
/// </summary>
public class ParentScript : MonoBehaviour
{
    public static ParentScript Instance { get; private set; }

    [SerializeField] private ParentVisualScript parentVisual;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void SetChecking(bool checking)
    {
        if (parentVisual != null)
        {
            parentVisual.SetChecking(checking);
        }
    }
}
