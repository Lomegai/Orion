using System;
using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(PlayerInputReader), typeof(PlayerMotor), typeof(PlayerSensors))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private PlayerMovementConfig config;

        private PlayerContext context;

        public event Action Jumped;
        public event Action Detached;

        public PlayerState State => context.StateMachine.Current;
        public Vector2 Velocity => context.Motor.Velocity;
        public float HorizontalInput => context.Input.Horizontal;

        private void Awake()
        {
            var input = GetComponent<PlayerInputReader>();
            var motor = GetComponent<PlayerMotor>();
            var sensors = GetComponent<PlayerSensors>();

            sensors.Initialize(motor, config);
            context = new PlayerContext(config, input, motor, sensors);
            context.Jumped += () => Jumped?.Invoke();
            context.Detached += () => Detached?.Invoke();
        }

        private void Start()
        {
            context.StateMachine.ChangeState(context.Air);
        }

        private void FixedUpdate()
        {
            var deltaTime = Time.fixedDeltaTime;
            context.Input.Tick(deltaTime, config.jumpBufferTime);
            context.Tick(deltaTime);
            context.StateMachine.FixedTick(deltaTime);
        }
    }
}
