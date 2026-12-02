namespace States
{
    public class StateGamePlaying : GameState
    {
        public StateGamePlaying(GameController manager) : base(manager) {}

        public override void OnMyStateEntered()
        {
            GameManager.ui.playingStateUI();
        }
    }
}
