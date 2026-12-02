using UnityEngine;
using UnityEngine.SceneManagement;
namespace States

{
    public class StateGameMainMenu : GameState
    {
        public StateGameMainMenu(GameController manager) : base(manager) {}

        public override void OnMyStateEntered()
        {
            Debug.Log("ENTER MainMenu\n" + System.Environment.StackTrace);
            if (!SceneManager.GetSceneByName("MainMenu").isLoaded)
            {
                SceneManager.LoadScene("MainMenu", LoadSceneMode.Additive);
            }
        }

        public override void OnMyStateExit()
        {
            Debug.Log("EXIT MainMenu\n" + System.Environment.StackTrace);
            var scene = SceneManager.GetSceneByName("MainMenu");
            if (scene.isLoaded)
            {
                SceneManager.UnloadSceneAsync(scene);
            }
        }
    }
}
