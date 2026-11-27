using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFlowUI : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private string nextSceneName;

    public static bool BlocksGameplay { get; private set; }
    private ScoreManager scoreManager;
    private bool finished;

    private void Start()
    {
        BlocksGameplay = false;
        gameOverPanel.SetActive(false);
        levelCompletePanel.SetActive(false);
        winPanel.SetActive(false);
        scoreManager = ScoreManager.Instance;
        if (scoreManager == null) return;
        scoreManager.BeginLevel();
        scoreManager.GameOver += ShowGameOver;
    }

    private void OnDestroy()
    {
        if (scoreManager != null) scoreManager.GameOver -= ShowGameOver;
    }

    private void ShowGameOver()
    {
        if (finished) return;
        finished = true;
        BlocksGameplay = true;
        FindFirstObjectByType<QuestionManager>()?.Close();
        gameOverPanel.SetActive(true);
    }

    public void CompleteLevel()
    {
        if (finished) return;
        finished = true;
        BlocksGameplay = true;
        if (string.IsNullOrEmpty(nextSceneName))
        {
            finalScoreText.text = $"Final score: {scoreManager.Score}";
            winPanel.SetActive(true);
        }
        else levelCompletePanel.SetActive(true);
    }

    public void RestartLevel()
    {
        scoreManager.RestartLevel();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void NextLevel()
    {
        if (!string.IsNullOrEmpty(nextSceneName)) SceneManager.LoadScene(nextSceneName);
    }

    public void PlayAgain()
    {
        scoreManager.StartNewGame();
        SceneManager.LoadScene("Level1");
    }
}
