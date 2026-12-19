using System.Collections.Generic;
using UnityEngine;

// Behavior shared by every enemy; its EnemyType supplies the stats.
public class Enemy : MonoBehaviour
{
    // Every living enemy, so a bomb can find them all.
    public static readonly List<Enemy> All = new List<Enemy>();

    const float Knockback = 0.3f;
    const float GrowInSeconds = 0.35f;

    const float DashWindup = 0.7f;
    const float DashDuration = 0.45f;
    const float DashWindupSpeedFactor = 0.15f;
    const float DashTelegraph = 0.25f;

    const float ShooterNear = 4.5f;
    const float ShooterFar = 6.5f;
    const float ShooterFireInterval = 2f;
    const float EnemyBulletSpeed = 6f;

    EnemyType type;
    Transform target;
    Camera cam;
    float speed;
    int health;
    bool dead;
    float flashUntil;
    Vector3 fullScale;
    float age;

    // Enemies are built from several parts, so flashes tint every part at once.
    SpriteRenderer[] parts;
    Color[] partColors;

    float stateTimer;
    bool dashing;
    Vector2 dashDirection;

    float nextShotTime;
    float strafeSign;

    public void Init(Transform target, EnemyType type, float speedMultiplier, int bonusHealth)
    {
        this.target = target;
        this.type = type;
        speed = type.Speed * speedMultiplier;
        health = type.Health + bonusHealth;
        cam = Camera.main;

        parts = GetComponentsInChildren<SpriteRenderer>();
        partColors = new Color[parts.Length];
        for (int i = 0; i < parts.Length; i++) partColors[i] = parts[i].color;

        fullScale = transform.localScale;
        // Not exactly zero: a zero-size collider can upset the physics engine.
        transform.localScale = fullScale * 0.01f;

        stateTimer = DashWindup;
        nextShotTime = Time.time + 1f;
        strafeSign = Random.value < 0.5f ? -1f : 1f;
    }

    void OnEnable() => All.Add(this);
    void OnDisable() => All.Remove(this);

    void Update()
    {
        var game = GameManager.Instance;
        if (target == null || game == null || game.IsGameOver || game.IsChoosingPowerUp) return;

        Vector2 toTarget = target.position - transform.position;
        switch (type.Behavior)
        {
            case EnemyBehavior.Chase: UpdateChase(toTarget); break;
            case EnemyBehavior.Dash: UpdateDash(toTarget); break;
            case EnemyBehavior.Shoot: UpdateShoot(toTarget); break;
        }

        // Pop into the arena (ease-out).
        age += Time.deltaTime;
        float grow = 1f - Mathf.Pow(1f - Mathf.Clamp01(age / GrowInSeconds), 3f);
        transform.localScale = fullScale * Mathf.Max(grow, 0.01f);

        // White on hit; Dashers also brighten right before they lunge, as a warning.
        bool telegraph = type.Behavior == EnemyBehavior.Dash && !dashing && stateTimer < DashTelegraph;
        float whiteness = Time.time < flashUntil ? 1f : telegraph ? 0.55f : 0f;
        for (int i = 0; i < parts.Length; i++)
            parts[i].color = Color.Lerp(partColors[i], Color.white, whiteness);
    }

    void UpdateChase(Vector2 toTarget)
    {
        transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
        Face(toTarget);
    }

    void UpdateDash(Vector2 toTarget)
    {
        stateTimer -= Time.deltaTime;
        if (dashing)
        {
            transform.position += (Vector3)(dashDirection * speed * Time.deltaTime);
            if (stateTimer <= 0f)
            {
                dashing = false;
                stateTimer = DashWindup;
            }
        }
        else
        {
            transform.position = Vector2.MoveTowards(transform.position, target.position, speed * DashWindupSpeedFactor * Time.deltaTime);
            Face(toTarget);
            if (stateTimer <= 0f)
            {
                // Direction locks in here, so the player can sidestep the lunge.
                dashing = true;
                stateTimer = DashDuration;
                dashDirection = toTarget.normalized;
            }
        }
    }

    void UpdateShoot(Vector2 toTarget)
    {
        float distance = toTarget.magnitude;
        Vector2 dir = toTarget / Mathf.Max(distance, 0.001f);

        Vector2 move;
        if (distance > ShooterFar) move = dir;
        else if (distance < ShooterNear) move = -dir;
        else move = new Vector2(-dir.y, dir.x) * strafeSign * 0.5f;
        transform.position += (Vector3)(move * speed * Time.deltaTime);
        Face(toTarget);

        if (Time.time >= nextShotTime && IsOnScreen())
        {
            nextShotTime = Time.time + ShooterFireInterval;
            // Fire from the end of the barrel.
            EnemyBullet.Spawn(transform.TransformPoint(new Vector3(0f, 0.7f, 0f)), dir, EnemyBulletSpeed, transform.parent);
            Sfx.EnemyShoot();
        }
    }

    void Face(Vector2 direction)
    {
        if (direction.sqrMagnitude > 0.01f) transform.up = direction.normalized;
    }

    bool IsOnScreen()
    {
        float h = cam.orthographicSize - 0.3f;
        float w = cam.orthographicSize * cam.aspect - 0.3f;
        Vector3 p = transform.position;
        return Mathf.Abs(p.x) < w && Mathf.Abs(p.y) < h;
    }

    // hitDirection is the bullet's travel direction; the enemy gets shoved along it.
    public void TakeDamage(int amount, Vector2 hitDirection)
    {
        if (dead) return;
        health -= amount;
        flashUntil = Time.time + 0.05f;
        // Big enemies barely budge.
        transform.position += (Vector3)(hitDirection.normalized * Knockback / type.Size);

        if (health > 0)
        {
            Sfx.Hit();
            Particle.Burst(transform.position, Palette.HitSpark, 3, 5f, 0.1f);
            return;
        }
        Die(false);
    }

    // Used by the bomb: kills without dropping power-ups or stacking dozens of sounds.
    public void Kill()
    {
        if (!dead) Die(true);
    }

    void Die(bool byBomb)
    {
        // Guard so two bullets landing in the same frame don't score twice.
        dead = true;
        GameManager.Instance.AddScore(type.Score);
        Particle.Burst(transform.position, type.Color, Mathf.RoundToInt(14 * type.Size), 9f, 0.2f);

        if (!byBomb)
        {
            Sfx.Explode();
            CameraShake.Shake(0.15f * type.Size);
            if (Random.value < type.DropChance) PowerUp.SpawnRandom(transform.position, transform.parent);
        }
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (dead) return;
        if (other.TryGetComponent(out PlayerController player))
        {
            dead = true;
            Particle.Burst(transform.position, type.Color, 8, 6f, 0.18f);
            player.TakeHit();
            Destroy(gameObject);
        }
    }
}
