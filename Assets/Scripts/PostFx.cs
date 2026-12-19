using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Bloom makes bright colors glow; vignette darkens the screen edges.
public static class PostFx
{
    static VolumeProfile profile;

    public static void Attach(Camera cam)
    {
        cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;

        if (!cam.TryGetComponent(out Volume volume)) volume = cam.gameObject.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 10f;

        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();

            // Anything brighter than the threshold blooms, so the dark background stays crisp.
            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(0.55f);
            bloom.intensity.Override(2.2f);
            bloom.scatter.Override(0.7f);

            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(0.35f);
            vignette.smoothness.Override(0.5f);
        }
        volume.sharedProfile = profile;
    }
}
