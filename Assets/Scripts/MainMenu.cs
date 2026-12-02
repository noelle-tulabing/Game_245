using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayButton()
    {
        SceneManager.LoadScene("VintageLiving");
    }

    public void QuitButton()
    {
        Application.Quit();
    }
}
