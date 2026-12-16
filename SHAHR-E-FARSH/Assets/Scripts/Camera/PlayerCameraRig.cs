using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace ShahrEFarsh
{
    public sealed class PlayerCameraRig : MonoBehaviour
    {
        [SerializeField] Transform target;
        [SerializeField] Camera viewCamera;
        [SerializeField] float sensitivity = 0.12f, thirdPersonDistance = 3.2f, pitchMin = -65f, pitchMax = 75f;
        CameraMode mode = CameraMode.FirstPerson;
        float yaw, pitch;
        public CameraMode Mode => mode;
        void Start() { if (!Application.isMobilePlatform) Cursor.lockState = CursorLockMode.Locked; }
        void LateUpdate()
        {
            if (!target || !viewCamera) return;
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;
            if (!Application.isMobilePlatform && Cursor.lockState == CursorLockMode.Locked)
            {
#if ENABLE_INPUT_SYSTEM
                if (Mouse.current != null) { Vector2 delta=Mouse.current.delta.ReadValue(); yaw += delta.x*.08f; pitch=Mathf.Clamp(pitch-delta.y*.08f,pitchMin,pitchMax); }
#elif ENABLE_LEGACY_INPUT_MANAGER
                yaw += Input.GetAxis("Mouse X") * 2.2f; pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * 2.2f, pitchMin, pitchMax);
#endif
            }
#if ENABLE_INPUT_SYSTEM
            if (Application.isMobilePlatform && Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            {
                Vector2 touchPos=Touchscreen.current.primaryTouch.position.ReadValue();
                if(touchPos.x>Screen.width*.42f) { Vector2 delta=Touchscreen.current.primaryTouch.delta.ReadValue(); yaw+=delta.x*.12f; pitch=Mathf.Clamp(pitch-delta.y*.12f,pitchMin,pitchMax); }
            }
#endif
            target.rotation = Quaternion.Euler(0, yaw, 0);
            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
            if (mode == CameraMode.FirstPerson)
            {
                viewCamera.transform.position = target.position + Vector3.up * 1.58f;
                viewCamera.transform.rotation = rotation;
            }
            else
            {
                Vector3 pivot = target.position + Vector3.up * 1.45f;
                Vector3 desired = pivot - rotation * Vector3.forward * thirdPersonDistance;
                if (Physics.Linecast(pivot, desired, out RaycastHit hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) desired = hit.point + hit.normal * 0.15f;
                viewCamera.transform.SetPositionAndRotation(desired, rotation);
            }
        }
        public void Look(Vector2 delta) { yaw += delta.x * sensitivity; pitch = Mathf.Clamp(pitch - delta.y * sensitivity, pitchMin, pitchMax); }
        public void SetMode(CameraMode value) => mode = value;
        public void SetSensitivity(float value) => sensitivity = Mathf.Clamp(value, 0.02f, 0.5f);
        public void SetTarget(Transform value) { target = value; yaw = value.eulerAngles.y; }
        public void Configure(Transform value, Camera cameraValue) { target = value; viewCamera = cameraValue; yaw = value.eulerAngles.y; }
    }
}
