namespace Game.Player
{
    public abstract class PlayerState
    {
        protected PlayerState(PlayerContext context)
        {
            Context = context;
        }

        protected PlayerContext Context { get; }

        public virtual bool IsGrounded => false;
        public virtual bool IsClimbingX => false;
        public virtual bool IsClimbingY => false;
        public virtual bool IsOnClimbableTop => false;

        public virtual void Enter()
        {
        }

        public abstract void FixedTick(float deltaTime);
    }
}
