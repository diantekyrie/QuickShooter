using UnityEngine;

// A recurring relic to recover while surviving the arena.
public class ExpeditionObjective : MonoBehaviour
{
    const float RespawnDelay = 1.5f;
    const float MinTravel = 4.5f;

    Transform player;
    Camera cam;
    CircleCollider2D pickup;
    SpriteRenderer[] visuals;
    Transform outerRing;
    Transform innerRing;
    Transform core;
    float reactivateAt;
    bool waiting;

    public static ExpeditionObjective Build(Transform parent, Transform player)
    {
        var go = SpriteFactory.Create("Ancient relic", SpriteFactory.Circle,
            new Color(0.1f, 0.21f, 0.23f, 0.38f), 1.35f, parent, SortOrder.Player);
        SpriteFactory.AddTrigger(go);
        go.GetComponent<CircleCollider2D>().radius = 0.45f;

        var relic = go.AddComponent<ExpeditionObjective>();
        relic.player = player;
        relic.cam = Camera.main;
        relic.pickup = go.GetComponent<CircleCollider2D>();

        relic.outerRing = Part(go.transform, "Outer seal", SpriteFactory.Hexagon,
            new Color(0.92f, 0.71f, 0.36f, 0.85f), 1.15f, SortOrder.Player + 1);
        relic.innerRing = Part(go.transform, "Inner seal", SpriteFactory.Diamond,
            new Color(0.36f, 0.98f, 0.84f, 0.85f), 0.88f, SortOrder.Player + 2);
        relic.core = Part(go.transform, "Relic core", SpriteFactory.Diamond,
            new Color(1f, 0.88f, 0.5f), 0.5f, SortOrder.Player + 3);
        Part(go.transform, "Core glint", SpriteFactory.Circle, Color.white,
            0.14f, SortOrder.Player + 4);

        relic.visuals = go.GetComponentsInChildren<SpriteRenderer>();
        relic.MoveToNewSite();
        return relic;
    }

    static Transform Part(Transform parent, string name, Sprite sprite, Color color, float size, int order)
    {
        return SpriteFactory.Create(name, sprite, color, size, parent, order).transform;
    }

    void Update()
    {
        var game = GameManager.Instance;
        if (game == null || game.IsGameOver) return;

        if (waiting)
        {
            if (Time.time < reactivateAt) return;
            MoveToNewSite();
            foreach (var visual in visuals) visual.enabled = true;
            pickup.enabled = true;
            waiting = false;
        }

        outerRing.Rotate(0f, 0f, 27f * Time.deltaTime);
        innerRing.Rotate(0f, 0f, -42f * Time.deltaTime);
        float pulse = 1f + Mathf.Sin(Time.time * 3.4f) * 0.12f;
        core.localScale = Vector3.one * (0.5f * pulse);
    }

    void MoveToNewSite()
    {
        float maxX = Mathf.Max(3.5f, cam.orthographicSize * cam.aspect - 1.7f);
        float maxY = cam.orthographicSize - 1.8f;
        Vector2 candidate = new Vector2(4f, 2.5f);
        for (int i = 0; i < 24; i++)
        {
            candidate = new Vector2(Random.Range(-maxX, maxX), Random.Range(-maxY, maxY));
            if (Vector2.Distance(candidate, player.position) >= MinTravel) break;
        }
        transform.position = candidate;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (waiting || !other.TryGetComponent(out PlayerController _)) return;
        var game = GameManager.Instance;
        if (game == null || game.IsGameOver) return;

        game.RecoverRelic();
        Sfx.PowerUp();
        CameraShake.Shake(0.2f);
        Particle.Burst(transform.position, new Color(1f, 0.87f, 0.48f), 22, 8f, 0.22f);
        foreach (var visual in visuals) visual.enabled = false;
        pickup.enabled = false;
        reactivateAt = Time.time + RespawnDelay;
        waiting = true;
    }
}
