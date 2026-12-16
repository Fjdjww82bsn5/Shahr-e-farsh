using UnityEngine;

namespace ShahrEFarsh
{
    public sealed class PlayerStealth : MonoBehaviour
    {
        public bool IsHidden { get; private set; }
        public HidingSpot ActiveSpot { get; private set; }
        public void Enter(HidingSpot spot)
        {
            if (!spot || IsHidden) return;
            ActiveSpot = spot; IsHidden = true;
            transform.position = spot.HidePosition.position;
            var motor = GetComponent<PlayerMotor>(); if (motor) motor.enabled = false;
            var controller = GetComponent<CharacterController>(); if (controller) controller.enabled = false;
            var renderers = GetComponentsInChildren<Renderer>(); foreach (var r in renderers) r.enabled = false;
            var rig = FindObjectOfType<PlayerCameraRig>(); if (rig) rig.SetMode(CameraMode.FirstPerson);
            UIMessage.Show("پنهان شدی؛ تا دور شدن خطر صبر کن.");
        }
        public void Exit()
        {
            if (!IsHidden) return;
            transform.position = ActiveSpot.ExitPosition.position;
            var controller = GetComponent<CharacterController>(); if (controller) controller.enabled = true;
            var motor = GetComponent<PlayerMotor>(); if (motor) motor.enabled = true;
            var renderers = GetComponentsInChildren<Renderer>(); foreach (var r in renderers) r.enabled = true;
            IsHidden = false; ActiveSpot = null;
            UIMessage.Show("از مخفیگاه خارج شدی.");
        }
    }
}
