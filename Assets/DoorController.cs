using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public class DoorQuestion
{
    [TextArea(2, 4)] public string questionText;
    public string[] answers = new string[4];
    [Range(0, 3)] public int correctAnswerIndex;
}

public class DoorController : MonoBehaviour
{
    [SerializeField] private QuestionManager questionManager;
    [SerializeField] private DoorQuestion question = new DoorQuestion();

    private bool playerNearby;
    private InputAction interactAction;

    public DoorQuestion Question => question;

    private void Awake()
    {
        interactAction = new InputAction("Interact", InputActionType.Button, "<Keyboard>/e");
        interactAction.performed += OnInteract;
    }

    private void OnEnable() => interactAction?.Enable();
    private void OnDisable() => interactAction?.Disable();
    private void OnDestroy() => interactAction?.Dispose();

    private void OnInteract(InputAction.CallbackContext context)
    {
        if (playerNearby && questionManager != null && !questionManager.IsOpen && !GameFlowUI.BlocksGameplay)
            questionManager.Show(this);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerNearby = true;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerNearby = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerNearby = false;
    }

    public void OpenDoor()
    {
        gameObject.SetActive(false);
    }
}
