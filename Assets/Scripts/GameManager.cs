using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game")]
    [SerializeField] private int startingLives = 3;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject pausePanel;

    public bool IsGameOver { get; private set; }
    public bool IsPaused { get; private set; }
    public int Lives { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Lives = startingLives;
        Time.timeScale = 1f;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        UpdateLivesUI();
    }

    private void Update()
    {
        if (IsGameOver) return;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsPaused) Resume();
            else Pause();
        }
    }

    public void LoseLife()
    {
        if (IsGameOver) return;
        Lives = Mathf.Max(0, Lives - 1);
        UpdateLivesUI();

        if (Lives <= 0)
        {
            IsGameOver = true;
            Time.timeScale = 0f;
            if (gameOverPanel != null) gameOverPanel.SetActive(true);
            if (pausePanel != null) pausePanel.SetActive(false);
        }
    }

    private void UpdateLivesUI()
    {
        if (livesText != null) livesText.text = "Жизни: " + Lives;
    }

    public void Pause()
    {
        if (IsGameOver) return;
        IsPaused = true;
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void Resume()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Quit()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }
}
