using UnityEngine;

namespace ShahrEFarsh
{
    /// <summary>Procedural, offline ambient bed. No external audio files or network dependency.</summary>
    [RequireComponent(typeof(AudioSource))]
    public sealed class ShahrAmbientAudio : MonoBehaviour
    {
        AudioSource source;
        AudioClip clip;
        float phase;

        public void Configure(string sceneName)
        {
            source = GetComponent<AudioSource>();
            source.loop = true;
            source.spatialBlend = 0f;
            source.volume = .12f;
            source.playOnAwake = false;
            int sampleRate = 22050;
            int length = sampleRate * 8;
            clip = AudioClip.Create("Ambient_" + sceneName, length, 1, sampleRate, false);
            var data = new float[length];
            float baseHz = sceneName == "CarpetStore" || sceneName == "Warehouse" ? 47f : 34f;
            uint seed = (uint)(sceneName.GetHashCode() ^ 0x4A31);
            for (int i = 0; i < length; i++)
            {
                seed = 1664525u * seed + 1013904223u;
                float noise = ((seed >> 8) / 16777215f - .5f) * .035f;
                float t = i / (float)sampleRate;
                float hum = Mathf.Sin(2f * Mathf.PI * baseHz * t) * .035f;
                float overtone = Mathf.Sin(2f * Mathf.PI * (baseHz * 1.51f) * t) * .012f;
                float pulse = sceneName == "Underground" || sceneName == "HiddenPrison"
                    ? Mathf.Sin(2f * Mathf.PI * .17f * t) * .018f : 0f;
                data[i] = Mathf.Clamp(hum + overtone + noise + pulse, -.12f, .12f);
            }
            clip.SetData(data, 0);
            source.clip = clip;
            source.Play();
        }

        void OnDestroy()
        {
            if (clip) Destroy(clip);
        }
    }

    /// <summary>Subtle, bounded practical-light flicker for underground spaces.</summary>
    [RequireComponent(typeof(Light))]
    public sealed class ShahrLightFlicker : MonoBehaviour
    {
        Light lamp;
        float baseIntensity;
        float seed;
        void Awake()
        {
            lamp = GetComponent<Light>();
            baseIntensity = lamp.intensity;
            seed = Random.value * 100f;
        }
        void Update()
        {
            float slow = Mathf.PerlinNoise(seed, Time.time * 1.7f);
            float rareDip = Mathf.PerlinNoise(seed + 19.2f, Time.time * .42f) > .91f ? .28f : 1f;
            lamp.intensity = baseIntensity * Mathf.Lerp(.88f, 1.06f, slow) * rareDip;
        }
    }
}
