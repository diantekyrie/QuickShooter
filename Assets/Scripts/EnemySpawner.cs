using UnityEngine;

// Spawns enemies just outside the screen edges, faster as the round goes on.
public class EnemySpawner : MonoBehaviour
{
    Transform player;
    Transform parent;
    Camera cam;
    float nextSpawnTime;

    public void Init(Transform player, Transform parent)
    {
        this.player = player;
        this.parent = parent;
        cam = Camera.main;
        nextSpawnTime = Time.time + 1f;
    }

    void Update()
    {
        var game = GameManager.Instance;
        if (game == null || game.IsGameOver || game.IsChoosingPowerUp || Time.time < nextSpawnTime) return;

        nextSpawnTime = Time.time + GetSpawnInterval(game.Elapsed, game.Level);
        Spawn(game.Elapsed, game.Level);
    }

    void Spawn(float elapsed, int level)
    {
        float h = cam.orthographicSize + 1f;
        float w = cam.orthographicSize * cam.aspect + 1f;
        Vector2 pos = Random.value < 0.5f
            ? new Vector2(Random.Range(-w, w), Random.value < 0.5f ? -h : h)
            : new Vector2(Random.value < 0.5f ? -w : w, Random.Range(-h, h));

        var type = PickType(elapsed, level);
        var go = SpriteFactory.Create(type.Name, SpriteFactory.Circle, Palette.Ink, type.Size, parent, SortOrder.Enemy);
        go.transform.position = pos;
        SpriteFactory.AddTrigger(go);
        CombatVisuals.BuildEnemy(go.transform, type);

        // Everything gets up to 80% faster over time, and one hit tougher after 45s.
        float speedMultiplier = 1f + Mathf.Min(elapsed * 0.01f + (level - 1) * 0.04f, 0.8f);
        int bonusHealth = elapsed > 45f ? 1 : 0;
        go.AddComponent<Enemy>().Init(player, type, speedMultiplier, bonusHealth);
    }

    // New enemy kinds unlock as the round goes on, so the first seconds stay simple.
    static EnemyType PickType(float elapsed, int level)
    {
        float r = Random.value;
        if ((elapsed > 40f || level >= 5) && r < 0.12f) return EnemyType.Tank;
        if ((elapsed > 25f || level >= 3) && r < 0.32f) return EnemyType.Shooter;
        if ((elapsed > 10f || level >= 2) && r < 0.55f) return EnemyType.Dasher;
        return EnemyType.Drifter;
    }

    // Relic levels increase pressure without an abrupt difficulty jump.
    float GetSpawnInterval(float elapsed, int level)
    {
        return Mathf.Max(0.55f, 1f - (level - 1) * 0.06f - Mathf.Min(elapsed * 0.002f, 0.15f));
    }
}
