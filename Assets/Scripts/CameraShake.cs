using System.Collections;
using UnityEngine;

// Lives on the camera (which survives restarts). Handles screen shake and hit-stop.
public class CameraShake : MonoBehaviour
{
    const float MaxOffset = 0.6f;
    const float MaxAngle = 2.5f;
    const float DecayPerSecond = 1.6f;
    const float Frequency = 25f;

    static CameraShake instance;

    Vector3 basePosition;
    float trauma;
    float seed;

    public static void Attach(Camera cam)
    {
        if (!cam.TryGetComponent(out instance)) instance = cam.gameObject.AddComponent<CameraShake>();
        instance.basePosition = cam.transform.position;
        instance.trauma = 0f;
        instance.seed = Random.value * 100f;
        instance.StopAllCoroutines();
        Time.timeScale = 1f;
    }

    // amount is 0..1; small hits ~0.2, big ones ~0.6. Stacks up to 1.
    public static void Shake(float amount)
    {
        if (instance != null) instance.trauma = Mathf.Min(1f, instance.trauma + amount);
    }

    // Freezes the game for a split second so a hit feels heavy.
    public static void HitStop(float seconds)
    {
        if (instance != null) instance.StartCoroutine(instance.HitStopRoutine(seconds));
    }

    IEnumerator HitStopRoutine(float seconds)
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(seconds);
        Time.timeScale = GameManager.Instance != null && GameManager.Instance.IsChoosingPowerUp ? 0f : 1f;
    }

    void LateUpdate()
    {
        // Squaring trauma makes small shakes subtle and big ones dramatic.
        float shake = trauma * trauma;
        float t = Time.unscaledTime * Frequency;
        float x = (Mathf.PerlinNoise(seed, t) * 2f - 1f) * MaxOffset * shake;
        float y = (Mathf.PerlinNoise(seed + 1f, t) * 2f - 1f) * MaxOffset * shake;
        float angle = (Mathf.PerlinNoise(seed + 2f, t) * 2f - 1f) * MaxAngle * shake;

        transform.SetPositionAndRotation(basePosition + new Vector3(x, y, 0f), Quaternion.Euler(0f, 0f, angle));
        trauma = Mathf.Max(0f, trauma - DecayPerSecond * Time.unscaledDeltaTime);
    }
}
