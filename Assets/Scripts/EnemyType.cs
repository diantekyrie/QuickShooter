using System;
using UnityEngine;

public enum EnemyBehavior
{
    Chase,  // walks straight at the player
    Dash,   // pauses to aim, then lunges in a straight line
    Shoot,  // keeps its distance and fires at the player
}

// Stats for one kind of enemy. Adding a new kind is one more line at the bottom.
public sealed class EnemyType
{
    public readonly string Name;
    public readonly Color Color;
    public readonly float Size;
    public readonly float Speed;
    public readonly int Health;
    public readonly int Score;
    public readonly float DropChance;
    public readonly EnemyBehavior Behavior;
    readonly Func<Sprite> sprite;

    public Sprite Sprite => sprite();

    EnemyType(string name, Func<Sprite> sprite, Color color, float size, float speed, int health, int score, float dropChance, EnemyBehavior behavior)
    {
        Name = name;
        this.sprite = sprite;
        Color = color;
        Size = size;
        Speed = speed;
        Health = health;
        Score = score;
        DropChance = dropChance;
        Behavior = behavior;
    }

    //                                              shape                        color             size  speed hp  score drop
    public static readonly EnemyType Drifter = new("Drifter", () => SpriteFactory.Diamond, Palette.Enemy, 1f, 2.2f, 2, 10, 0.08f, EnemyBehavior.Chase);
    public static readonly EnemyType Dasher = new("Dasher", () => SpriteFactory.Dart, Palette.Dasher, 0.8f, 9f, 1, 15, 0.08f, EnemyBehavior.Dash);
    public static readonly EnemyType Shooter = new("Shooter", () => SpriteFactory.Triangle, Palette.Shooter, 1.1f, 2f, 3, 30, 0.2f, EnemyBehavior.Shoot);
    public static readonly EnemyType Tank = new("Tank", () => SpriteFactory.Hexagon, Palette.Tank, 1.8f, 1.1f, 8, 50, 0.5f, EnemyBehavior.Chase);
}
