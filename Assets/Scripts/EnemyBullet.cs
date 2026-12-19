using System.Collections.Generic;
using UnityEngine;

// Fired by Shooter enemies; hurts only the player.
public class EnemyBullet : MonoBehaviour
{
    public static readonly List<EnemyBullet> All = new List<EnemyBullet>();

    const float Lifetime = 4f;

    Vector2 velocity;
    float dieAt;

    public static void Spawn(Vector2 position, Vector2 direction, float speed, Transform parent)
    {
        var go = SpriteFactory.Create("EnemyBullet", SpriteFactory.Circle, Palette.EnemyBullet, 0.3f, parent, SortOrder.Bullet);
        go.transform.position = position;
        SpriteFactory.AddTrigger(go);
        SpriteFactory.AddTrail(go, Palette.EnemyBullet, 0.2f, 0.12f, SortOrder.Bullet);
        var bullet = go.AddComponent<EnemyBullet>();
        bullet.velocity = direction * speed;
        bullet.dieAt = Time.time + Lifetime;
    }

    void OnEnable() => All.Add(this);
    void OnDisable() => All.Remove(this);

    void Update()
    {
        var game = GameManager.Instance;
        if (game != null && game.IsGameOver) return;
        transform.position += (Vector3)(velocity * Time.deltaTime);
        if (Time.time >= dieAt) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerController player))
        {
            player.TakeHit();
            Destroy(gameObject);
        }
    }
}
