using UnityEngine;

// Retro sound effects synthesized in code, so no audio files are needed.
public static class Sfx
{
    const int SampleRate = 44100;

    static AudioSource source;
    static AudioClip shoot, hit, explode, hurt, powerUp, enemyShoot;

    public static void Attach(Camera cam)
    {
        if (!cam.TryGetComponent(out source)) source = cam.gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;

        if (shoot == null) shoot = Synth("Shoot", 0.08f, 900f, 300f, 0.1f, true);
        if (hit == null) hit = Synth("Hit", 0.05f, 400f, 200f, 0.6f, true);
        if (explode == null) explode = Synth("Explode", 0.35f, 150f, 40f, 0.8f, true);
        if (hurt == null) hurt = Synth("Hurt", 0.3f, 320f, 80f, 0.2f, true);
        if (powerUp == null) powerUp = Synth("PowerUp", 0.25f, 400f, 1400f, 0f, false);
        if (enemyShoot == null) enemyShoot = Synth("EnemyShoot", 0.12f, 500f, 150f, 0.25f, true);
    }

    public static void Shoot() => Play(shoot, 0.12f);
    public static void Hit() => Play(hit, 0.35f);
    public static void Explode() => Play(explode, 0.5f);
    public static void Hurt() => Play(hurt, 0.6f);
    public static void PowerUp() => Play(powerUp, 0.5f);
    public static void EnemyShoot() => Play(enemyShoot, 0.25f);

    static void Play(AudioClip clip, float volume)
    {
        if (source != null && clip != null) source.PlayOneShot(clip, volume);
    }

    // A pitch sweep from startHz to endHz, blended with noise, fading out.
    static AudioClip Synth(string name, float duration, float startHz, float endHz, float noise, bool square)
    {
        int count = Mathf.CeilToInt(SampleRate * duration);
        var data = new float[count];
        float phase = 0f;
        int attackSamples = Mathf.CeilToInt(SampleRate * 0.002f);

        for (int i = 0; i < count; i++)
        {
            float t = i / (float)count;
            phase += Mathf.Lerp(startHz, endHz, t) / SampleRate;
            float tone = square
                ? (Mathf.Repeat(phase, 1f) < 0.5f ? 1f : -1f)
                : Mathf.Sin(phase * 2f * Mathf.PI);
            float sample = Mathf.Lerp(tone, Random.Range(-1f, 1f), noise);

            // Tiny fade-in avoids a click; squared fade-out sounds punchy.
            float envelope = Mathf.Min(1f, i / (float)attackSamples) * (1f - t) * (1f - t);
            data[i] = sample * envelope * 0.5f;
        }

        var clip = AudioClip.Create(name, count, 1, SampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
