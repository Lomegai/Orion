using UnityEngine;

namespace Game.Player
{
    public class ClimbTopState : ClimbState
    {
        public ClimbTopState(PlayerContext context) : base(context)
        {
        }

        public override bool IsOnClimbableTop => true;

        public override void FixedTick(float deltaTime)
        {
            if (Context.Input.HasBufferedJump)
            {
                var horizontal = Context.Input.Horizontal * Context.Config.maxRunSpeed;
                Context.ReleaseClimbable();
                Context.Jump(new Vector2(horizontal, Context.JumpVelocity));
                return;
            }

            if (Context.Input.Vertical < 0f)
            {
                Context.StateMachine.ChangeState(Context.VerticalClimb);
                return;
            }

            var rope = Context.CurrentClimbable;
            var bounds = Context.Motor.Bounds;

            Context.Motor.Velocity = new Vector2(
                AlignVelocity(rope.Center.x - bounds.center.x, deltaTime),
                AlignVelocity(rope.Top - bounds.min.y, deltaTime));
        }
    }
}
