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

            var vertical = Context.Input.Vertical;

            if (Mathf.Approximately(Context.Input.Horizontal, 0f) && !Mathf.Approximately(vertical, 0f)
                && TryTransfer(new Vector2(0f, vertical)))
                return;

            if (Context.Input.DownPressed)
            {
                if (!TryTransfer(Vector2.down))
                    Context.Detach(Context.Air, Vector2.down * Context.Config.dropHopSpeed);

                return;
            }

            var rope = Context.CurrentClimbable;
            var grip = Context.Sensors.GripPoint;
            var speed = Context.Input.Horizontal * Context.Config.horizontalClimbSpeed;

            Context.Motor.Velocity = new Vector2(
                MoveWithinRange(speed, grip.x, rope.Left, rope.Right, deltaTime),
                AlignVelocity(rope.Center.y - grip.y, deltaTime));
        }
    }
}
