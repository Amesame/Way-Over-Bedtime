using UnityEngine;

/// <summary>Authored glass coordinates, independent of minigame renderer state.</summary>
public sealed class PhoneScreenSurface : MonoBehaviour
{
    public Vector2 center;
    public Vector2 size = new Vector2(4,2);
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
        return normalized.x >= 0 && normalized.x <= 1 && normalized.y >= 0 && normalized.y <= 1;
    }
}
