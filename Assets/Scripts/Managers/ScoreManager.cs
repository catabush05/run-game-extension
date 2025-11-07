using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] GameManager gameManager;
    [SerializeField] TMP_Text scoreText;

    int score = 0;

    public TMP_Text highScoreText;

    public void IncreaseScore(int amount)
    {
        if (gameManager.GameOver) return;

        score += amount;
        scoreText.text = score.ToString();
    }

    public void highScoreUpdate()
    {
        if (PlayerPrefs.HasKey("HighScore"))
        {
            if (score > PlayerPrefs.GetInt("HighScore"))
            {
                PlayerPrefs.SetInt("HighScore", score);
            }
        }
        else
        {
            PlayerPrefs.SetInt("HighScore", score);
        }
        highScoreText.text = "High Score: " + PlayerPrefs.GetInt("HighScore").ToString();
    }
}
