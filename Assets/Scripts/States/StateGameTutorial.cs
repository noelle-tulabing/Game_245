using UnityEngine;
using UnityEngine.SceneManagement;

namespace States
{
    public class StateGameTutorial : GameState
    {
        public StateGameTutorial(GameController manager) : base(manager) {}

        public override void OnMyStateEntered()
        {
            var scene = SceneManager.GetSceneByName("VintageLiving");
            if (!scene.isLoaded)
            {
                Debug.LogError("VintageLiving is not loaded; the tutorial needs it as the base scene.");
                return;
            }
            GameManager.ui.tutorialUI();
        }

        public override void OnMyStateExit()
        {
            
        }
        
    }
}
