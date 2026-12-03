using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
[RequireComponent(typeof(CanvasRenderer))]
public class MenuBackground : MaskableGraphic
{
    protected override void OnEnable()
    {
        base.OnEnable();
        raycastTarget = false;
        SetAllDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        // Dark green night sky
        Rectangle(vh, 0, 0, 1, 1, Hex("#080F0C"));

        // Dark forest green ground
        Rectangle(vh, 0, 0, 1, 0.34f, Hex("#14251C"));

        // Retro green sunset
        Sunset(vh);

        // City skyline
        float[] heights = {
            .27f, .36f, .22f, .43f,
            .29f, .20f, .32f, .40f,
            .25f, .36f, .19f, .30f,
            .23f, .38f, .26f
        };

        for (int i = 0; i < heights.Length; i++)
        {
            float x = i / 15f;
            float h = heights[i];

            // Building outline
            Rectangle(vh, x, .34f, .057f, h,
                Hex("#244A32"));

            // Building interior
            Rectangle(vh, x + .0015f, .343f,
                .054f, h - .006f, Hex("#0B1610"));

            // Green and mint windows
            for (float y = .36f;
                 y < .34f + h - .025f;
                 y += .047f)
            {
                Rectangle(vh, x + .012f, y,
                    .008f, .018f, Hex("#236B50"));

                Rectangle(vh, x + .035f, y,
                    .008f, .018f, Hex("#39752D"));
            }
        }

        // Dark road
        Quad(vh,
            new Vector2(.02f, 0),
            new Vector2(.98f, 0),
            new Vector2(.65f, .34f),
            new Vector2(.35f, .34f),
            Hex("#080F0C"));

        // Left neon green road edge
        Quad(vh,
            new Vector2(.012f, 0),
            new Vector2(.022f, 0),
            new Vector2(.353f, .34f),
            new Vector2(.347f, .34f),
            Hex("#39FF14"));

        // Right neon green road edge
        Quad(vh,
            new Vector2(.978f, 0),
            new Vector2(.988f, 0),
            new Vector2(.653f, .34f),
            new Vector2(.647f, .34f),
            Hex("#39FF14"));

        // Mint dashed center line
        for (float y = .01f; y < .32f; y += .075f)
        {
            Rectangle(vh, .498f, y,
                .004f, .035f, Hex("#00B88E"));
        }
    }

    private void Sunset(VertexHelper vh)
    {
        float cx = .77f;
        float cy = .57f;
        float rx = .135f;
        float ry = .24f;

        for (int i = 0; i < 120; i++)
        {
            float y = -1f + i * 2f / 120f;
            float nextY = y + 2f / 120f;

            // Horizontal gaps in lower half
            if (y < 0 && i % 12 < 4)
                continue;

            float w1 = Mathf.Sqrt(
                Mathf.Max(0, 1 - y * y)) * rx;

            float w2 = Mathf.Sqrt(
                Mathf.Max(0, 1 - nextY * nextY)) * rx;

            Quad(vh,
                new Vector2(cx - w1, cy + y * ry),
                new Vector2(cx + w1, cy + y * ry),
                new Vector2(cx + w2, cy + nextY * ry),
                new Vector2(cx - w2, cy + nextY * ry),
                Hex("#235C32"));
        }
    }

    private void Rectangle(VertexHelper vh,
        float x, float y, float w, float h, Color c)
    {
        Quad(vh,
            new Vector2(x, y),
            new Vector2(x + w, y),
            new Vector2(x + w, y + h),
            new Vector2(x, y + h), c);
    }

    private void Quad(VertexHelper vh,
        Vector2 a, Vector2 b,
        Vector2 c, Vector2 d, Color color)
    {
        int index = vh.currentVertCount;

        vh.AddVert(Position(a), color, Vector2.zero);
        vh.AddVert(Position(b), color, Vector2.zero);
        vh.AddVert(Position(c), color, Vector2.zero);
        vh.AddVert(Position(d), color, Vector2.zero);

        vh.AddTriangle(index, index + 2, index + 1);
        vh.AddTriangle(index, index + 3, index + 2);
    }

    private Vector3 Position(Vector2 p)
    {
        Rect r = rectTransform.rect;

        return new Vector3(
            r.xMin + p.x * r.width,
            r.yMin + p.y * r.height,
            0);
    }

    private Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color c);
        return c;
    }
}
