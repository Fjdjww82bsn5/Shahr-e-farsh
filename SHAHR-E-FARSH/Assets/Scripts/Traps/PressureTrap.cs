using UnityEngine;

namespace ShahrEFarsh
{
    public sealed class PressureTrap : MonoBehaviour
    {
        [SerializeField] float triggerRadius = 0.8f;
        [SerializeField] bool armed = true;
        void OnTriggerEnter(Collider other)
        {
            if (!armed || !other.GetComponent<PlayerMotor>()) return;
            armed = false;
            var gm = GameManager.Instance; if (gm) gm.Captures++;
            UIMessage.Show("تله فعال شد! مسیر فرار تغییر کرد.");
        }
        public void Disarm() => armed = false;
        public bool IsArmed => armed;
    }
}
