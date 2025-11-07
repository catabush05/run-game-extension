using UnityEngine;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    [SerializeField] GameObject pauseFilter;
    [SerializeField] GameObject pauseButton;
    [SerializeField] GameObject resumeButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void PauseGame()
    {
        Time.timeScale = 0f;
        Time.fixedDeltaTime = 0f;
        pauseFilter.SetActive(true);
        pauseButton.SetActive(false);
        resumeButton.SetActive(true);
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
        pauseFilter.SetActive(false);
        pauseButton.SetActive(true);
        resumeButton.SetActive(false);
    }
}
