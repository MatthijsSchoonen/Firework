using UnityEngine;
using UnityEngine.SceneManagement;
public class PauseUIManager : MonoBehaviour
{
    public static PauseUIManager Instance { get; private set; }
    [SerializeField] private GameObject pauseMenuUI;
    public void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    public void PauseGame()
    {
        GameManager.Instance.GameRunning = false;
        Time.timeScale = 0f;
        pauseMenuUI.SetActive(true);
    }

    public void ResumeGame()
    {
        GameManager.Instance.GameRunning = true;
        Time.timeScale = 1f;
        pauseMenuUI.SetActive(false);  
    }

    public void ResetGame()
    {
        GameManager.Instance.GameRunning = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToHomeScreen()
    {
        GameManager.Instance.GameRunning = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
