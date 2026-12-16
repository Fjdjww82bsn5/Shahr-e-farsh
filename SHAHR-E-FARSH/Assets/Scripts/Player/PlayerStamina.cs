using UnityEngine;

namespace ShahrEFarsh
{
    /// <summary>Stamina resource for sprinting. Regeneration is delayed briefly after exertion.</summary>
    public sealed class PlayerStamina : MonoBehaviour
    {
        [SerializeField, Min(1f)] float maximum = 100f;
        [SerializeField, Min(0f)] float sprintDrainPerSecond = 22f;
        [SerializeField, Min(0f)] float recoveryPerSecond = 17f;
        [SerializeField, Min(0f)] float recoveryDelay = 1.1f;
        float current;
        float recoveryTimer;
        public float Normalized => maximum <= 0f ? 0f : current / maximum;
        public float Current => current;
        public bool CanSprint => current > 1f;

        void Awake() { current = maximum; }
        void Update()
        {
            var motor = GetComponent<PlayerMotor>();
            if (motor != null && motor.IsActuallySprinting)
            {
                current = Mathf.Max(0f, current - sprintDrainPerSecond * Time.deltaTime);
                recoveryTimer = recoveryDelay;
            }
            else if (recoveryTimer > 0f) recoveryTimer -= Time.deltaTime;
            else current = Mathf.Min(maximum, current + recoveryPerSecond * Time.deltaTime);
        }
        public bool ConsumeSprintPermission() => current > 1f;
    }
}
