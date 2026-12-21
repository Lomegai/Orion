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

        public float Horizontal => horizontalAction.ReadValue<float>();
        public float Vertical => verticalAction.ReadValue<float>();
        public bool JumpHeld => jumpAction.IsPressed();
        public bool HasBufferedJump => jumpBufferTimer > 0f;

        private void Awake()
        {
            horizontalAction = CreateAxis("Horizontal", "<Keyboard>/a", "<Keyboard>/d");
            verticalAction = CreateAxis("Vertical", "<Keyboard>/s", "<Keyboard>/w");
            jumpAction = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
        }

        private void OnEnable()
        {
            horizontalAction.Enable();
            verticalAction.Enable();
            jumpAction.Enable();
        }

        private void OnDisable()
        {
            horizontalAction.Disable();
            verticalAction.Disable();
            jumpAction.Disable();
            ConsumeJump();
        }

        private void OnDestroy()
        {
            horizontalAction.Dispose();
            verticalAction.Dispose();
            jumpAction.Dispose();
        }

        private void Update()
        {
            if (jumpAction.WasPressedThisFrame())
                jumpQueued = true;
        }

        public void Tick(float deltaTime, float bufferTime)
        {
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
