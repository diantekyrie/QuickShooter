using UnityEngine;

public class Bullet : MonoBehaviour
{
    const float Lifetime = 2f;

    Vector2 velocity;
    float dieAt;

    public static void Spawn(Vector2 position, Vector2 direction, float speed, Transform parent)
    {
        var go = SpriteFactory.Create("Bullet", SpriteFactory.Circle, Palette.Bullet, 0.22f, parent, SortOrder.Bullet);
        go.transform.position = position;
        SpriteFactory.AddTrigger(go);
        // Added after positioning, or the first trail segment would streak from the origin.
        SpriteFactory.AddTrail(go, Palette.Bullet, 0.16f, 0.07f, SortOrder.Bullet);
        var bullet = go.AddComponent<Bullet>();
        bullet.velocity = direction * speed;
        bullet.dieAt = Time.time + Lifetime;
    }

    void Update()
    {
        transform.position += (Vector3)(velocity * Time.deltaTime);
        if (Time.time >= dieAt) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Enemy enemy))
        {
            enemy.TakeDamage(1, velocity);
            Destroy(gameObject);
        }
    }
}
