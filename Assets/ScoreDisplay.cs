using TMPro;
using UnityEngine;

public class ScoreDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    private ScoreManager scoreManager;

    private void Start()
    {
        scoreManager = ScoreManager.Instance;
        if (scoreManager == null) return;
        scoreManager.ScoreChanged += UpdateScore;
        UpdateScore(scoreManager.Score);
    }

    private void OnDestroy()
    {
        if (scoreManager != null) scoreManager.ScoreChanged -= UpdateScore;
    }

    private void UpdateScore(int score) => scoreText.text = $"Score: {score}";
}
