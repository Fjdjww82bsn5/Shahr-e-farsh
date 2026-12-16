using System;
using UnityEngine;

namespace ShahrEFarsh
{
    /// <summary>Local sound stimulus bus used by threats and decoy devices.</summary>
    public static class NoiseEventBus
    {
        public static event Action<Vector3, float, GameObject> NoiseEmitted;
        public static void Emit(Vector3 position, float radius, GameObject source)
        {
            if (radius > 0f) NoiseEmitted?.Invoke(position, radius, source);
        }
    }

    public sealed class NoiseDecoySystem : MonoBehaviour
    {
        [SerializeField] int charges = 2;
        [SerializeField] float throwDistance = 5f;
        [SerializeField] float noiseRadius = 17f;
        [SerializeField] float pulseInterval = .8f;
        public int Charges => charges;
        float pulseTimer;

        public bool Deploy()
        {
            if (charges <= 0 || (GameManager.Instance && GameManager.Instance.State != GameState.Playing)) return false;
            Vector3 point = transform.position + transform.forward * throwDistance;
            if (Physics.Raycast(transform.position + Vector3.up, transform.forward, out RaycastHit hit, throwDistance))
                point = hit.point + hit.normal * .12f;
            var decoy = new GameObject("Soroush_Noise_Decoy");
            decoy.transform.position = point;
            var visual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            visual.name = "Decoy_Visual"; visual.transform.SetParent(decoy.transform, false);
            visual.transform.localScale = Vector3.one * .16f;
            var col = visual.GetComponent<Collider>(); if (col) Destroy(col);
            var renderer = visual.GetComponent<Renderer>();
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if (shader) { renderer.material = new Material(shader); renderer.material.color = new Color(.72f,.55f,.24f); }
            var pulse = decoy.AddComponent<NoiseDecoyPulse>(); pulse.Configure(noiseRadius, pulseInterval, 8f);
            charges--; UIMessage.Show("طعمه صوتی فعال شد."); return true;
        }
    }

    public sealed class NoiseDecoyPulse : MonoBehaviour
    {
        float radius, interval, lifetime, timer;
        public void Configure(float r, float i, float life) { radius=r; interval=i; lifetime=life; timer=0f; }
        void Update()
        {
            lifetime -= Time.deltaTime; timer -= Time.deltaTime;
            if (timer <= 0f) { NoiseEventBus.Emit(transform.position, radius, gameObject); timer = interval; }
            if (lifetime <= 0f) Destroy(gameObject);
        }
    }
}
