using UnityEngine;

// A readable industrial floor, built as decoration so combat remains unobstructed.
public class Background : MonoBehaviour
{
    static readonly Color FloorPanel = new Color(0.065f, 0.105f, 0.13f);
    static readonly Color PanelEdge = new Color(0.17f, 0.27f, 0.31f);
    static readonly Color Marking = new Color(0.72f, 0.51f, 0.22f, 0.55f);

    static void Tile(Transform parent, string name, Vector2 position, Vector2 size, Color color, int order, float angle = 0f)
    {
        var tile = SpriteFactory.Create(name, SpriteFactory.Square, color, 1f, parent, order);
        tile.transform.localPosition = position;
        tile.transform.localScale = new Vector3(size.x, size.y, 1f);
        tile.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
    }

    public static void Build(Camera cam, Transform parent)
    {
        var floor = new GameObject("Industrial arena floor").transform;
        floor.SetParent(parent, false);
        float h = cam.orthographicSize + 1f;
        float w = cam.orthographicSize * cam.aspect + 1f;

        Tile(floor, "Floor", Vector2.zero, new Vector2(w * 2f, h * 2f),
            Palette.Background, -13);

        // Large plates and their seams provide depth without obscuring enemies.
        for (int x = -3; x <= 3; x++)
            for (int y = -2; y <= 2; y++)
            {
                Vector2 center = new Vector2(x * 4.2f, y * 4.2f);
                Tile(floor, "Plate rim", center, new Vector2(4.02f, 4.02f), PanelEdge, -12);
                Tile(floor, "Floor plate", center, new Vector2(3.94f, 3.94f), FloorPanel, -11);
                Tile(floor, "Plate inset", center, new Vector2(3.25f, 3.25f),
                    new Color(0.055f, 0.087f, 0.108f), -10);
                for (int corner = 0; corner < 4; corner++)
                {
                    float px = corner % 2 == 0 ? -1.7f : 1.7f;
                    float py = corner < 2 ? -1.7f : 1.7f;
                    Tile(floor, "Bolt", center + new Vector2(px, py),
                        new Vector2(0.09f, 0.09f), Palette.LightSteel, -9);
                }
            }

        var grid = SpriteFactory.Create("Floor grid", SpriteFactory.GridCell, Palette.Grid,
            1f, floor, -8);
        var gridRenderer = grid.GetComponent<SpriteRenderer>();
        gridRenderer.drawMode = SpriteDrawMode.Tiled;
        gridRenderer.size = new Vector2(w * 2f, h * 2f);

        // Edge warning bands frame the play area.
        for (int side = -1; side <= 1; side += 2)
        {
            Tile(floor, "Horizontal rail", new Vector2(0f, side * (h - 0.55f)),
                new Vector2(w * 2f, 0.08f), Palette.LightSteel * 0.55f, -7);
            Tile(floor, "Vertical rail", new Vector2(side * (w - 0.55f), 0f),
                new Vector2(0.08f, h * 2f), Palette.LightSteel * 0.55f, -7);
            for (int i = -8; i <= 8; i++)
                Tile(floor, "Warning stripe", new Vector2(i * 1.9f, side * (h - 0.86f)),
                    new Vector2(0.5f, 0.12f), Marking, -6, -30f);
        }

        // Recessed service vents are visual landmarks, with no collision.
        for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0) continue;
                Vector2 center = new Vector2(x * 5.8f, y * 5.8f);
                Tile(floor, "Vent surround", center, new Vector2(1.5f, 0.95f), PanelEdge, -7);
                Tile(floor, "Vent recess", center, new Vector2(1.34f, 0.79f), Palette.Ink, -6);
                for (int n = -2; n <= 2; n++)
                    Tile(floor, "Vent slat", center + new Vector2(n * 0.22f, 0f),
                        new Vector2(0.07f, 0.69f), Palette.Steel, -5);
            }

        BuildVaultDetails(floor);
    }

    static void BuildVaultDetails(Transform floor)
    {
        Color gold = new Color(0.82f, 0.57f, 0.26f, 0.48f);
        Color ancient = new Color(0.24f, 0.54f, 0.49f, 0.35f);

        // A broken seal hints that the facility was built around something older.
        var seal = SpriteFactory.Create("Ancient central seal", SpriteFactory.Hexagon,
            ancient, 3.25f, floor, -5);
        seal.transform.localPosition = Vector2.zero;
        var inner = SpriteFactory.Create("Inner seal", SpriteFactory.Diamond,
            ancient, 2.1f, floor, -4);
        inner.transform.localPosition = Vector2.zero;
        for (int i = 0; i < 4; i++)
        {
            float angle = i * 90f * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            Tile(floor, "Seal spoke", dir * 1.7f, new Vector2(0.48f, 0.045f),
                gold, -4, i * 90f);
        }

        // Four low ruins and their fragments mark the old vault's boundaries.
        for (int x = -1; x <= 1; x += 2)
            for (int y = -1; y <= 1; y += 2)
            {
                Vector2 site = new Vector2(x * 4.5f, y * 3.7f);
                var baseRing = SpriteFactory.Create("Ruined plinth", SpriteFactory.Hexagon,
                    ancient, 1.5f, floor, -4);
                baseRing.transform.localPosition = site;
                Tile(floor, "Stone core", site, new Vector2(0.64f, 0.64f),
                    new Color(0.12f, 0.22f, 0.23f, 0.8f), -3, 45f);
                Tile(floor, "Ancient inlay", site, new Vector2(0.13f, 0.59f),
                    gold, -2);
                Tile(floor, "Broken fragment", site + new Vector2(x * 0.86f, 0.32f),
                    new Vector2(0.4f, 0.1f), ancient, -4, 28f * x);
                Tile(floor, "Broken fragment", site + new Vector2(0.25f, y * 0.8f),
                    new Vector2(0.27f, 0.09f), ancient, -4, -37f * y);
            }
    }
}
