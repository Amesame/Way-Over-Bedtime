using UnityEngine;

/// <summary>Authored glass coordinates, independent of minigame renderer state.</summary>
public sealed class PhoneScreenSurface : MonoBehaviour
{
    public Vector2 center;
    public Vector2 size = new Vector2(4,2);
    [Tooltip("Width and height of the painted thumbs in normalized lower glass corners. Zero keeps legacy rectangular input.")]
    public Vector2 thumbExclusion;
    [Tooltip("Local-unit radius of the rounded glass corners. Zero keeps a rectangular surface.")]
    [Min(0)] public float cornerRadius;
    public Bounds WorldBounds
    {
        get
        {
            Vector3 a = transform.TransformPoint(center-size*.5f);
            Vector3 b = transform.TransformPoint(center+size*.5f);
            return new Bounds((a+b)*.5f,new Vector3(Mathf.Abs(b.x-a.x),Mathf.Abs(b.y-a.y),.1f));
        }
    }
    public bool TryNormalize(Vector2 worldPoint, out Vector2 normalized)
    {
        Vector2 local = transform.InverseTransformPoint(worldPoint);
        normalized = new Vector2((local.x-center.x)/size.x+.5f,(local.y-center.y)/size.y+.5f);
        bool inside = normalized.x >= 0 && normalized.x <= 1 && normalized.y >= 0 && normalized.y <= 1;
        bool underThumb = normalized.y < thumbExclusion.y &&
            (normalized.x < thumbExclusion.x || normalized.x > 1 - thumbExclusion.x);
        return inside && !underThumb && !InCorner(local);
    }

    // Rounded glass matches the painted bezel; the corners belong to the frame, not the screen.
    private bool InCorner(Vector2 local)
    {
        float radius = Mathf.Min(cornerRadius, Mathf.Min(size.x, size.y) * .5f);
        if (radius <= 0) return false;
        var point = local - center;
        var inner = size * .5f - Vector2.one * radius;
        var nearest = new Vector2(Mathf.Clamp(point.x, -inner.x, inner.x), Mathf.Clamp(point.y, -inner.y, inner.y));
        return (point - nearest).sqrMagnitude > radius * radius;
    }
}
