using System.Runtime.CompilerServices;
using UnityEngine;

public enum GameState 
{
    None,
    Init,
    Menu,
    Pause,
    Playing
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
                Debug.Log("GameState changed to None. This should never happen!");
                break;

            case GameState.Init:

                Debug.Log("GameState changed to Init");

                // do init stuff
                SetState(GameState.Menu);

                break;

            case GameState.Menu:
                Debug.Log("GameState changed to Menu");

                // do menu stuff

                break;

            default:
                break;

        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.M)) SetState(GameState.Menu);
        if (Input.GetKeyDown(KeyCode.P)) SetState(GameState.Pause);
    }
}
