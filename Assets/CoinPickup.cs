using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    private bool collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player") || GameFlowUI.BlocksGameplay) return;
        collected = true;
        ScoreManager.Instance?.CollectCoin();
        AudioManager.Instance?.PlayCoin();
        gameObject.SetActive(false);
    }
}
