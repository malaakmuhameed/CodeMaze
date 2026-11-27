using UnityEngine;
using UnityEngine.InputSystem;

public class playerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (QuestionManager.BlocksPlayerMovement || GameFlowUI.BlocksGameplay || Keyboard.current == null)
        {
            movement = Vector2.zero;
            return;
        }

        var keyboard = Keyboard.current;
        movement.x = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1 : 0)
                   - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1 : 0);
        movement.y = (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1 : 0)
                   - (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1 : 0);

        movement = movement.normalized;
    }

    void FixedUpdate()
    {
        if (QuestionManager.BlocksPlayerMovement || GameFlowUI.BlocksGameplay) movement = Vector2.zero;
        rb.MovePosition(
            rb.position + movement * moveSpeed * Time.fixedDeltaTime
        );
    }
}
