using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathScreenUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject deathScreenPanel;
    public TextMeshProUGUI finalScoreText;

    void Start()
    {
        if (deathScreenPanel != null)
        {
            deathScreenPanel.SetActive(false);
        }
    }

    // Call this to show the death screen and display the final score
    public void Show(int finalScore)
    {
        if (deathScreenPanel != null)
            deathScreenPanel.SetActive(true);

        if (finalScoreText != null)
            finalScoreText.text = "You Scored: " + finalScore;

        Time.timeScale = 0f; // Pause the game
    }

    public void OnTryAgain()
    {
        Time.timeScale = 1f; // Resume time
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnMainMenu()
    {
        Time.timeScale = 1f; // Resume time
        SceneManager.LoadScene("MainMenu");
    }
}
