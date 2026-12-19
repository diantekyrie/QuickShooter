using UnityEngine;

// Layered primitives give the player and enemies readable silhouettes from above.
public static class CombatVisuals
{
    static GameObject Part(Transform parent, string name, Sprite sprite, Color color,
        Vector2 position, Vector2 scale, int order, float angle = 0f)
    {
        var part = SpriteFactory.Create(name, sprite, color, 1f, parent, order);
        part.transform.localPosition = position;
        part.transform.localScale = new Vector3(scale.x, scale.y, 1f);
        part.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
        return part;
    }

    public static void BuildPlayer(Transform player)
    {
        // The gun points along local up, the same direction used by aiming and bullets.
        Part(player, "Left boot", SpriteFactory.Square, Palette.Steel,
            new Vector2(-0.22f, -0.36f), new Vector2(0.22f, 0.29f), SortOrder.Player + 1);
        Part(player, "Right boot", SpriteFactory.Square, Palette.Steel,
            new Vector2(0.22f, -0.36f), new Vector2(0.22f, 0.29f), SortOrder.Player + 1);
        Part(player, "Left shoulder", SpriteFactory.Circle, Palette.LightSteel,
            new Vector2(-0.39f, 0.02f), new Vector2(0.31f, 0.34f), SortOrder.Player + 2);
        Part(player, "Right shoulder", SpriteFactory.Circle, Palette.LightSteel,
            new Vector2(0.39f, 0.02f), new Vector2(0.31f, 0.34f), SortOrder.Player + 2);
        Part(player, "Torso", SpriteFactory.Square, Palette.Steel,
            new Vector2(0f, -0.02f), new Vector2(0.64f, 0.7f), SortOrder.Player + 2);
        Part(player, "Chest plate", SpriteFactory.Square, Palette.LightSteel,
            new Vector2(0f, 0.04f), new Vector2(0.49f, 0.42f), SortOrder.Player + 3);
        Part(player, "Chest light", SpriteFactory.Square, Palette.Player,
            new Vector2(0f, 0.07f), new Vector2(0.2f, 0.09f), SortOrder.Player + 4);
        Part(player, "Helmet", SpriteFactory.Circle, Palette.Ink,
            new Vector2(0f, 0.24f), new Vector2(0.41f, 0.43f), SortOrder.Player + 5);
        Part(player, "Visor", SpriteFactory.Square, Palette.Player,
            new Vector2(0f, 0.37f), new Vector2(0.29f, 0.1f), SortOrder.Player + 6);
        Part(player, "Gun housing", SpriteFactory.Square, Palette.Ink,
            new Vector2(0.21f, 0.34f), new Vector2(0.25f, 0.57f), SortOrder.Player + 7);
        Part(player, "Gun rail", SpriteFactory.Square, Palette.LightSteel,
            new Vector2(0.21f, 0.47f), new Vector2(0.11f, 0.44f), SortOrder.Player + 8);
        Part(player, "Gun muzzle", SpriteFactory.Square, Palette.Bullet,
            new Vector2(0.21f, 0.73f), new Vector2(0.16f, 0.08f), SortOrder.Player + 8);
        var flash = Part(player, "Muzzle flash", SpriteFactory.Diamond, Palette.Bullet,
            new Vector2(0.21f, 0.88f), new Vector2(0.35f, 0.4f), SortOrder.Player + 9);
        flash.GetComponent<SpriteRenderer>().enabled = false;
    }

    public static void BuildEnemy(Transform enemy)
    {
        BuildEnemy(enemy, EnemyType.Drifter);
    }

    // Each kind gets its own silhouette in its own color; local up is where it faces.
    // Parts are sized for a 1-unit body; the enemy's scale (EnemyType.Size) does the rest.
    public static void BuildEnemy(Transform enemy, EnemyType type)
    {
        Color c = type.Color;
        if (type == EnemyType.Dasher) BuildDasher(enemy, c);
        else if (type == EnemyType.Shooter) BuildShooter(enemy, c);
        else if (type == EnemyType.Tank) BuildTank(enemy, c);
        else BuildDrone(enemy, c);
    }

