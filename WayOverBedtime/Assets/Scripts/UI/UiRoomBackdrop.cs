using UnityEngine;
using UnityEngine.UI;

/// <summary>Paint the room across the whole drawable canvas. Its page and controls stay inside the safe area.</summary>
[RequireComponent(typeof(Image))]
public sealed class UiRoomBackdrop : BaseMeshEffect
{
    [Tooltip("Point of the artwork kept visible, in normalized bottom-left coordinates.")]
    public Vector2 focalPoint = new Vector2(.5f, .5f);
    private int revision = -1;

    private void LateUpdate()
    {
        // Flipping an asymmetric cutout can move the page without changing its dimensions.
        if (revision == UiRoot.Revision) return;
        revision = UiRoot.Revision;
        graphic.SetVerticesDirty();
    }

    public override void ModifyMesh(VertexHelper mesh)
    {
        var image = (Image)graphic;
        if (!IsActive() || mesh.currentVertCount != 4 || image.canvas == null) return;
        var canvas = (RectTransform)image.canvas.rootCanvas.transform;
        var area = canvas.rect;
        // A flat scrim has no artwork to cover with; it still has to fill the frame.
        var sprite = image.sprite != null ? image.sprite.rect.size : area.size;
        if (sprite.x <= 0 || sprite.y <= 0) return;
        float scale = Mathf.Max(area.width / sprite.x, area.height / sprite.y);
        var covered = sprite * scale;
        var overhang = covered - area.size;
        var offset = new Vector2(overhang.x * (.5f - Mathf.Clamp01(focalPoint.x)),
            overhang.y * (.5f - Mathf.Clamp01(focalPoint.y)));
        var centre = area.center + offset;
        var half = covered * .5f;
        var vertex = new UIVertex();
        // Simple uGUI image vertices run clockwise from the bottom left.
        for (int i = 0; i < 4; i++)
        {
            mesh.PopulateUIVertex(ref vertex, i);
            var corner = new Vector2(i < 2 ? -half.x : half.x, i == 0 || i == 3 ? -half.y : half.y);
            vertex.position = image.rectTransform.InverseTransformPoint(canvas.TransformPoint(centre + corner));
            mesh.SetUIVertex(vertex, i);
        }
    }
}
