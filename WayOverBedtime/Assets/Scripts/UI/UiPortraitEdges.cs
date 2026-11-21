using UnityEngine;
using UnityEngine.UI;

/// <summary>Blend the cut sides of a square portrait into the illustrated room.</summary>
[RequireComponent(typeof(Image))]
public sealed class UiPortraitEdges : BaseMeshEffect
{
    [Range(.01f, .3f)] public float sideFeather = .12f;
    [Range(.01f, .2f)] public float topFeather = .07f;

    public override void ModifyMesh(VertexHelper mesh)
    {
        if (!IsActive() || mesh.currentVertCount != 4) return;
        UIVertex lower = default, upper = default;
        mesh.PopulateUIVertex(ref lower, 0);
        mesh.PopulateUIVertex(ref upper, 2);
        mesh.Clear();
        // The Simple Image supplies the aspect-fitted rectangle and packed UV range.
        // Keep the opaque center and lower edge, where the portrait continues offscreen.
        for (int row = 0; row < 3; row++)
        {
            float y = row == 0 ? 0 : row == 1 ? 1 - topFeather : 1;
            for (int col = 0; col < 4; col++)
            {
                float x = col == 0 ? 0 : col == 1 ? sideFeather : col == 2 ? 1 - sideFeather : 1;
                var v = lower;
                v.position.x = Mathf.Lerp(lower.position.x, upper.position.x, x);
                v.position.y = Mathf.Lerp(lower.position.y, upper.position.y, y);
                v.uv0.x = Mathf.Lerp(lower.uv0.x, upper.uv0.x, x);
                v.uv0.y = Mathf.Lerp(lower.uv0.y, upper.uv0.y, y);
                if (col == 0 || col == 3 || row == 2) v.color.a = 0;
                mesh.AddVert(v);
                if (row == 0 || col == 0) continue;
                int index = row * 4 + col;
                mesh.AddTriangle(index - 5, index - 1, index);
                mesh.AddTriangle(index, index - 4, index - 5);
            }
        }
    }
}
