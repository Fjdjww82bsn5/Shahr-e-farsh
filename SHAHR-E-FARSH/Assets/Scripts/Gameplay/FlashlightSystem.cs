using UnityEngine;

namespace ShahrEFarsh
{
    /// <summary>Offline flashlight with finite battery, pickup recharge and low-charge flicker.</summary>
    [DisallowMultipleComponent]
    public sealed class FlashlightSystem : MonoBehaviour
    {
        [Header("Battery")]
        [SerializeField, Min(1f)] float maxBattery = 240f;
        [SerializeField, Min(0f)] float drainPerSecond = 1f;
        [SerializeField, Range(0f, 1f)] float flickerThreshold = .12f;
        [Header("Beam")]
        [SerializeField] float range = 17f;
        [SerializeField, Range(10f, 100f)] float spotAngle = 52f;
        Light beam;
        float battery;
        bool isOn;
        public float Battery01 => maxBattery <= 0 ? 0 : battery / maxBattery;
        public bool IsOn => isOn;

        void Awake()
        {
            battery = maxBattery;
            var pivot = new GameObject("Soroush_Flashlight_Beam");
            pivot.transform.SetParent(transform, false);
            pivot.transform.localPosition = new Vector3(0f, .12f, .18f);
            pivot.transform.localRotation = Quaternion.identity;
            beam = pivot.AddComponent<Light>();
            beam.type = LightType.Spot;
            beam.range = range;
            beam.spotAngle = spotAngle;
            beam.intensity = 3.2f;
            beam.color = new Color(1f, .91f, .76f);
            beam.shadows = LightShadows.Soft;
            beam.enabled = false;
        }

        void LateUpdate()
        {
            var cameraTransform = Camera.main ? Camera.main.transform : null;
            if (cameraTransform && beam)
            {
                beam.transform.SetPositionAndRotation(cameraTransform.position + cameraTransform.forward * .18f - cameraTransform.up * .10f, cameraTransform.rotation);
            }
            if (Input.GetKeyDown(KeyCode.F)) Toggle();
            if (isOn)
            {
                battery = Mathf.Max(0f, battery - drainPerSecond * Time.deltaTime);
                if (battery <= 0f) { isOn = false; beam.enabled = false; }
                else
                {
                    bool flicker = Battery01 <= flickerThreshold && Random.value < (1f - Battery01 / flickerThreshold) * .10f;
                    beam.enabled = !flicker;
                }
            }
        }

        public void Toggle()
        {
            if (battery <= 0f && !isOn) return;
            isOn = !isOn;
            if (beam) beam.enabled = isOn;
        }

        public void Recharge(float amount)
        {
            battery = Mathf.Clamp(battery + Mathf.Max(0f, amount), 0f, maxBattery);
        }

        public void SetBattery(float normalized)
        {
            battery = Mathf.Clamp01(normalized) * maxBattery;
            if (battery <= 0f) { isOn = false; if (beam) beam.enabled = false; }
        }
    }

    /// <summary>Trigger pickup; only the protagonist can collect a battery cell.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class FlashlightBatteryPickup : MonoBehaviour
    {
        [SerializeField] float rechargeSeconds = 90f;
        bool collected;
        void Reset() { GetComponent<Collider>().isTrigger = true; }
        void OnTriggerEnter(Collider other)
        {
            if (collected) return;
            var flashlight = other.GetComponent<FlashlightSystem>();
            if (!flashlight) return;
            flashlight.Recharge(rechargeSeconds);
            collected = true;
            gameObject.SetActive(false);
        }
    }
}
