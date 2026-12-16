using UnityEngine;
using UnityEngine.UI;

// Khung sắt tối, nẹp đồng và lớp lót da cho balo và ô đồ.
[AddComponentMenu("UI/Gothic Inventory Graphic")]
[RequireComponent(typeof(CanvasRenderer))]
public sealed class GothicInventoryGraphic : MaskableGraphic
{
    public enum Surface
    {
        Panel,
        Slot,
        Hotbar
    }

    public Surface surface;
    public Sprite bloodlinesSkin;
    public override Texture mainTexture => bloodlinesSkin != null ? bloodlinesSkin.texture : base.mainTexture;

    [Range(0f, 1f)]
    public float highlight;
    private static Color C(string hex)
    {
        Color c;
        ColorUtility.TryParseHtmlString("#" + hex, out c);
        return c;
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Rect r = rectTransform.rect;
        if (r.width <= 0 || r.height <= 0)
            return;
        if (bloodlinesSkin != null)
        {
            DrawSkin(vh, r);
            return;
        }

        if (surface == Surface.Slot)
            DrawSlot(vh, r);
        else
            DrawPanel(vh, r);
    }

    private void DrawSkin(VertexHelper vh, Rect r)
    {
        Rect tex = bloodlinesSkin.textureRect;
        Vector4 border = bloodlinesSkin.border;
        float left = Mathf.Min(border.x, r.width * .5f);
        float right = Mathf.Min(border.z, r.width * .5f);
        float bottom = Mathf.Min(border.y, r.height * .5f);
        float top = Mathf.Min(border.w, r.height * .5f);
        float[] x = { r.xMin, r.xMin + left, r.xMax - right, r.xMax };
        float[] y = { r.yMin, r.yMin + bottom, r.yMax - top, r.yMax };
        float[] u = { tex.x, tex.x + border.x, tex.xMax - border.z, tex.xMax };
        float[] v = { tex.y, tex.y + border.y, tex.yMax - border.w, tex.yMax };
        Color tint = surface == Surface.Slot ? Color.Lerp(color, new Color(1f, .86f, .57f, color.a), highlight * .3f) : color;
        for (int row = 0; row < 3; row++)
            for (int col = 0; col < 3; col++)
            {
                AddSkinQuad(vh, x[col], y[row], x[col + 1], y[row + 1], new Vector2(u[col] / bloodlinesSkin.texture.width, v[row] / bloodlinesSkin.texture.height), new Vector2(u[col + 1] / bloodlinesSkin.texture.width, v[row + 1] / bloodlinesSkin.texture.height), tint);
            }
    }

    private void AddSkinQuad(VertexHelper vh, float xMin, float yMin, float xMax, float yMax, Vector2 uvMin, Vector2 uvMax, Color tint)
    {
        int start = vh.currentVertCount;
        vh.AddVert(new Vector3(xMin, yMin), tint, new Vector2(uvMin.x, uvMin.y));
        vh.AddVert(new Vector3(xMin, yMax), tint, new Vector2(uvMin.x, uvMax.y));
        vh.AddVert(new Vector3(xMax, yMax), tint, new Vector2(uvMax.x, uvMax.y));
        vh.AddVert(new Vector3(xMax, yMin), tint, new Vector2(uvMax.x, uvMin.y));
        vh.AddTriangle(start, start + 1, start + 2);
        vh.AddTriangle(start, start + 2, start + 3);
    }

    private void DrawPanel(VertexHelper v, Rect r)
    {
        bool small = surface == Surface.Hotbar;
        Box(v, new Rect(r.x - 3, r.y - 5, r.width + 6, r.height + 6), new Color(0, 0, 0, .42f));
        Bevel(v, r, 2, C("10151A"), C("7D827E"), C("050709"));
        Bevel(v, Inset(r, 3), 5, C("252A2B"), C("4E5554"), C("0B1014"));
        Bevel(v, Inset(r, 9), 1, C("11171B"), C("AA9061"), C("453A28"));
        Rect inner = Inset(r, 12);
        Box(v, inner, C("141B20"));
        DrawWoodGrain(v, inner);
        DrawPanelCorners(v, r, small);
        if (!small) DrawPanelDividers(v, r);
    }

