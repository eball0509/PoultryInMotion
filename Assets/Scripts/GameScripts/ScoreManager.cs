using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public TextMeshProUGUI scoreText;
    private int score = 0;
    private int maxZReached = 0;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void TryIncreaseScore(int playerZ)
    {
        if (playerZ > maxZReached)
        {
            int gain = playerZ - maxZReached;
            score += gain;
            maxZReached = playerZ;
            UpdateUI();
        }
    }

    void UpdateUI()
    {
        scoreText.text = "Score: " + score.ToString();
    }

    // Added property to expose score to other scripts
    public int CurrentScore => score;
}
