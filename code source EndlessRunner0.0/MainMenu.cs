using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Name of the game scene
    public string gameSceneName = "Game";

    // Start the game
    public void PlayGame()
    {
        SceneManager.LoadScene(1);
    }

    // Quit the game
    public void QuitGame()
    {
        Debug.Log("Game closed.");
        Application.Quit();
    }

    // Options panel
    public GameObject optionsPanel;

    // Open the options menu
    public void OpenOptions()
    {
        optionsPanel.SetActive(true);
    }

    // Close the options menu
    public void CloseOptions()
    {
        optionsPanel.SetActive(false);
    }
}