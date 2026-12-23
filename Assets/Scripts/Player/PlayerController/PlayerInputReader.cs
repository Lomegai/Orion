using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player
{
    public class PlayerInputReader : MonoBehaviour
    {
        private InputAction horizontalAction;
        private InputAction verticalAction;
        private InputAction jumpAction;
        private bool jumpQueued;
        private float jumpBufferTimer;
        private InputAction downAction;
        private bool downQueued;

        public bool DownPressed { get; private set; }
        public float Horizontal => horizontalAction.ReadValue<float>();
        public float Vertical => verticalAction.ReadValue<float>();
        public bool JumpHeld => jumpAction.IsPressed();
        public bool HasBufferedJump => jumpBufferTimer > 0f;

        private void Awake()
        {
            horizontalAction = CreateAxis("Horizontal", "<Keyboard>/a", "<Keyboard>/d");
            verticalAction = CreateAxis("Vertical", "<Keyboard>/s", "<Keyboard>/w");
            jumpAction = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
            downAction = new InputAction("Down", InputActionType.Button, "<Keyboard>/s");
        }

        private void OnEnable()
        {
            horizontalAction.Enable();
            verticalAction.Enable();
            jumpAction.Enable();
            downAction.Enable();
        }

        private void OnDisable()
        {
            horizontalAction.Disable();
            verticalAction.Disable();
            jumpAction.Disable();
            ConsumeJump();
            downAction.Disable();
        }

        private void OnDestroy()
        {
            horizontalAction.Dispose();
            verticalAction.Dispose();
            jumpAction.Dispose();
            downAction.Disable();
        }

        private void Update()
        {
            if (jumpAction.WasPressedThisFrame())
                jumpQueued = true;
            if (downAction.WasPressedThisFrame())
                downQueued = true;
        }

        public void Tick(float deltaTime, float bufferTime)
        {
            DownPressed = downQueued;
            downQueued = false;

            if (jumpQueued)
            {
                jumpQueued = false;
                jumpBufferTimer = bufferTime;
                return;
            }

            jumpBufferTimer = Mathf.Max(0f, jumpBufferTimer - deltaTime);
        }

        public void ConsumeJump()
        {
            jumpQueued = false;
            jumpBufferTimer = 0f;
        }

        private static InputAction CreateAxis(string name, string negative, string positive)
        {
            var action = new InputAction(name, InputActionType.Value);
            action.AddCompositeBinding("1DAxis")
                .With("Negative", negative)
                .With("Positive", positive);
            return action;
        }
    }
}
