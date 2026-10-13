using System.Diagnostics;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float speed = 0f;
    [SerializeField] float maxSpeed = 0f;
    [SerializeField] float drag = 0f;
    [SerializeField] float jumpStrength = 0f;
    [SerializeField] float jumpBuffer = 0f;
    private float checkBuffer = 0f;
    [SerializeField] private ContactFilter2D groundFilter;
    bool isGrounded;
    Vector2 moveInput;
    Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Jump()
    {
        if (isGrounded) {
            rb.linearVelocityY = jumpStrength;
        } else if (checkBuffer < 0)
        {
            checkBuffer = jumpBuffer;
        }
    }

    private void Move()
    {
        if (Mathf.Sign(moveInput.x) != Mathf.Sign(rb.linearVelocityX) || Mathf.Abs(moveInput.x) < 0.05f)
        {
            rb.linearVelocityX *= 1 - Time.deltaTime * drag;
        }
        rb.AddForce(new Vector2(moveInput.x * speed * Time.deltaTime,0));
        rb.linearVelocityX = Mathf.Clamp(rb.linearVelocityX, -maxSpeed, maxSpeed);
    }

    void OnJump()
    {
        Jump();
    }

    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void FixedUpdate()
    {
        isGrounded = rb.IsTouching(groundFilter); 
    }

    void Update()
    {
        Move();
        if (checkBuffer > 0)
        {
            Jump();
        }
        checkBuffer -= Time.deltaTime;
    }
}
