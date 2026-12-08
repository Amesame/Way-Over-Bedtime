using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Camera))]
public sealed class GameplayViewport : MonoBehaviour
{
    private const float ReferenceAspect = 16f / 9f;

    public RawImage leftBorder, rightBorder, bottomBorder, topBorder;
    private Camera target;
    private float baseOrthoSize;
    private bool hasBaseOrthoSize;
    private Vector2 size;

    private void OnEnable()
    {
        target = GetComponent<Camera>();
        if (target != null && !hasBaseOrthoSize)
        {
            baseOrthoSize = target.orthographicSize;
            hasBaseOrthoSize = true;
        }
        Refresh();
    }

    private void Update()
    {
        if (size != new Vector2(Screen.width, Screen.height)) Refresh();
    }

    private void Refresh()
    {
        size = new Vector2(Screen.width, Screen.height);
        if (target == null || size.x <= 0 || size.y <= 0) return;

        // Render full-bleed across the entire screen; HUD elements still respect UiRoot.safeArea.
        target.rect = new Rect(0f, 0f, 1f, 1f);

        if (target.orthographic && hasBaseOrthoSize)
        {
            float screenAspect = size.x / size.y;
            target.orthographicSize = screenAspect > ReferenceAspect
                ? baseOrthoSize * (ReferenceAspect / screenAspect)
                : baseOrthoSize;
        }

        DisableBorder(leftBorder);
        DisableBorder(rightBorder);
        DisableBorder(bottomBorder);
        DisableBorder(topBorder);
    }

    private static void DisableBorder(RawImage image)
    {
        if (image != null) image.enabled = false;
    }
}
