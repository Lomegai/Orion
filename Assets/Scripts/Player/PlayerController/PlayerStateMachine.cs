namespace Game.Player
{
    public class PlayerStateMachine
    {
        public PlayerState Current { get; private set; }

        public void ChangeState(PlayerState next)
        {
            Current = next;
            Current.Enter();
        }

        public void FixedTick(float deltaTime)
        {
            Current.FixedTick(deltaTime);
        }
    }
}
