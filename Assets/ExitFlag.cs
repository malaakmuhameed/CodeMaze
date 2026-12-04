using UnityEngine;

public class ExitFlag : MonoBehaviour
{
    [SerializeField] private bool requireAllDoors;
    private bool reached;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (reached || !other.CompareTag("Player") || GameFlowUI.BlocksGameplay || QuestionManager.BlocksPlayerMovement) return;
        if (requireAllDoors && FindObjectsByType<DoorController>(FindObjectsSortMode.None).Length > 0)
        {
            FindFirstObjectByType<GameFlowUI>()?.ShowLockedExit();
            return;
        }
        reached = true;
        FindFirstObjectByType<GameFlowUI>()?.CompleteLevel();
    }
}
