using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace ShahrEFarsh
{
    public sealed class InteractionScanner : MonoBehaviour
    {
        [SerializeField] Camera playerCamera;
        [SerializeField] float range = 3.2f;
        public Interactable Current { get; private set; }
        void Update()
        {
            Current = null;
            if (!playerCamera) return;
            if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out RaycastHit hit, range)) Current = hit.collider.GetComponentInParent<Interactable>();
            bool pressed=false;
#if ENABLE_INPUT_SYSTEM
            pressed = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
            pressed = Input.GetKeyDown(KeyCode.E);
#endif
            if (Current != null && pressed) Interact();
        }
        public void Configure(Camera cameraValue) => playerCamera = cameraValue;
        public void Interact() { if (Current) Current.Interact(gameObject); }
    }
}