    static void BuildDrone(Transform enemy, Color c)
    {
        Part(enemy, "Outer armor", SpriteFactory.Diamond, c,
            Vector2.zero, new Vector2(0.92f, 0.92f), SortOrder.Enemy + 1);
        Part(enemy, "Inner armor", SpriteFactory.Diamond, Palette.Steel,
            Vector2.zero, new Vector2(0.67f, 0.67f), SortOrder.Enemy + 2);
        Part(enemy, "Sensor", SpriteFactory.Circle, c,
            new Vector2(0f, 0.12f), new Vector2(0.3f, 0.3f), SortOrder.Enemy + 3);
        Part(enemy, "Sensor slit", SpriteFactory.Square, Color.white,
            new Vector2(0f, 0.19f), new Vector2(0.21f, 0.045f), SortOrder.Enemy + 4);
        Part(enemy, "Left pincer", SpriteFactory.Square, c,
            new Vector2(-0.43f, 0.2f), new Vector2(0.13f, 0.35f), SortOrder.Enemy + 2, 25f);
        Part(enemy, "Right pincer", SpriteFactory.Square, c,
            new Vector2(0.43f, 0.2f), new Vector2(0.13f, 0.35f), SortOrder.Enemy + 2, -25f);
    }

    // Slim interceptor with twin thrusters: reads as "fast" at a glance.
    static void BuildDasher(Transform enemy, Color c)
    {
        Part(enemy, "Hull", SpriteFactory.Dart, c,
            Vector2.zero, new Vector2(0.85f, 1.05f), SortOrder.Enemy + 1);
        Part(enemy, "Core", SpriteFactory.Dart, Palette.Steel,
            new Vector2(0f, -0.04f), new Vector2(0.55f, 0.68f), SortOrder.Enemy + 2);
        Part(enemy, "Left thruster", SpriteFactory.Square, Palette.LightSteel,
            new Vector2(-0.2f, -0.42f), new Vector2(0.12f, 0.17f), SortOrder.Enemy + 2);
        Part(enemy, "Right thruster", SpriteFactory.Square, Palette.LightSteel,
            new Vector2(0.2f, -0.42f), new Vector2(0.12f, 0.17f), SortOrder.Enemy + 2);
        Part(enemy, "Sensor", SpriteFactory.Circle, c,
            new Vector2(0f, 0.22f), new Vector2(0.18f, 0.18f), SortOrder.Enemy + 3);
    }

    // Gun platform with a forward barrel, so players know it will shoot.
    static void BuildShooter(Transform enemy, Color c)
    {
        Part(enemy, "Hull", SpriteFactory.Triangle, c,
            new Vector2(0f, -0.05f), new Vector2(1f, 1f), SortOrder.Enemy + 1);
        Part(enemy, "Inner hull", SpriteFactory.Triangle, Palette.Steel,
            new Vector2(0f, -0.08f), new Vector2(0.68f, 0.68f), SortOrder.Enemy + 2);
        Part(enemy, "Barrel", SpriteFactory.Square, Palette.LightSteel,
            new Vector2(0f, 0.45f), new Vector2(0.12f, 0.45f), SortOrder.Enemy + 3);
        Part(enemy, "Sensor", SpriteFactory.Circle, c,
            new Vector2(0f, 0.02f), new Vector2(0.26f, 0.26f), SortOrder.Enemy + 4);
        Part(enemy, "Sensor slit", SpriteFactory.Square, Color.white,
            new Vector2(0f, 0.06f), new Vector2(0.18f, 0.04f), SortOrder.Enemy + 5);
    }

    // Heavy layered plating with bolts: reads as "tough".
    static void BuildTank(Transform enemy, Color c)
    {
        Part(enemy, "Outer plating", SpriteFactory.Hexagon, c,
            Vector2.zero, new Vector2(1f, 1f), SortOrder.Enemy + 1);
        Part(enemy, "Armor", SpriteFactory.Hexagon, Palette.Steel,
            Vector2.zero, new Vector2(0.78f, 0.78f), SortOrder.Enemy + 2);
        Part(enemy, "Inner plate", SpriteFactory.Hexagon, Palette.Ink,
            Vector2.zero, new Vector2(0.45f, 0.45f), SortOrder.Enemy + 3);
        for (int i = 0; i < 6; i++)
        {
            float angle = i * 60f * Mathf.Deg2Rad;
            Part(enemy, "Bolt", SpriteFactory.Square, Palette.LightSteel,
                new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 0.3f, new Vector2(0.06f, 0.06f), SortOrder.Enemy + 3);
        }
        Part(enemy, "Sensor", SpriteFactory.Circle, c,
            new Vector2(0f, 0.1f), new Vector2(0.2f, 0.2f), SortOrder.Enemy + 4);
        Part(enemy, "Sensor slit", SpriteFactory.Square, Color.white,
            new Vector2(0f, 0.14f), new Vector2(0.15f, 0.035f), SortOrder.Enemy + 5);
    }
}
