using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
[RequireComponent(typeof(CanvasRenderer))]
public class SpeakerIcon : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        // Speaker body
        Line(vh, 0.1f, 0.35f, 0.3f, 0.35f);
        Line(vh, 0.1f, 0.35f, 0.1f, 0.65f);
        Line(vh, 0.1f, 0.65f, 0.3f, 0.65f);
        Line(vh, 0.3f, 0.65f, 0.55f, 0.85f);
        Line(vh, 0.55f, 0.85f, 0.55f, 0.15f);
        Line(vh, 0.55f, 0.15f, 0.3f, 0.35f);

        // Sound waves
        Arc(vh, 0.52f, 0.5f, 0.22f);
        Arc(vh, 0.52f, 0.5f, 0.40f);
    }

    private void Arc(VertexHelper vh, float x,
        float y, float radius)
    {
        for (int i = 0; i < 20; i++)
        {
            float a = Mathf.Lerp(-0.8f, 0.8f, i / 20f);
            float b = Mathf.Lerp(-0.8f, 0.8f, (i + 1) / 20f);

            Line(vh,
                x + Mathf.Cos(a) * radius,
                y + Mathf.Sin(a) * radius,
                x + Mathf.Cos(b) * radius,
                y + Mathf.Sin(b) * radius);
        }
    }

    private void Line(VertexHelper vh,
        float x1, float y1, float x2, float y2)
    {
        Rect r = rectTransform.rect;

        Vector2 a = new Vector2(
            r.xMin + x1 * r.width,
            r.yMin + y1 * r.height);

        Vector2 b = new Vector2(
            r.xMin + x2 * r.width,
            r.yMin + y2 * r.height);

        Vector2 n = new Vector2(
            -(b - a).y, (b - a).x).normalized * 1.8f;

        int i = vh.currentVertCount;

        vh.AddVert(a + n, color, Vector2.zero);
        vh.AddVert(b + n, color, Vector2.zero);
        vh.AddVert(b - n, color, Vector2.zero);
        vh.AddVert(a - n, color, Vector2.zero);

        vh.AddTriangle(i, i + 1, i + 2);
        vh.AddTriangle(i, i + 2, i + 3);
    }
}
