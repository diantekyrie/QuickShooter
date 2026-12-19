using System;
using UnityEngine;

// Draws the game's neon shapes into textures in code, so no art files are needed.
public static class SpriteFactory
{
    // Texture resolution per shape; sprites are 1x1 world units before scaling.
    const int Res = 64;
    const float Outline = 0.13f;
    const float InnerFill = 0.18f;

    static readonly Vector2[] ShipPoints =
    {
        new Vector2(0f, 0.85f), new Vector2(0.65f, -0.75f), new Vector2(0f, -0.4f), new Vector2(-0.65f, -0.75f),
    };
    static readonly Vector2[] DiamondPoints =
    {
        new Vector2(0f, 0.85f), new Vector2(0.85f, 0f), new Vector2(0f, -0.85f), new Vector2(-0.85f, 0f),
    };

    static readonly Vector2[] DartPoints =
    {
        new Vector2(0f, 0.85f), new Vector2(0.45f, -0.8f), new Vector2(0f, -0.45f), new Vector2(-0.45f, -0.8f),
    };
    static readonly Vector2[] BoxPoints =
    {
        new Vector2(-0.7f, 0.7f), new Vector2(0.7f, 0.7f), new Vector2(0.7f, -0.7f), new Vector2(-0.7f, -0.7f),
    };
    static readonly Vector2[] TrianglePoints = RegularPolygon(3, 0.85f, 90f);
    static readonly Vector2[] HexagonPoints = RegularPolygon(6, 0.85f, 0f);

    static Sprite square, circle, ship, diamond, dart, box, triangle, hexagon, gridCell;
    static Material material;

    public static Sprite Square => Cached(ref square, () => Build(p => 1f));
    public static Sprite Circle => Cached(ref circle, () => Build(p => Mathf.Clamp01((1f - p.magnitude) * Res * 0.5f)));
    public static Sprite Ship => Cached(ref ship, () => Build(p => Polygon(p, ShipPoints)));
    public static Sprite Diamond => Cached(ref diamond, () => Build(p => Polygon(p, DiamondPoints)));
    public static Sprite Dart => Cached(ref dart, () => Build(p => Polygon(p, DartPoints)));
    public static Sprite Box => Cached(ref box, () => Build(p => Polygon(p, BoxPoints)));
    public static Sprite Triangle => Cached(ref triangle, () => Build(p => Polygon(p, TrianglePoints)));
    public static Sprite Hexagon => Cached(ref hexagon, () => Build(p => Polygon(p, HexagonPoints)));
    public static Sprite GridCell => Cached(ref gridCell, BuildGridCell);

    static Vector2[] RegularPolygon(int sides, float radius, float startDegrees)
    {
        var points = new Vector2[sides];
        for (int i = 0; i < sides; i++)
        {
            float angle = (startDegrees + i * 360f / sides) * Mathf.Deg2Rad;
            points[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
        }
        return points;
    }

    // Unlit so sprites show at full color without needing 2D lights in the scene.
    public static Material Material
    {
        get
        {
            if (material == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
                if (shader == null) shader = Shader.Find("Sprites/Default");
                material = new Material(shader);
            }
            return material;
        }
    }

    static Sprite Cached(ref Sprite cache, Func<Sprite> make)
    {
        if (cache == null) cache = make();
        return cache;
    }

    // shape maps a point in -1..1 space to an alpha value.
    static Sprite Build(Func<Vector2, float> shape)
    {
        var tex = new Texture2D(Res, Res, TextureFormat.RGBA32, false);
        for (int y = 0; y < Res; y++)
        {
            for (int x = 0; x < Res; x++)
            {
                var p = new Vector2((x + 0.5f) / Res * 2f - 1f, (y + 0.5f) / Res * 2f - 1f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, shape(p)));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, Res, Res), new Vector2(0.5f, 0.5f), Res);
    }

    // Bright outline plus a faint fill: the classic vector-arcade look.
    static float Polygon(Vector2 p, Vector2[] points)
    {
        float nearest = float.MaxValue;
        bool inside = false;
        for (int i = 0, j = points.Length - 1; i < points.Length; j = i++)
        {
            Vector2 a = points[j], b = points[i];
            nearest = Mathf.Min(nearest, DistanceToSegment(p, a, b));
            if ((a.y > p.y) != (b.y > p.y) && p.x < (b.x - a.x) * (p.y - a.y) / (b.y - a.y) + a.x)
                inside = !inside;
        }
        float edge = Mathf.Clamp01((Outline * 0.5f - nearest) * Res * 0.5f);
        return Mathf.Max(edge, inside ? InnerFill : 0f);
    }

    static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
        return Vector2.Distance(p, a + ab * t);
    }

    // One grid square with a line on two edges; tiling it draws the whole grid.
    static Sprite BuildGridCell()
    {
        const int size = 32;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, x == 0 || y == 0 ? 1f : 0f));
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size, 0, SpriteMeshType.FullRect);
    }

    public static GameObject Create(string name, Sprite sprite, Color color, float size, Transform parent, int order = 0)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localScale = Vector3.one * size;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sharedMaterial = Material;
        sr.sortingOrder = order;
        return go;
    }

    // A fading streak behind a moving object.
    public static void AddTrail(GameObject go, Color color, float width, float seconds, int order)
    {
        var trail = go.AddComponent<TrailRenderer>();
        trail.sharedMaterial = Material;
        trail.time = seconds;
        trail.startWidth = width;
        trail.endWidth = 0f;
        trail.startColor = color;
        trail.endColor = new Color(color.r, color.g, color.b, 0f);
        trail.minVertexDistance = 0.05f;
        trail.sortingOrder = order;
    }

    // Trigger colliders report overlaps without pushing things around.
    // Dynamic bodies with zero gravity guarantee trigger events fire for every pair.
    public static void AddTrigger(GameObject go)
    {
        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.5f;
    }
}
