using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Replaces an Image's mesh, not its component: serialized Image references, raycasts,
/// stencil masks, RectMask2D clipping and CanvasGroup fades keep their original owner.
/// All contours stay inside the layout rectangle; no raster plate is stretched.
/// </summary>
[DisallowMultipleComponent, RequireComponent(typeof(Image))]
public sealed class StorybookPanel : BaseMeshEffect
{
    public StorybookPanelStyle style;
    private const int CornerSteps = 8;
    private const int ContourVertices = (CornerSteps + 1) * 4;
    private static readonly Vector2[] Directions = CreateDirections();

    private static Vector2[] CreateDirections()
    {
        var directions = new Vector2[ContourVertices];
        for (int corner = 0; corner < 4; corner++)
            for (int step = 0; step <= CornerSteps; step++)
            {
                float angle = (corner * 90f + step * 90f / CornerSteps) * Mathf.Deg2Rad;
                directions[corner * (CornerSteps + 1) + step] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            }
        return directions;
    }

    public override void ModifyMesh(VertexHelper mesh)
    {
        if (!IsActive() || style == null) return;
        var rect = graphic.GetPixelAdjustedRect();
        mesh.Clear();
        if (rect.width <= 0 || rect.height <= 0) return;
        float half = Mathf.Min(rect.width, rect.height) * .5f;
        float radius = Mathf.Min(style.cornerRadius, half);
        // One physical pixel of feathering regardless of the Canvas reference resolution.
        float aa = Mathf.Min(1f / Mathf.Max(.01f, graphic.canvas != null ? graphic.canvas.scaleFactor : 1), half * .1f);
        float depth = Mathf.Min(style.depthWidth, half * .1f);
        float edge = Mathf.Min(style.edgeWidth, half * .1f);
        AddContour(mesh, rect, radius, 0, 0, 0);
        AddContour(mesh, rect, radius, aa, 1, 1);
        AddContour(mesh, rect, radius, aa + depth, 2, 2);
        AddContour(mesh, rect, radius, aa + depth + edge, 3, 3);
        // Tessellate the interior wash, rather than interpolating one flat four-corner gradient.
        // Eight nested contours give broad brush marks enough samples without texture memory.
        float fillInset = aa + depth + edge + aa;
        AddContour(mesh, rect, radius, fillInset, 4, 4);
        const int washRings = 8;
        for (int ring = 1; ring < washRings; ring++)
        {
            float scale = 1 - ring / (float)washRings;
            int start = mesh.currentVertCount;
            for (int i = 0; i < ContourVertices; i++)
            {
                var boundary = ContourPoint(rect, radius, fillInset, i);
                var point = rect.center + (boundary - rect.center) * scale;
                AddVertex(mesh, point, Fill(point, rect));
                ConnectRing(mesh, start, i);
            }
        }
        int last = mesh.currentVertCount - ContourVertices;
        int center = mesh.currentVertCount;
        AddVertex(mesh, rect.center, Fill(rect.center, rect));
        for (int i = 0; i < ContourVertices; i++)
            mesh.AddTriangle(center, last + i, last + (i + 1) % ContourVertices);
    }

    private void AddContour(VertexHelper mesh, Rect bounds, float outerRadius, float inset, int band, int ring)
    {
        for (int i = 0; i < ContourVertices; i++)
        {
            var point = ContourPoint(bounds, outerRadius, inset, i);
            Color tint;
            if (band == 0) tint = Color.clear;
            else if (band == 1) tint = style.depth;
            else if (band == 2 || band == 3)
            {
                float warmth = Mathf.Clamp01(.5f + (point.y - bounds.center.y) / bounds.height * .35f
                    - (point.x - bounds.center.x) / bounds.width * .25f);
                tint = Color.Lerp(style.coolEdge, style.warmEdge, warmth);
                if (band == 3) tint = Color.Lerp(tint, Fill(point, bounds), .35f);
            }
            else tint = Fill(point, bounds);
            AddVertex(mesh, point, tint);
            if (ring == 0) continue;
            ConnectRing(mesh, ring * ContourVertices, i);
        }
    }

    private void ConnectRing(VertexHelper mesh, int start, int i)
    {
        int current = start + i, next = start + (i + 1) % ContourVertices;
        mesh.AddTriangle(current - ContourVertices, current, next);
        mesh.AddTriangle(next, next - ContourVertices, current - ContourVertices);
    }

    private Vector2 ContourPoint(Rect bounds, float outerRadius, float inset, int index)
    {
        var rect = new Rect(bounds.xMin + inset, bounds.yMin + inset,
            bounds.width - inset * 2, bounds.height - inset * 2);
        float radius = Mathf.Max(0, outerRadius - inset);
        int corner = index / (CornerSteps + 1);
        var center = new Vector2(corner == 0 || corner == 3 ? rect.xMax - radius : rect.xMin + radius,
            corner < 2 ? rect.yMax - radius : rect.yMin + radius);
        var point = center + Directions[index] * radius;
        // A slight inward pencil wobble avoids a machine-perfect dashboard border.
        float wave = style.edgeWaver * (.5f + .3f * Mathf.Sin(index * 1.73f) + .2f * Mathf.Sin(index * .67f));
        return point + (bounds.center - point).normalized * wave;
    }

    private Color Fill(Vector2 point, Rect rect)
    {
        float u = Mathf.InverseLerp(rect.xMin, rect.xMax, point.x);
        float v = Mathf.InverseLerp(rect.yMin, rect.yMax, point.y);
        var tint = Color.Lerp(style.lowerFill, style.upperFill, v);
        float alpha = tint.a;
        // Soft overlapping pigment pools and two broad diagonal brush passes. These are
        // intentionally low frequency: no grain, fabric weave, sparkles or detail behind copy.
        float pool = .5f + .5f * Mathf.Sin(u * 6.1f + v * 3.7f + .4f);
        float overlap = .5f + .5f * Mathf.Sin(u * 3.8f - v * 5.2f + 1.7f);
        tint = Color.Lerp(tint, style.plumPigment, style.pigmentStrength * (.2f + pool * .8f));
        tint = Color.Lerp(tint, style.indigoPigment, style.pigmentStrength * overlap * .7f);
        float upperStroke = (v - (.81f - .25f * u + .04f * Mathf.Sin(u * 5.2f))) / .16f;
        float lowerStroke = (v - (.14f + .24f * u + .04f * Mathf.Sin(u * 4.3f))) / .13f;
        tint = Color.Lerp(tint, style.warmPigment, Mathf.Exp(-upperStroke * upperStroke) * style.pigmentStrength * .22f);
        tint = Color.Lerp(tint, style.indigoPigment, Mathf.Exp(-lowerStroke * lowerStroke) * style.pigmentStrength * .5f);
        // Faint pigment gathering at the paper's cut edge gives depth without a plastic bevel.
        float margin = Mathf.Min(Mathf.Min(u, 1 - u), Mathf.Min(v, 1 - v));
        float edgeWash = Mathf.Clamp01(1 - margin / .075f) * (.55f + .45f * overlap);
        tint = Color.Lerp(tint, style.plumPigment, edgeWash * style.pigmentStrength * .25f);
        tint.a = alpha;
        return tint;
    }

    private void AddVertex(VertexHelper mesh, Vector2 point, Color tint)
    {
        var vertex = UIVertex.simpleVert;
        vertex.position = point;
        vertex.color = tint * graphic.color;
        // A migrated Image has no sprite and uses uGUI's white texture; masks use the same mesh.
        vertex.uv0 = Vector2.zero;
        mesh.AddVert(vertex);
    }
}
