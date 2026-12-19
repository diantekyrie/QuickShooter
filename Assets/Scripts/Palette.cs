using UnityEngine;

// Steel, signal cyan, and warning red for the arena shooter.
public static class Palette
{
    public static readonly Color Background = new Color(0.035f, 0.055f, 0.07f);
    public static readonly Color Grid = new Color(0.25f, 0.44f, 0.5f, 0.16f);
    public static readonly Color Star = new Color(0.45f, 0.7f, 0.75f);
    public static readonly Color Player = new Color(0.24f, 0.91f, 0.89f);
    public static readonly Color Bullet = new Color(1f, 0.79f, 0.35f);
    public static readonly Color Enemy = new Color(1f, 0.29f, 0.29f);
    public static readonly Color HitSpark = Color.white;
    public static readonly Color Steel = new Color(0.14f, 0.22f, 0.27f);
    public static readonly Color LightSteel = new Color(0.43f, 0.57f, 0.61f);
    public static readonly Color Ink = new Color(0.025f, 0.045f, 0.06f);
    public static readonly Color Dasher = new Color(1f, 0.57f, 0.24f);
    public static readonly Color Shooter = new Color(0.82f, 0.39f, 1f);
    public static readonly Color Tank = new Color(1f, 0.39f, 0.39f);
    public static readonly Color EnemyBullet = new Color(1f, 0.43f, 0.64f);
    public static readonly Color PowerSpread = new Color(1f, 0.78f, 0.26f);
    public static readonly Color PowerRapid = new Color(0.35f, 0.75f, 1f);
    public static readonly Color PowerHeal = new Color(0.35f, 1f, 0.53f);
    public static readonly Color PowerBomb = new Color(1f, 0.4f, 0.32f);
}

// Draw order: higher numbers are drawn on top.
public static class SortOrder
{
    public const int Background = -10;
    public const int Stars = -9;
    public const int Enemy = 0;
    public const int Bullet = 1;
    public const int Player = 2;
    public const int Particles = 3;
}
