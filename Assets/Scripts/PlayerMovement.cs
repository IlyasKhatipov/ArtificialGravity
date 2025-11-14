using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody2D rb;
    public float speed = 50;
    public float jumpForce = 10f;
    public LayerMask groundLayer;      
    public Transform groundCheck;      
    public float groundCheckRadius = 0.1f;
    public UIHoldButton rightButton;
    public UIHoldButton leftButton;
    public UIHoldButton jumpButton;

    bool jumpButtonPrevPressed = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.D) | rightButton.isPressed)
        {
            goRight();
        }
        else if (Input.GetKey(KeyCode.A) | leftButton.isPressed)
        {
            goLeft();
        }

        bool isJumpPressedNow = Input.GetKeyDown(KeyCode.Space) || (jumpButton.isPressed && !jumpButtonPrevPressed);

        if (isJumpPressedNow)
        {
            jump();
        }

        jumpButtonPrevPressed = jumpButton.isPressed;
    }

    public void goRight() { transform.Translate(Vector2.right * (Time.deltaTime * speed), Space.Self); }
    public void goLeft() { transform.Translate(Vector2.left * (Time.deltaTime * speed), Space.Self); }
    public void jump() 
    {
        bool isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (isGrounded) 
        {
            rb.AddForce(transform.up * jumpForce, ForceMode2D.Impulse);
        }
         
    }
}
