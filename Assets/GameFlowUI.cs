using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFlowUI : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text gameOverMessageText;
    [SerializeField] private TMP_Text exitLockedText;
    [SerializeField] private int levelNumber = 1;
    [SerializeField] private string nextSceneName;

    public static bool BlocksGameplay { get; private set; }
    private ScoreManager scoreManager;
    private bool finished;
    private bool transitioning;
    private Coroutine exitMessageRoutine;

    private void Start()
    {
        BlocksGameplay = false;
        gameOverPanel.SetActive(false);
        levelCompletePanel.SetActive(false);
        winPanel.SetActive(false);
        if (exitLockedText != null) exitLockedText.transform.parent.gameObject.SetActive(false);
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
        AudioManager.Instance?.StopWalking();
        AudioManager.Instance?.PlayGameOver();
        scoreManager.LockScore();
        FindFirstObjectByType<QuestionManager>()?.Close();
        if (gameOverMessageText != null)
            gameOverMessageText.text = $"You lost Level {levelNumber}!";
        gameOverPanel.SetActive(true);
    }

    public void CompleteLevel()
    {
        if (finished) return;
        finished = true;
        BlocksGameplay = true;
        AudioManager.Instance?.StopWalking();
        AudioManager.Instance?.PlayLevelComplete();
        scoreManager.LockScore();
        if (string.IsNullOrEmpty(nextSceneName))
        {
            finalScoreText.text = $"Final Score: {scoreManager.Score}";
            winPanel.SetActive(true);
        }
        else levelCompletePanel.SetActive(true);
    }

    public void RestartLevel()
    {
        if (transitioning) return;
        AudioManager.Instance?.PlayButton();
        transitioning = true;
        scoreManager.RestartLevel();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void NextLevel()
    {
        if (transitioning || string.IsNullOrEmpty(nextSceneName)) return;
        AudioManager.Instance?.PlayButton();
        transitioning = true;
        SceneManager.LoadScene(nextSceneName);
    }

    public void PlayAgain()
    {
        if (transitioning) return;
        AudioManager.Instance?.PlayButton();
        transitioning = true;
        scoreManager.StartNewGame();
        SceneManager.LoadScene("Level1");
    }

    public void BackToHome()
    {
        if (transitioning) return;
        AudioManager.Instance?.PlayButton();
        transitioning = true;
        scoreManager.StartNewGame();
        BlocksGameplay = false;
        SceneManager.LoadScene("Home");
    }

    public void ShowLockedExit()
    {
        if (exitLockedText == null || finished) return;
        exitLockedText.text = "Answer every door question to exit.";
        exitLockedText.transform.parent.gameObject.SetActive(true);
        if (exitMessageRoutine != null) StopCoroutine(exitMessageRoutine);
        exitMessageRoutine = StartCoroutine(HideExitMessage());
    }

    private IEnumerator HideExitMessage()
    {
        yield return new WaitForSecondsRealtime(2.5f);
        exitLockedText.transform.parent.gameObject.SetActive(false);
        exitMessageRoutine = null;
    }
}
