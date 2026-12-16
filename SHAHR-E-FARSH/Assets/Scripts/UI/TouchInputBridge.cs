using UnityEngine;

namespace ShahrEFarsh
{
    public sealed class TouchInputBridge : MonoBehaviour
    {
        [SerializeField] PlayerMotor motor;
        [SerializeField] PlayerCameraRig cameraRig;
        public void Move(Vector2 normalized) { if (motor) motor.SetMove(normalized); }
        public void Look(Vector2 delta) { if (cameraRig) cameraRig.Look(delta); }
        public void Run(bool value) { if (motor) motor.SetRun(value); }
        public void Crouch(bool value) { if (motor) motor.SetCrouch(value); }
        public void Jump() { if (motor) motor.Jump(); }
        public void SwitchCamera() { if (cameraRig) cameraRig.SetMode(cameraRig.Mode == CameraMode.FirstPerson ? CameraMode.ThirdPerson : CameraMode.FirstPerson); }
    }
}
