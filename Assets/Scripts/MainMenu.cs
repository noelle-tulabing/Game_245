using System;
using UnityEngine;
using UnityEngine.SceneManagement;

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
            UnityEditor.EditorApplication.isPlaying = false;
            Application.Quit();
        }
    }
}
