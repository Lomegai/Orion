using System;
using Game.Climbing;
using UnityEngine;

namespace Game.Player
{
    public class PlayerContext
    {
        private Climbable lockedClimbable;
        private float regrabTimer;

        public PlayerContext(PlayerMovementConfig config, PlayerInputReader input, PlayerMotor motor, PlayerSensors sensors)
        {
            Config = config;
            Input = input;
            Motor = motor;
            Sensors = sensors;
            StateMachine = new PlayerStateMachine();
            Grounded = new GroundedState(this);
            Air = new AirState(this);
            VerticalClimb = new VerticalClimbState(this);
            HorizontalClimb = new HorizontalClimbState(this);
            ClimbTop = new ClimbTopState(this);
        }

        public event Action Jumped;
        public event Action Detached;

        public PlayerMovementConfig Config { get; }
        public PlayerInputReader Input { get; }
        public PlayerMotor Motor { get; }
        public PlayerSensors Sensors { get; }
        public PlayerStateMachine StateMachine { get; }

        public GroundedState Grounded { get; }
        public AirState Air { get; }
        public VerticalClimbState VerticalClimb { get; }
        public HorizontalClimbState HorizontalClimb { get; }
        public ClimbTopState ClimbTop { get; }

        public Climbable CurrentClimbable { get; private set; }
        public float CoyoteTimer { get; set; }
        public float AirControlLockTimer { get; set; }
        public bool CanCutJump { get; set; }

        public float JumpVelocity =>
            Mathf.Sqrt(2f * Mathf.Abs(Physics2D.gravity.y) * Config.gravityScale * Config.jumpHeight);

        public void Tick(float deltaTime)
        {
            regrabTimer = Mathf.Max(0f, regrabTimer - deltaTime);
            AirControlLockTimer = Mathf.Max(0f, AirControlLockTimer - deltaTime);
        }

        public bool TryGrab()
        {
            if (Input.Vertical > 0f)
            {
                var bounds = Motor.Bounds;

                foreach (var hit in Physics2D.OverlapBoxAll(bounds.center, bounds.size, 0f))
                    Debug.Log($"{hit.name} | layer: {LayerMask.LayerToName(hit.gameObject.layer)} | climbable: {hit.TryGetComponent(out Game.Climbing.Climbable _)} | grip: {Sensors.GripPoint.y} | rope: {hit.bounds.min.y}..{hit.bounds.max.y} | mask: {(Config.climbableLayers.value & (1 << hit.gameObject.layer)) != 0}");
            }

            if (Input.Vertical <= 0f)
                return false;

            var ignored = regrabTimer > 0f ? lockedClimbable : null;

            if (!Sensors.TryFindClimbable(ignored, out var climbable))
                return false;

            CurrentClimbable = climbable;
            CoyoteTimer = 0f;
            AirControlLockTimer = 0f;
            CanCutJump = false;
            StateMachine.ChangeState(climbable.IsVertical ? VerticalClimb : (PlayerState)HorizontalClimb);
            return true;
        }

        public void SwitchClimbable(Climbable next)
        {
            CurrentClimbable = next;
            StateMachine.ChangeState(next.IsVertical ? VerticalClimb : (PlayerState)HorizontalClimb);
        }

        public void Jump(Vector2 velocity)
        {
            Input.ConsumeJump();
            CoyoteTimer = 0f;
            CanCutJump = true;
            Motor.Velocity = velocity;
            Jumped?.Invoke();
            StateMachine.ChangeState(Air);
        }

        public void ReleaseClimbable()
        {
            lockedClimbable = CurrentClimbable;
            regrabTimer = Config.regrabDelay;
            CurrentClimbable = null;
        }

        public void Detach(PlayerState next, Vector2 velocity)
        {
            ReleaseClimbable();
            CoyoteTimer = 0f;
            CanCutJump = false;
            Motor.Velocity = velocity;
            Detached?.Invoke();
            StateMachine.ChangeState(next);
        }
    }
}
