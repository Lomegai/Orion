using UnityEngine;

namespace Game.Player
{
    public class HorizontalClimbState : ClimbState
    {
        public HorizontalClimbState(PlayerContext context) : base(context)
        {
        }

        public override bool IsClimbingX => true;

        public override void FixedTick(float deltaTime)
        {
            if (TryLeaveByJump())
                return;

            var rope = Context.CurrentClimbable;
            var grip = Context.Sensors.GripPoint;
            var speed = Context.Input.Horizontal * Context.Config.horizontalClimbSpeed;

            Context.Motor.Velocity = new Vector2(
                MoveWithinRange(speed, grip.x, rope.Left, rope.Right, deltaTime),
                AlignVelocity(rope.Center.y - grip.y, deltaTime));
        }
    }
}
