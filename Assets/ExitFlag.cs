using UnityEngine;

public class ExitFlag : MonoBehaviour
{
    private bool reached;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (reached || !other.CompareTag("Player") || GameFlowUI.BlocksGameplay || QuestionManager.BlocksPlayerMovement) return;
        reached = true;
        FindFirstObjectByType<GameFlowUI>()?.CompleteLevel();
    }
}
