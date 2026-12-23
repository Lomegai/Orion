using UnityEngine;

namespace Game.Player
{
    public abstract class ClimbState : PlayerState
    {
        protected const float EdgeEpsilon = 0.05f;

        protected ClimbState(PlayerContext context) : base(context)
        {
        }

        public override void Enter()
        {
            Context.Input.ConsumeJump();
            Context.Motor.GravityScale = 0f;
            Context.Motor.Velocity = Vector2.zero;
        }

        protected bool TryTransfer(Vector2 direction)
        {
            if (!Context.Sensors.TryFindCrossing(Context.CurrentClimbable, direction, out var next))
                return false;

            Context.SwitchClimbable(next);
            return true;
        }

        protected bool TryLeaveByJump()
        {
            if (!Context.Input.HasBufferedJump)
                return false;

            var config = Context.Config;
            var direction = Context.Input.Horizontal;

            if (Mathf.Approximately(direction, 0f))
            {
                Context.Input.ConsumeJump();
                Context.Detach(Context.Air, Vector2.up * config.dropHopSpeed);
                return true;
            }

            var velocity = new Vector2(Mathf.Sign(direction) * config.climbJumpVelocity.x, config.climbJumpVelocity.y);
            Context.ReleaseClimbable();
            Context.AirControlLockTimer = config.climbJumpControlLock;
            Context.Jump(velocity);
            return true;
        }

        protected float AlignVelocity(float offset, float deltaTime)
        {
            var limit = Context.Config.snapSpeed;
            return Mathf.Clamp(offset / deltaTime, -limit, limit);
        }

        protected float MoveWithinRange(float speed, float position, float min, float max, float deltaTime)
        {
            var bounded = Mathf.Clamp(speed, (min - position) / deltaTime, (max - position) / deltaTime);
            var limit = Context.Config.snapSpeed;
            return Mathf.Clamp(bounded, -limit, limit);
        }
    }
}