    // Vài đường chìm nhẹ tạo cảm giác lớp lót da, không rối nền.
    private void DrawWoodGrain(VertexHelper v, Rect inner)
    {
        for (int i = 0; i < 12; i++)
        {
            float y = Mathf.Lerp(inner.yMin, inner.yMax, i / 11f);
            Line(v, new Vector2(inner.xMin, y), new Vector2(inner.xMax, y + 1), .5f, new Color(.6f, .52f, .38f, .025f));
        }
    }

    private void DrawPanelCorners(VertexHelper v, Rect r, bool small)
    {
        for (int sx = -1; sx <= 1; sx += 2)
            for (int sy = -1; sy <= 1; sy += 2)
            {
                Vector2 p = new Vector2(sx < 0 ? r.xMin + 13 : r.xMax - 13, sy < 0 ? r.yMin + 13 : r.yMax - 13);
                Line(v, p, p + new Vector2(-sx * 17, 0), 2, C("97805A"));
                Line(v, p, p + new Vector2(0, -sy * 14), 2, C("97805A"));
                Rivet(v, p, small ? 2 : 2.7f);
            }
    }

    private void DrawPanelDividers(VertexHelper v, Rect r)
    {
        float y = r.yMax - 102;
        Line(v, new Vector2(r.xMin + 35, y), new Vector2(r.xMax - 35, y), 1, C("60513B"));
        Diamond(v, new Vector2(r.center.x, y), 4, 4, C("C0A06B"));
        Line(v, new Vector2(r.xMin + 35, r.yMin + 45), new Vector2(r.xMax - 35, r.yMin + 45), 1, C("393C38"));
    }

    private void DrawSlot(VertexHelper v, Rect r)
    {
        Color gold = C("E1C28A");
        if (highlight > .001f)
            Ring(v, Inset(r, -2), 2, new Color(gold.r, gold.g, gold.b, highlight * .32f));
        Box(v, new Rect(r.x, r.y - 3, r.width, r.height), new Color(0, 0, 0, .5f));
        Bevel(v, r, 2, C("151B1E"), Color.Lerp(C("777D78"), gold, highlight), C("070B0E"));
        Bevel(v, Inset(r, 3), 3, C("343A38"), Color.Lerp(C("8B7757"), gold, highlight), C("191D1D"));
        Bevel(v, Inset(r, 7), 2, C("10161B"), C("0B1013"), C("66553C"));
        DrawSlotLining(v, r);
        DrawSlotCorners(v, r);
        if (highlight > .001f)
            Ring(v, Inset(r, 8), 1, new Color(gold.r, gold.g, gold.b, highlight * .8f));
    }

    private void DrawSlotLining(VertexHelper v, Rect r)
    {
        Rect well = Inset(r, 10);
        Box(v, well, C("1A2227"));
        Box(v, new Rect(well.x, well.y, well.width, well.height * .4f), new Color(0, 0, 0, .12f));
        for (int i = 0; i < 7; i++)
        {
            float y = Mathf.Lerp(well.yMin + 3, well.yMax - 3, i / 6f);
            Line(v, new Vector2(well.xMin + 2, y), new Vector2(well.xMax - 2, y + .5f), .4f, new Color(.7f, .58f, .36f, .055f));
        }
    }

    private void DrawSlotCorners(VertexHelper v, Rect r)
    {
        for (int sx = -1; sx <= 1; sx += 2)
            for (int sy = -1; sy <= 1; sy += 2)
            {
                Vector2 p = new Vector2(sx < 0 ? r.xMin + 5 : r.xMax - 5, sy < 0 ? r.yMin + 5 : r.yMax - 5);
                Line(v, p, p + new Vector2(-sx * 7, 0), 1, C("B39B70"));
                Line(v, p, p + new Vector2(0, -sy * 7), 1, C("B39B70"));
            }
    }

