using UnityEngine;
using UnityEngine.UI;

/// <summary>Paint the room across the drawable canvas. Its page and controls stay inside the safe area.</summary>
[RequireComponent(typeof(Image))]
public sealed class UiRoomBackdrop : BaseMeshEffect
{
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
        if (!IsActive() || mesh.currentVertCount != 4 || image.sprite == null || image.canvas == null) return;
        var canvas = (RectTransform)image.canvas.rootCanvas.transform;
        var area = canvas.rect;
        var sprite = image.sprite.rect.size;
        float scale = Mathf.Max(area.width / sprite.x, area.height / sprite.y);
        var half = sprite * (scale * .5f);
        var vertex = new UIVertex();
        // Simple uGUI image vertices run clockwise from the bottom left.
        for (int i = 0; i < 4; i++)
        {
            mesh.PopulateUIVertex(ref vertex, i);
            var corner = new Vector2(i < 2 ? -half.x : half.x, i == 0 || i == 3 ? -half.y : half.y);
            vertex.position = image.rectTransform.InverseTransformPoint(canvas.TransformPoint(area.center + corner));
            mesh.SetUIVertex(vertex, i);
        }
    }
}
