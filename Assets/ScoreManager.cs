using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }
    [SerializeField, Min(1)] private int initialScore = 20;
    [SerializeField, Min(0)] private int coinPoints = 1;
    [SerializeField, Min(0)] private int correctAnswerPoints = 10;
    [SerializeField, Min(1)] private int incorrectAnswerPenalty = 5;

    public int Score { get; private set; }
    public int CoinsCollected { get; private set; }
    public int LevelStartScore { get; private set; }
    public int LevelStartCoins { get; private set; }
    public bool ScoreLocked { get; private set; }
    public event Action<int> ScoreChanged;
    public event Action<int> CoinsChanged;
    public event Action GameOver;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Score = Mathf.Max(1, initialScore);
    }

    public void BeginLevel()
    {
        ScoreLocked = false;
        LevelStartScore = Score;
        LevelStartCoins = CoinsCollected;
    }
    public void LockScore() => ScoreLocked = true;
    public void CollectCoin()
    {
        if (ScoreLocked || Score <= 0) return;
        CoinsCollected++;
        CoinsChanged?.Invoke(CoinsCollected);
        ChangeScore(coinPoints);
    }
    public void AnswerCorrectly() => ChangeScore(correctAnswerPoints);
    public void AnswerIncorrectly() => ChangeScore(-incorrectAnswerPenalty);

    public void RestartLevel()
    {
        Score = LevelStartScore;
        CoinsCollected = LevelStartCoins;
        ScoreLocked = false;
        ScoreChanged?.Invoke(Score);
        CoinsChanged?.Invoke(CoinsCollected);
    }

    public void StartNewGame()
    {
        Score = Mathf.Max(1, initialScore);
        CoinsCollected = 0;
        LevelStartScore = Score;
        LevelStartCoins = 0;
        ScoreLocked = false;
        ScoreChanged?.Invoke(Score);
        CoinsChanged?.Invoke(CoinsCollected);
    }

    private void ChangeScore(int amount)
    {
        if (ScoreLocked || Score <= 0) return;
        Score = Mathf.Max(0, Score + amount);
        ScoreChanged?.Invoke(Score);
        if (Score == 0) GameOver?.Invoke();
    }
}
