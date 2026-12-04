using TMPro;
using UnityEngine;

public class ScoreDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text coinText;
    private ScoreManager scoreManager;

    private void Start()
    {
        scoreManager = ScoreManager.Instance;
        if (scoreManager == null) return;
        scoreManager.ScoreChanged += UpdateScore;
        scoreManager.CoinsChanged += UpdateCoins;
        UpdateScore(scoreManager.Score);
        UpdateCoins(scoreManager.CoinsCollected);
    }

    private void OnDestroy()
    {
        if (scoreManager != null) scoreManager.ScoreChanged -= UpdateScore;
        if (scoreManager != null) scoreManager.CoinsChanged -= UpdateCoins;
    }

    private void UpdateScore(int score) => scoreText.text = $"SCORE  {score}";
    private void UpdateCoins(int coins)
    {
        if (coinText != null) coinText.text = $"COINS  {coins}";
    }
}
