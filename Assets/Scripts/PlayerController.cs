using UnityEngine;
using UnityEngine.InputSystem;

// WASD/arrows to move, mouse to aim, left click or Space to shoot.
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 7f;
    public float fireInterval = 0.12f;
    public float bulletSpeed = 18f;
    public int maxHealth = 5;
    public float invulnerableTime = 1f;

    public int Health { get; private set; }
    public PowerUpKind? ActivePower { get; private set; }

    float nextFireTime;
    float invulnerableUntil;
    Camera cam;
    SpriteRenderer sprite;
    SpriteRenderer muzzleFlash;
    float muzzleFlashUntil;

    void Awake()
    {
        Health = maxHealth;
        cam = Camera.main;
        sprite = GetComponent<SpriteRenderer>();
        muzzleFlash = transform.Find("Muzzle flash").GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        var game = GameManager.Instance;
        var kb = Keyboard.current;
        if (game == null || game.IsGameOver || game.IsChoosingPowerUp || kb == null) return;

        Move(kb);
        Aim();

        var mouse = Mouse.current;
        bool firing = kb.spaceKey.isPressed || (mouse != null && mouse.leftButton.isPressed);
        if (firing && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireInterval * (ActivePower == PowerUpKind.Rapid ? 0.5f : 1f);
            Vector3 muzzle = transform.TransformPoint(new Vector3(0.21f, 0.88f, 0f));
            Bullet.Spawn(muzzle, transform.up, bulletSpeed, transform.parent);
            if (ActivePower == PowerUpKind.Spread)
            {
                Bullet.Spawn(muzzle, Quaternion.Euler(0f, 0f, 16f) * transform.up, bulletSpeed, transform.parent);
                Bullet.Spawn(muzzle, Quaternion.Euler(0f, 0f, -16f) * transform.up, bulletSpeed, transform.parent);
            }
            Particle.Burst(muzzle, Palette.Bullet, 2, 4f, 0.12f);
            muzzleFlashUntil = Time.time + 0.055f;
            CameraShake.Shake(0.045f);
            Sfx.Shoot();
        }
        muzzleFlash.enabled = Time.time < muzzleFlashUntil;

        // Blink while invulnerable after a hit.
        bool invulnerable = Time.time < invulnerableUntil;
        sprite.enabled = !invulnerable || Mathf.Repeat(Time.time * 10f, 1f) > 0.5f;
        foreach (var renderer in GetComponentsInChildren<SpriteRenderer>())
            if (renderer != muzzleFlash) renderer.enabled = sprite.enabled;
    }

    void Move(Keyboard kb)
    {
        Vector2 dir = Vector2.zero;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) dir.x -= 1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) dir.x += 1f;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) dir.y -= 1f;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) dir.y += 1f;

        Vector3 pos = transform.position + (Vector3)(dir.normalized * moveSpeed * Time.deltaTime);
        float h = cam.orthographicSize - 0.5f;
        float w = cam.orthographicSize * cam.aspect - 0.5f;
        pos.x = Mathf.Clamp(pos.x, -w, w);
        pos.y = Mathf.Clamp(pos.y, -h, h);
        transform.position = pos;
    }

    void Aim()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;
        Vector2 world = cam.ScreenToWorldPoint(mouse.position.ReadValue());
        Vector2 toMouse = world - (Vector2)transform.position;
        if (toMouse.sqrMagnitude > 0.01f) transform.up = toMouse.normalized;
    }

    public void TakeHit()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsChoosingPowerUp) return;
        if (Time.time < invulnerableUntil) return;
        Health--;
        invulnerableUntil = Time.time + invulnerableTime;
        if (ActivePower.HasValue)
        {
            ActivePower = null;
            if (Health > 0) GameManager.Instance.ShowMessage("WEAPON POWER LOST", Palette.Enemy);
        }

        if (Health > 0)
        {
            Sfx.Hurt();
            CameraShake.Shake(0.5f);
            CameraShake.HitStop(0.08f);
            Particle.Burst(transform.position, sprite.color, 10, 7f, 0.18f);
        }
        else
        {
            Sfx.Explode();
            Sfx.Hurt();
            CameraShake.Shake(1f);
            CameraShake.HitStop(0.15f);
            Particle.Burst(transform.position, sprite.color, 35, 12f, 0.25f);
            GameManager.Instance.GameOver();
            gameObject.SetActive(false);
        }
    }

    public void Apply(PowerUpKind kind)
    {
        switch (kind)
        {
            case PowerUpKind.Spread:
            case PowerUpKind.Rapid:
                EquipWeapon(kind);
                break;
            case PowerUpKind.Heal:
                Health = Mathf.Min(maxHealth, Health + 1);
                break;
            case PowerUpKind.Bomb:
                // Kill() skips per-enemy sounds and drops, so one bomb = one big boom.
                foreach (var enemy in Enemy.All.ToArray()) enemy.Kill();
                foreach (var bullet in EnemyBullet.All.ToArray())
                    if (bullet != null) Destroy(bullet.gameObject);
                Sfx.Explode();
                CameraShake.Shake(0.6f);
                CameraShake.HitStop(0.1f);
                Particle.Burst(transform.position, Palette.PowerBomb, 40, 18f, 0.25f);
                break;
        }
    }

    public void EquipWeapon(PowerUpKind kind)
    {
        if (kind != PowerUpKind.Spread && kind != PowerUpKind.Rapid) return;
        ActivePower = kind;
    }
}
