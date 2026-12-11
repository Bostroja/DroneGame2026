
using UnityEngine;
using UnityEngine.SceneManagement;

public class Buttons : MonoBehaviour
{
    // Start game
    public void LoadGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }

    // Return to main menu
    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    // Quit game
    public void QuitGame()
    {
        Debug.Log("Game is quitting!");
        Application.Quit();
    }
}
