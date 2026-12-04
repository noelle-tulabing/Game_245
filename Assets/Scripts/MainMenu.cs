using System;
using UnityEngine;

namespace States
{
    public class MainMenu : MonoBehaviour
    {
        public static event Action OnPlayButtonPressed;

        public void PlayButton()
        {
            Debug.Log("Play Button pressed");
            OnPlayButtonPressed?.Invoke();
        }

        public void QuitButton()
        {
            Debug.Log("Quit Button pressed");
            #if UNITY_EDITOR
                        UnityEditor.EditorApplication.isPlaying = false;   // stops Play mode in the editor
            #else
                        Application.Quit();                                // quits the built game
            #endif
        }
    }
}