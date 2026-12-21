using UnityEngine;

namespace Game.Player
{
    public class VerticalClimbState : ClimbState
    {
        private float bottomEdgeTimer;

        public VerticalClimbState(PlayerContext context) : base(context)
        {
        }

        public override bool IsClimbingY => true;

        public override void Enter()
        {
            base.Enter();
            bottomEdgeTimer = 0f;
        }

        public override void FixedTick(float deltaTime)
        {
            if (TryLeaveByJump())
                return;

            var config = Context.Config;
            var rope = Context.CurrentClimbable;
            var grip = Context.Sensors.GripPoint;
            var input = Context.Input.Vertical;

            if (input > 0f && grip.y >= rope.Top - EdgeEpsilon && rope.AllowStandingOnTop
                && Context.Sensors.CanStandAt(rope.Center.x, rope.Top))
            {
                Context.StateMachine.ChangeState(Context.ClimbTop);
                return;
            }

            if (input < 0f && Context.Sensors.IsGrounded())
            {
                Context.Detach(Context.Grounded, Vector2.zero);
                return;
            }

            if (input < 0f && grip.y <= rope.Bottom + EdgeEpsilon)
            {
                bottomEdgeTimer += deltaTime;

                if (bottomEdgeTimer >= config.bottomEdgeHoldTime)
                {
                    Context.Detach(Context.Air, Vector2.down * config.slideDownSpeed);
                    return;
                }
            }
            else
            {
                bottomEdgeTimer = 0f;
            }

            var speed = 0f;

            if (input > 0f)
                speed = config.climbUpSpeed;
            else if (input < 0f)
                speed = -config.slideDownSpeed;

            Context.Motor.Velocity = new Vector2(
                AlignVelocity(rope.Center.x - Context.Motor.Bounds.center.x, deltaTime),
                MoveWithinRange(speed, grip.y, rope.Bottom, rope.Top, deltaTime));
        }
    }
}
