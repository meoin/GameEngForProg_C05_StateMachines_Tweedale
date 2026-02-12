using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject MainMenuPanel;
    [SerializeField] private GameObject GameplayPanel;
    [SerializeField] private GameObject PausePanel;
    [SerializeField] private GameObject SettingsPanel;
    [SerializeField] private GameObject GameOverPanel;

    private bool _paused = false;

    public void PlayButton() 
    {
        ServiceHub.Instance.GameStateManager.SetState(GameState.Playing);
    }

    public void MenuButton() 
    {
        ServiceHub.Instance.GameStateManager.SetState(GameState.Menu);
    }

    public void SettingsButton() 
    {
        ServiceHub.Instance.GameStateManager.SetState(GameState.Settings);
    }

    public void LeaveSettings() 
    {
        ServiceHub.Instance.GameStateManager.SetState(ServiceHub.Instance.GameStateManager.PreviousState);
    }

    public void GameOver() 
    {
        if (ServiceHub.Instance.GameStateManager.CurrentState == GameState.Playing) 
        {
            ServiceHub.Instance.GameStateManager.SetState(GameState.GameOver);
        }
    }

    public void PauseGame()
    {
        DeactivateAllPanels();
        GameplayPanel.SetActive(true);
        PausePanel.SetActive(true);
    }

    public void PlayGame() 
    {
        DeactivateAllPanels();
        GameplayPanel.SetActive(true);
    }

    public void LoadMainMenu() 
    {
        DeactivateAllPanels();
        MainMenuPanel.SetActive(true);
    }

    public void LoadSettings()
    {
        DeactivateAllPanels();
        SettingsPanel.SetActive(true);
    }

    public void DisplayGameOver()
    {
        DeactivateAllPanels();
        GameplayPanel.SetActive(true);
        GameOverPanel.SetActive(true);
    }

    private void DeactivateAllPanels() 
    {
        MainMenuPanel.SetActive(false);
        PausePanel.SetActive(false);
        GameplayPanel.SetActive(false);
        SettingsPanel.SetActive(false);
        GameOverPanel.SetActive(false);
    }

    public void TogglePause()
    {
        GameState currentState = ServiceHub.Instance.GameStateManager.CurrentState;

        if (currentState == GameState.Playing)
        {
            ServiceHub.Instance.GameStateManager.SetState(GameState.Pause);
            
        }
        else if (currentState == GameState.Pause)
        {
            ServiceHub.Instance.GameStateManager.SetState(GameState.Playing);
        }
    }
}
