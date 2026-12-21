using UnityEngine;

namespace Game.Player
{
    [CreateAssetMenu(menuName = "Game/Player Movement Config", fileName = "PlayerMovementConfig")]
    public class PlayerMovementConfig : ScriptableObject
    {
        [Header("Run")]
        public float maxRunSpeed = 8f;
        public float groundAcceleration = 90f;
        public float groundDeceleration = 110f;
        public float airAcceleration = 65f;
        public float airDeceleration = 45f;

        [Header("Jump")]
        public float jumpHeight = 3f;
        public float gravityScale = 3.5f;
        public float fallGravityMultiplier = 1.6f;
        [Range(0f, 1f)] public float jumpCutMultiplier = 0.45f;
        public float apexVelocityThreshold = 1.5f;
        [Range(0f, 1f)] public float apexGravityMultiplier = 0.55f;
        public float maxFallSpeed = 18f;
        public float coyoteTime = 0.1f;
        public float jumpBufferTime = 0.12f;
        public float cornerCorrectionDistance = 0.25f;

        [Header("Climbing")]
        public float climbUpSpeed = 4f;
        public float slideDownSpeed = 7f;
        public float horizontalClimbSpeed = 4.5f;
        public float snapSpeed = 12f;
        public float gripHeight = 0.3f;
        public float grabTolerance = 0.5f;
        public float bottomEdgeHoldTime = 0.4f;
        public float regrabDelay = 0.25f;

        [Header("Leaving Climbable")]
        public Vector2 climbJumpVelocity = new Vector2(8f, 12f);
        public float climbJumpControlLock = 0.12f;
        public float dropHopSpeed = 5f;

        [Header("Detection")]
        public LayerMask solidLayers;
        public LayerMask climbableLayers;
        public float groundCheckDistance = 0.08f;
    }
}
