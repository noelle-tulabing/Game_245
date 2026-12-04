using States;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [SerializeField] private CameraController cameraController;
    [SerializeField] private Raycast controls;
    [SerializeField] public AudioManager audioManager;
    [SerializeField] public UI ui;
    
    // STATES
    private static GameState currentState;
    public StateGameMainMenu stateGameMainMenu;
    public StateGameTutorial stateGameTutorial;
    public StateGamePlaying stateGamePlaying;
    public StateGamePaused stateGamePaused;

    private void Awake()
    {
        stateGameMainMenu = new StateGameMainMenu(this);
        stateGameTutorial = new StateGameTutorial(this);
        stateGamePlaying = new StateGamePlaying(this);
        stateGamePaused = new StateGamePaused(this);
    }

    public void OnEnable()
    {
        MainMenu.OnPlayButtonPressed += StartGame;
    }

    public void OnDisable()
    {
        MainMenu.OnPlayButtonPressed -= StartGame;
    }
    private void Start()
    {
        //NewGameState(stateGameMainMenu);
        NewGameState(stateGamePlaying);
    }

    private void Update()
    {
        if (currentState != null)
        {
            currentState.StateUpdate();
        }
    }

    public void NewGameState(GameState newState)
    {
        if (currentState != null)
        {
            currentState.OnMyStateExit();
        }
        currentState = newState;
        currentState.OnMyStateEntered();
    }
    
    public static GameState GetCurrentState()
    {
        return currentState;
    }

    private void StartGame()
    {
        Debug.Log("Starting Game");
        NewGameState(stateGameTutorial);
        Debug.Log("Game Started");
    }
}
