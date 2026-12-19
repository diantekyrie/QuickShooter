using UnityEngine;

// A single spark: flies outward, slows down, shrinks and fades.
public class Particle : MonoBehaviour
{
    const float Drag = 5f;

    Vector2 velocity;
    float lifetime;
    float age;
    Vector3 startScale;
    SpriteRenderer sprite;
    Color startColor;

    public static void Burst(Vector2 position, Color color, int count, float speed, float size)
    {
        var parent = GameManager.Instance != null ? GameManager.Instance.transform : null;
        for (int i = 0; i < count; i++)
        {
            var go = SpriteFactory.Create("Particle", SpriteFactory.Square, color, size * Random.Range(0.6f, 1.2f), parent, SortOrder.Particles);
            go.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)));
            var p = go.AddComponent<Particle>();
            p.velocity = Random.insideUnitCircle.normalized * speed * Random.Range(0.4f, 1f);
            p.lifetime = Random.Range(0.25f, 0.5f);
        }
    }

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        startColor = sprite.color;
        startScale = transform.localScale;
    }

    void Update()
    {
        age += Time.deltaTime;
        if (age >= lifetime)
        {
            Destroy(gameObject);
            return;
        }

        float t = age / lifetime;
        velocity *= Mathf.Max(0f, 1f - Drag * Time.deltaTime);
        transform.position += (Vector3)(velocity * Time.deltaTime);
        transform.localScale = startScale * (1f - t);
        sprite.color = new Color(startColor.r, startColor.g, startColor.b, startColor.a * (1f - t));
    }
}
