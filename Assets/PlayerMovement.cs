using UnityEngine;
using UnityEngine.InputSystem; // lets us use Keyboard.current

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    Rigidbody2D rb;
    SpriteRenderer sr;
    Vector2 moveInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        var kb = Keyboard.current;
        moveInput = Vector2.zero;

        if (kb.wKey.isPressed || kb.upArrowKey.isPressed)    moveInput.y += 1;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed)  moveInput.y -= 1;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed)  moveInput.x -= 1;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveInput.x += 1;

        moveInput = moveInput.normalized;        // same speed diagonally
        if (moveInput.x != 0) sr.flipX = moveInput.x < 0; // face direction
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + moveInput * speed * Time.fixedDeltaTime);
    }
}
