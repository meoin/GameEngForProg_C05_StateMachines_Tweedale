using System.Runtime.CompilerServices;
using UnityEngine;

public enum GameState 
{
    None,
    Init,
    Menu,
    Pause,
    Settings,
    Playing,
    GameOver
}

public class GameStateManager : MonoBehaviour
{
    public GameState CurrentState { get; private set; }
    public GameState PreviousState { get; private set; }

    [Header("Debug (read only)")]
    [SerializeField] private string currentActiveState;
    [SerializeField] private string previousActiveState;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetState(GameState.Init);
    }

    public void SetState(GameState state) 
    {
        if (CurrentState == state) return;

        PreviousState = CurrentState;
        CurrentState = state;

        currentActiveState = CurrentState.ToString();
        previousActiveState = PreviousState.ToString();

        OnGameStateChanged(PreviousState, CurrentState);
    }

    private void OnGameStateChanged(GameState previousState, GameState newState) 
    {
        switch (newState) 
        {
            case GameState.None:

                Time.timeScale = 0;

                Debug.Log("GameState changed to None. This should never happen!");
                break;

            case GameState.Init:

                Time.timeScale = 0;

                Debug.Log("GameState changed to Init");

                // do init stuff
                SetState(GameState.Menu);

                break;

            case GameState.Menu:
                Debug.Log("GameState changed to Menu");

                // do menu stuff

                ServiceHub.Instance.UIManager.LoadMainMenu();

                Time.timeScale = 0;

                break;

            case GameState.Playing:
                Debug.Log("GameState changed to Playing");

                // do playing stuff

                ServiceHub.Instance.UIManager.PlayGame();

                Time.timeScale = 1;

                break;

            case GameState.Pause:
                Debug.Log("GameState changed to Pause");

                // do pausing stuff

                ServiceHub.Instance.UIManager.PauseGame();

                Time.timeScale = 0;

                break;

            case GameState.Settings:
                Debug.Log("GameState changed to Settings");

                // do settings stuff

                ServiceHub.Instance.UIManager.LoadSettings();

                Time.timeScale = 0;

                break;

            case GameState.GameOver:
                Debug.Log("GameState changed to Settings");

                // do pausing stuff

                ServiceHub.Instance.UIManager.DisplayGameOver();

                Time.timeScale = 0;

                break;

            default:
                break;

        }
    }
}
