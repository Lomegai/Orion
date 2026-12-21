using UnityEngine;

namespace Game.Player
{
    public class AirState : PlayerState
    {
        private const float LandingVelocityThreshold = 0.01f;

        public AirState(PlayerContext context) : base(context)
        {
        }

        public override void Enter()
        {
            Context.Motor.GravityScale = Context.Config.gravityScale;
        }

        public override void FixedTick(float deltaTime)
        {
            if (Context.TryGrab())
                return;

            if (Context.Input.HasBufferedJump && Context.CoyoteTimer > 0f)
            {
                Context.Jump(new Vector2(Context.Motor.Velocity.x, Context.JumpVelocity));
                return;
            }

            Context.CoyoteTimer = Mathf.Max(0f, Context.CoyoteTimer - deltaTime);

            if (Context.Motor.Velocity.y <= LandingVelocityThreshold && Context.Sensors.IsGrounded())
            {
                Context.StateMachine.ChangeState(Context.Grounded);
                return;
            }

            var velocity = Context.Motor.Velocity;
            ApplyHorizontalControl(ref velocity, deltaTime);
            ApplyJumpCut(ref velocity);
            ApplyGravity(velocity.y);
            velocity.y = Mathf.Max(velocity.y, -Context.Config.maxFallSpeed);
            Context.Motor.Velocity = velocity;
            ApplyCornerCorrection(velocity.y, deltaTime);
        }

        private void ApplyHorizontalControl(ref Vector2 velocity, float deltaTime)
        {
            if (Context.AirControlLockTimer > 0f)
                return;

            var config = Context.Config;
            var input = Context.Input.Horizontal;
            var rate = Mathf.Approximately(input, 0f) ? config.airDeceleration : config.airAcceleration;
            velocity.x = Mathf.MoveTowards(velocity.x, input * config.maxRunSpeed, rate * deltaTime);
        }

        private void ApplyJumpCut(ref Vector2 velocity)
        {
            if (!Context.CanCutJump || Context.Input.JumpHeld || velocity.y <= 0f)
                return;

            velocity.y *= Context.Config.jumpCutMultiplier;
            Context.CanCutJump = false;
        }

        private void ApplyGravity(float verticalVelocity)
        {
            var config = Context.Config;
            var scale = config.gravityScale;
            var atApex = Context.CanCutJump
                         && Context.Input.JumpHeld
                         && Mathf.Abs(verticalVelocity) < config.apexVelocityThreshold;

            if (atApex)
                scale *= config.apexGravityMultiplier;
            else if (verticalVelocity < 0f)
                scale *= config.fallGravityMultiplier;

            Context.Motor.GravityScale = scale;
        }

        private void ApplyCornerCorrection(float verticalVelocity, float deltaTime)
        {
            if (verticalVelocity <= 0f)
                return;

            if (Context.Sensors.TryGetCornerCorrection(verticalVelocity * deltaTime, Context.Input.Horizontal, out var offset))
                Context.Motor.Nudge(offset);
        }
    }
}
