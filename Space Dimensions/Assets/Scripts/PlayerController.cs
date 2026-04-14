using UnityEditor.Rendering.LookDev;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f; // Movement speed
    public float jumpForce = 100f; // Jump strength
    public float xInput = 0f;
    private Rigidbody2D rb;
    public Vector2 tempMove = Vector2.zero;
    public bool isGrounded;
    public float groundDetectDistance = 1f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // Get the Rigidbody2D component
    }

    void Update()
    {

        if (Physics2D.Raycast(transform.position, Vector2.down, groundDetectDistance))
            isGrounded = true;

        else
            isGrounded = false;

        Vector2 tempMove = rb.linearVelocity;

        tempMove.x = xInput;

        rb.linearVelocity = (tempMove.x * speed * transform.right) + (tempMove.y * transform.up);

        if (rb.linearVelocityX < 0)
            GetComponent<SpriteRenderer>().flipX = true;

        if (rb.linearVelocityX > 0)
            GetComponent<SpriteRenderer>().flipX = false;
    }

    public void Walk(InputAction.CallbackContext Context)
    {
        xInput = Context.ReadValue<Vector2>().x;
    }

    public void Jump()
    {
        // Apply upward force (or set y velocity directly)
        if(isGrounded)
            rb.AddForce(Vector2.up * jumpForce);

    }
}