    private void Rivet(VertexHelper v, Vector2 p, float radius)
    {
        Disc(v, p + Vector2.down, radius + 1.5f, C("080A0C"));
        Disc(v, p, radius, C("726D5F"));
        Disc(v, p + new Vector2(-.7f, .7f), radius * .7f, C("363A3A"));
        Disc(v, p + new Vector2(-radius * .3f, radius * .38f), radius * .22f, C("BDB5A0"));
    }

    private void Disc(VertexHelper v, Vector2 p, float radius, Color c)
    {
        for (int i = 0; i < 16; i++)
        {
            float a = i * Mathf.PI / 8, b = (i + 1) * Mathf.PI / 8;
            Triangle(v, p, p + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius, p + new Vector2(Mathf.Cos(b), Mathf.Sin(b)) * radius, c);
        }
    }

    private void Diamond(VertexHelper v, Vector2 p, float w, float h, Color c)
    {
        Quad(v, p + Vector2.left * w, p + Vector2.up * h, p + Vector2.right * w, p + Vector2.down * h, c);
    }

    private static Rect Inset(Rect r, float n)
    {
        return new Rect(r.x + n, r.y + n, r.width - 2 * n, r.height - 2 * n);
    }

    private void Ring(VertexHelper v, Rect r, float n, Color c)
    {
        Box(v, new Rect(r.x, r.y, r.width, n), c);
        Box(v, new Rect(r.x, r.yMax - n, r.width, n), c);
        Box(v, new Rect(r.x, r.y + n, n, r.height - 2 * n), c);
        Box(v, new Rect(r.xMax - n, r.y + n, n, r.height - 2 * n), c);
    }

    private void Bevel(VertexHelper v, Rect r, float n, Color fill, Color light, Color dark, bool filled = true)
    {
        if (filled)
            Box(v, r, fill);
        Quad(v, new Vector2(r.xMin, r.yMax), new Vector2(r.xMax, r.yMax), new Vector2(r.xMax - n, r.yMax - n), new Vector2(r.xMin + n, r.yMax - n), light);
        Quad(v, new Vector2(r.xMin, r.yMin), new Vector2(r.xMin, r.yMax), new Vector2(r.xMin + n, r.yMax - n), new Vector2(r.xMin + n, r.yMin + n), Color.Lerp(light, dark, .3f));
        Quad(v, new Vector2(r.xMax, r.yMax), new Vector2(r.xMax, r.yMin), new Vector2(r.xMax - n, r.yMin + n), new Vector2(r.xMax - n, r.yMax - n), dark);
        Quad(v, new Vector2(r.xMax, r.yMin), new Vector2(r.xMin, r.yMin), new Vector2(r.xMin + n, r.yMin + n), new Vector2(r.xMax - n, r.yMin + n), dark);
    }

    private void Box(VertexHelper v, Rect r, Color c)
    {
        Quad(v, new Vector2(r.xMin, r.yMin), new Vector2(r.xMin, r.yMax), new Vector2(r.xMax, r.yMax), new Vector2(r.xMax, r.yMin), c);
    }

    private void Line(VertexHelper v, Vector2 a, Vector2 b, float width, Color c)
    {
        Vector2 n = new Vector2(-(b - a).y, (b - a).x).normalized * width * .5f;
        Quad(v, a - n, a + n, b + n, b - n, c);
    }

    private void Quad(VertexHelper v, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color tint)
    {
        int n = v.currentVertCount;
        Color final = tint * color;
        v.AddVert(a, final, Vector2.zero);
        v.AddVert(b, final, Vector2.zero);
        v.AddVert(c, final, Vector2.zero);
        v.AddVert(d, final, Vector2.zero);
        v.AddTriangle(n, n + 1, n + 2);
        v.AddTriangle(n, n + 2, n + 3);
    }

    private void Triangle(VertexHelper v, Vector2 a, Vector2 b, Vector2 c, Color tint)
    {
        int n = v.currentVertCount;
        Color final = tint * color;
        v.AddVert(a, final, Vector2.zero);
        v.AddVert(b, final, Vector2.zero);
        v.AddVert(c, final, Vector2.zero);
        v.AddTriangle(n, n + 1, n + 2);
    }
}
