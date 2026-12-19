using UnityEngine;

public enum PowerUpKind
{
    Spread, // three bullets per shot until the next health loss
    Rapid,  // much faster fire rate until the next health loss
    Heal,   // +1 health
    Bomb,   // destroys every enemy and enemy bullet on screen
}

// A glowing box dropped by enemies. Touch it to collect; it blinks, then vanishes.
public class PowerUp : MonoBehaviour
{
    const float Lifetime = 9f;
    const float BlinkFrom = 2.5f;
    const float Size = 0.75f;

    PowerUpKind kind;
    float age;
    bool collected;
    SpriteRenderer sprite;

    public static Color ColorOf(PowerUpKind kind) => kind switch
    {
        PowerUpKind.Spread => Palette.PowerSpread,
        PowerUpKind.Rapid => Palette.PowerRapid,
        PowerUpKind.Heal => Palette.PowerHeal,
        _ => Palette.PowerBomb,
    };

    public static string NameOf(PowerUpKind kind) => kind switch
    {
        PowerUpKind.Spread => "SPREAD SHOT",
        PowerUpKind.Rapid => "RAPID FIRE",
        PowerUpKind.Heal => "+1 HEALTH",
        _ => "BOMB!",
    };

    // Weapon powers are common; heals are less so, and bombs are rare.
    static PowerUpKind RandomKind()
    {
        float r = Random.value;
        if (r < 0.35f) return PowerUpKind.Spread;
        if (r < 0.70f) return PowerUpKind.Rapid;
        if (r < 0.90f) return PowerUpKind.Heal;
        return PowerUpKind.Bomb;
    }

    public static void SpawnRandom(Vector2 position, Transform parent)
    {
        var kind = RandomKind();
        var go = SpriteFactory.Create("PowerUp", SpriteFactory.Box, ColorOf(kind), Size, parent, SortOrder.Player - 1);
        go.transform.position = position;
        SpriteFactory.AddTrigger(go);
        var p = go.AddComponent<PowerUp>();
        p.kind = kind;
        p.sprite = go.GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        age += Time.deltaTime;
        if (age >= Lifetime)
        {
            Destroy(gameObject);
            return;
        }

        // Gentle pulse so it reads as "pick me up", and a blink when about to expire.
        float pulse = 1f + Mathf.Sin(age * 6f) * 0.12f;
        transform.localScale = Vector3.one * Size * pulse;
        bool expiring = age > Lifetime - BlinkFrom;
        sprite.enabled = !expiring || Mathf.Repeat(age * 8f, 1f) > 0.4f;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.TryGetComponent(out PlayerController player)) return;
        collected = true;

        Color color = ColorOf(kind);
        if (kind == PowerUpKind.Spread || kind == PowerUpKind.Rapid)
            GameManager.Instance.OfferWeaponPower(kind);
        else
            player.Apply(kind);
        Sfx.PowerUp();
        Particle.Burst(transform.position, color, 12, 7f, 0.15f);
        if (kind == PowerUpKind.Heal || kind == PowerUpKind.Bomb)
            GameManager.Instance.ShowMessage(NameOf(kind), color);
        Destroy(gameObject);
    }
}
