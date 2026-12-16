using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace ShahrEFarsh
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        [SerializeField] float walkSpeed = 2.4f, runSpeed = 4.8f, crouchSpeed = 1.25f, gravity = -20f, jumpHeight = 1.1f;
        CharacterController controller;
        Vector3 verticalVelocity;
        Vector2 moveInput;
        bool running, crouching, jumpQueued;
        public bool IsCrouching => crouching;
        public bool IsMoving => moveInput.sqrMagnitude > .05f;
        public bool IsActuallySprinting => running && IsMoving && !crouching && (!GetComponent<PlayerStamina>() || GetComponent<PlayerStamina>().CanSprint);
        public float NoiseRadius => !IsMoving ? 0f : crouching ? 1.5f : IsActuallySprinting ? 12f : 6f;
        void Awake() { controller = GetComponent<CharacterController>(); }
        void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;
            Vector2 keyboard = Vector2.zero; bool keyboardRun=false, crouchPressed=false, jumpPressed=false;
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null)
            {
                keyboard = new Vector2((Keyboard.current.dKey.isPressed?1:0)-(Keyboard.current.aKey.isPressed?1:0), (Keyboard.current.wKey.isPressed?1:0)-(Keyboard.current.sKey.isPressed?1:0));
                keyboardRun = Keyboard.current.leftShiftKey.isPressed;
                crouchPressed = Keyboard.current.leftCtrlKey.wasPressedThisFrame;
                jumpPressed = Keyboard.current.spaceKey.wasPressedThisFrame;
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            keyboard = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            keyboardRun = Input.GetKey(KeyCode.LeftShift); crouchPressed = Input.GetKeyDown(KeyCode.LeftControl); jumpPressed = Input.GetKeyDown(KeyCode.Space);
#endif
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame) GetComponent<TrapPlacementSystem>()?.PlaceTrap();
#endif
            if (keyboard.sqrMagnitude > .01f) moveInput = Vector2.ClampMagnitude(keyboard, 1f);
            else if (!Application.isMobilePlatform) moveInput = Vector2.zero;
            if (!Application.isMobilePlatform) running = keyboardRun;
            if (crouchPressed) SetCrouch(!crouching);
            if (jumpPressed) Jump();
            var stamina = GetComponent<PlayerStamina>();
            bool sprintAllowed = !stamina || stamina.ConsumeSprintPermission();
            float speed = crouching ? crouchSpeed : running && sprintAllowed ? runSpeed : walkSpeed;
            Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
            controller.Move(move * speed * Time.deltaTime);
            if (controller.isGrounded && verticalVelocity.y < 0) verticalVelocity.y = -2f;
            if (jumpQueued && controller.isGrounded && !crouching) verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            if (controller.isGrounded || !jumpQueued) jumpQueued = false;
            verticalVelocity.y += gravity * Time.deltaTime;
            controller.Move(verticalVelocity * Time.deltaTime);
        }
        public void SetMove(Vector2 value) => moveInput = Vector2.ClampMagnitude(value, 1f);
        public void SetRun(bool value) => running = value;
        public void SetCrouch(bool value) { crouching = value; if(controller) { controller.height = value ? 1.15f : 1.8f; controller.center = new Vector3(0, controller.height/2f, 0); } }
        public void Jump() => jumpQueued = true;
    }
}
