using UnityEngine;

namespace Game.Player
{
    public class GroundedState : PlayerState
    {
        public GroundedState(PlayerContext context) : base(context)
        {
        }

        public override bool IsGrounded => true;

        public override void Enter()
        {
            Context.CanCutJump = false;
            Context.AirControlLockTimer = 0f;
            Context.Motor.GravityScale = Context.Config.gravityScale;
        }

        public override void FixedTick(float deltaTime)
        {
            if (Context.TryGrab())
                return;

            Context.CoyoteTimer = Context.Config.coyoteTime;

            var config = Context.Config;
            var input = Context.Input.Horizontal;
            var velocity = Context.Motor.Velocity;
            var rate = Mathf.Approximately(input, 0f) ? config.groundDeceleration : config.groundAcceleration;
            velocity.x = Mathf.MoveTowards(velocity.x, input * config.maxRunSpeed, rate * deltaTime);
            Context.Motor.Velocity = velocity;

            if (Context.Input.DownPressed && Context.Sensors.TryDropThrough())
            {
                Context.CoyoteTimer = 0f;
                Context.Motor.Velocity = new Vector2(velocity.x, -2f);
                Context.StateMachine.ChangeState(Context.Air);
                return;
            }

            if (Context.Input.HasBufferedJump)
            {
                Context.Jump(new Vector2(velocity.x, Context.JumpVelocity));
                return;
            }

            if (!Context.Sensors.IsGrounded())
                Context.StateMachine.ChangeState(Context.Air);
        }
    }
}
