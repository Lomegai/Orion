using UnityEngine;

namespace Game.Player
{
    public class PlayerAnimator : MonoBehaviour
    {
        private static readonly int IsGroundedId = Animator.StringToHash("isGrounded");
        private static readonly int IsClimbingXId = Animator.StringToHash("isClimbingX");
        private static readonly int IsClimbingYId = Animator.StringToHash("isClimbingY");
        private static readonly int IsOnClimableId = Animator.StringToHash("isOnClimable");
        private static readonly int SpeedXId = Animator.StringToHash("speedX");
        private static readonly int SpeedYId = Animator.StringToHash("speedY");
        private static readonly int JumpId = Animator.StringToHash("Jump");
        private static readonly int DetachId = Animator.StringToHash("Detach");

        [Header("Debug")]
        [SerializeField] private string currentState;
        [SerializeField] private bool isGrounded;
        [SerializeField] private bool isClimbingX;
        [SerializeField] private bool isClimbingY;
        [SerializeField] private bool isOnClimable;
        [SerializeField] private float speedX;
        [SerializeField] private float speedY;
        [SerializeField] private int jumpCount;
        [SerializeField] private int detachCount;

        [SerializeField] private PlayerController controller;
        [SerializeField] private Animator animator;

        private void OnEnable()
        {
            controller.Jumped += OnJumped;
            controller.Detached += OnDetached;
        }

        private void OnDisable()
        {
            controller.Jumped -= OnJumped;
            controller.Detached -= OnDetached;
        }

        private void LateUpdate()
        {
            var state = controller.State;

            if (state == null)
                return;

            var velocity = controller.Velocity;
            animator.SetBool(IsGroundedId, state.IsGrounded);
            animator.SetBool(IsClimbingXId, state.IsClimbingX);
            animator.SetBool(IsClimbingYId, state.IsClimbingY);
            animator.SetBool(IsOnClimableId, state.IsOnClimbableTop);
            animator.SetFloat(SpeedXId, Mathf.Abs(velocity.x));
            animator.SetFloat(SpeedYId, velocity.y);

            //для дебагов
            currentState = state.GetType().Name;
            isGrounded = state.IsGrounded;
            isClimbingX = state.IsClimbingX;
            isClimbingY = state.IsClimbingY;
            isOnClimable = state.IsOnClimbableTop;
            speedX = Mathf.Abs(velocity.x);
            speedY = velocity.y;

            UpdateFacing(state);
        }

        private void UpdateFacing(PlayerState state)
        {
            var input = controller.HorizontalInput;

            if (state.IsOnClimbableTop || Mathf.Approximately(input, 0f))
                return;

            transform.localRotation = Quaternion.Euler(0f, input > 0f ? 180f : 0f, 0f);
        }

        private void OnJumped()
        {
            animator.ResetTrigger(DetachId);
            animator.SetTrigger(JumpId);
        }

        private void OnDetached()
        {
            animator.ResetTrigger(JumpId);
            animator.SetTrigger(DetachId);
        }
    }
}
