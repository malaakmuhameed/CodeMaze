using UnityEngine;
using UnityEngine.InputSystem;

public class playerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 movement;
    private Vector2 lastPhysicsPosition;
    private Facing lastFacing = Facing.Down;
    private int currentAnimation;

    private enum Facing { Down, Up, LeftDown, RightDown, LeftUp, RightUp }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        lastPhysicsPosition = rb.position;
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (QuestionManager.BlocksPlayerMovement || GameFlowUI.BlocksGameplay || Keyboard.current == null)
        {
            movement = Vector2.zero;
            AudioManager.Instance?.StopWalking();
            UpdateAnimation();
            return;
        }

        var keyboard = Keyboard.current;
        movement.x = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1 : 0)
                   - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1 : 0);
        movement.y = (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1 : 0)
                   - (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1 : 0);

        movement = movement.normalized;
        if (movement.sqrMagnitude < 0.001f) AudioManager.Instance?.StopWalking();
        UpdateAnimation();
    }

    private void UpdateAnimation()
    {
        if (animator == null) return;

        bool walking = movement.sqrMagnitude > 0.001f;
        if (walking)
        {
            if (movement.x == 0f)
                lastFacing = movement.y > 0f ? Facing.Up : Facing.Down;
            else if (movement.x < 0f)
                lastFacing = movement.y > 0f ? Facing.LeftUp : Facing.LeftDown;
            else
                lastFacing = movement.y > 0f ? Facing.RightUp : Facing.RightDown;
        }

        int next = Animator.StringToHash((walking ? "Walk" : "Idle") + lastFacing);
        if (next == currentAnimation) return;
        animator.CrossFadeInFixedTime(next, 0.04f);
        currentAnimation = next;
    }

    void FixedUpdate()
    {
        if (QuestionManager.BlocksPlayerMovement || GameFlowUI.BlocksGameplay) movement = Vector2.zero;
        // Observe the previous physics step: input alone does not mean the player moved.
        bool actuallyMoving = movement.sqrMagnitude > 0.001f
            && (rb.position - lastPhysicsPosition).sqrMagnitude > 0.000001f;
        AudioManager.Instance?.SetWalking(actuallyMoving);
        lastPhysicsPosition = rb.position;
        rb.MovePosition(
            rb.position + movement * moveSpeed * Time.fixedDeltaTime
        );
    }

    private void OnDisable() => AudioManager.Instance?.StopWalking();
}
