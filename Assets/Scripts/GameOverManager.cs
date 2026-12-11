
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    [Header("Canvas Panels")]
    public GameObject gameOverPanel;
    public GameObject winPanel;

    [Header("Texts")]
    public TMP_Text crashText;
    public TMP_Text ropeBreakText;
    public TMP_Text boxCounterText;

    [Header("Win Settings")]
    public int boxesToWin = 3;

    // Publicly readable by RopeUI
    public int BoxesOnPlatform { get; private set; } = 0;

    private bool gameEnded = false;

    void Start()
    {
        // Hide both panels at the start
        gameOverPanel.SetActive(false);
        winPanel.SetActive(false);

        crashText.gameObject.SetActive(false);
        ropeBreakText.gameObject.SetActive(false);

        UpdateBoxText();
    }

    // GAME OVER
    public void TriggerGameOver(bool crashed)
    {
        if (gameEnded)
            return;

        gameEnded = true;

        gameOverPanel.SetActive(true);

        crashText.gameObject.SetActive(crashed);
        ropeBreakText.gameObject.SetActive(!crashed);

        Time.timeScale = 0f;
    }

    // BOX COUNTER
    public void BoxEnteredPlatform()
    {
        if (gameEnded)
            return;

        BoxesOnPlatform++;

        UpdateBoxText();

        if (BoxesOnPlatform >= boxesToWin)
        {
            TriggerWin();
        }
    }

    public void BoxLeftPlatform()
    {
        if (gameEnded)
            return;

        BoxesOnPlatform = Mathf.Max(
            0, BoxesOnPlatform - 1
        );

        UpdateBoxText();
    }

    void UpdateBoxText()
    {
        if (boxCounterText != null)
        {
            boxCounterText.text =
                $"{BoxesOnPlatform}/{boxesToWin} lådor på mål";
        }
    }

    // WIN
    void TriggerWin()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        winPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    // BUTTONS
    public void Restart()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }
}
