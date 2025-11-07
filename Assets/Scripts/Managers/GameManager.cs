using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    [SerializeField] PlayerController playerController;
    [SerializeField] TMP_Text timeText;
    [SerializeField] GameObject gameOverText;
    [SerializeField] UnityEngine.UI.Button restartButton;
    [SerializeField] TMP_Text highScoreText;
    [SerializeField] UIDocument uiDocument;
    [SerializeField] float startTime = 5f;

    float timeLeft;
    bool gameOver = false;
    const float DEFAULT_FIXED_DELTA = 0.02f;
    public ScoreManager scoreManager;

    VisualElement blackBox;

    public bool GameOver => gameOver;

    void Start()
    {
        Time.timeScale = 1f;
        Time.fixedDeltaTime = DEFAULT_FIXED_DELTA;

        timeLeft = startTime;
        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(ReloadScene);
            restartButton.gameObject.SetActive(false);
        }
        blackBox = uiDocument.rootVisualElement.Q<VisualElement>("GameOverBox");
        blackBox.style.display = DisplayStyle.None;
    }

    void Update()
    {
        DecreaseTime();
    }

    public void IncreaseTime(float amount)
    {
        timeLeft += amount;
    }

    void DecreaseTime()
    {
        if (gameOver) return;

        timeLeft -= Time.deltaTime;
        timeText.text = timeLeft.ToString("F1");

        if (timeLeft <= 0f)
        {
            PlayerGameOver();
        }
    }

    void PlayerGameOver()
    {
        blackBox.style.display = DisplayStyle.Flex;
        scoreManager.highScoreUpdate();
        highScoreText.gameObject.SetActive(true);
        gameOver = true;
        playerController.enabled = false;
        gameOverText.SetActive(true);
        restartButton.gameObject.SetActive(true);
        Time.timeScale = .1f;
        Time.fixedDeltaTime = DEFAULT_FIXED_DELTA * Time.timeScale;
    }

    public void ReloadScene()
    {
        Time.timeScale = 1f;
        Time.fixedDeltaTime = DEFAULT_FIXED_DELTA;
        gameOver = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
