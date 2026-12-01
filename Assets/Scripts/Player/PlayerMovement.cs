using System.Diagnostics;
using System.Runtime.InteropServices;
using NUnit.Framework;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float speed = 0f;
    [SerializeField] float maxSpeed = 0f;
    [SerializeField] float drag = 0f;
    [SerializeField] float jumpStrength = 0f;
    [SerializeField] float jumpSpeed = 0f;
    [SerializeField] float jumpBuffer = 0f;
    [SerializeField] float fallSpeed = 0f;
    [SerializeField] float downGroundBoost = 0f;
    private float checkBuffer = 0f;
    [SerializeField] private ContactFilter2D groundFilter;
    [SerializeField] private ContactFilter2D wallFilter;
    bool isGrounded;
    bool isWalled;
    bool canAirJump = false;
    bool canDash = false;
    Vector2 moveInput;
    Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Jump()
    {
        //Air Jump
        if (!isGrounded && !isWalled && canAirJump && checkBuffer < 0)
        {
            canAirJump = false;
            rb.linearVelocityY = jumpStrength;
            rb.linearVelocityX *= jumpSpeed;
            rb.linearVelocityX *= math.sign(rb.linearVelocityX * moveInput.x);
        }

        //Ground Jump
        if (isGrounded) {
            canAirJump = true;
            canDash = true;
            rb.linearVelocityY = jumpStrength;
            if (moveInput.y < 0 && checkBuffer < 0) {
                //Speed boost if holding down key
                rb.linearVelocityX *= downGroundBoost;
            }
        } else if (checkBuffer < 0) {
            //Begin a buffer jump
            checkBuffer = jumpBuffer;
        }

        //Wall Jump
        if (!isGrounded && isWalled) {
            canAirJump = true;
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right, 1f, LayerMask.GetMask("Ground")); 
            if (hit.collider != null) {
                rb.linearVelocity = new Vector2(-jumpStrength/2, jumpStrength);
            }

            hit = Physics2D.Raycast(transform.position, Vector2.left, 1f, LayerMask.GetMask("Ground")); 
            if (hit.collider != null) {
                rb.linearVelocity = new Vector2(jumpStrength/2, jumpStrength);
            }
        }
    }

    private void Dash()
    {
        if (canDash || isGrounded || isWalled)
        {
            canDash = false;
            if (math.sign(rb.linearVelocityX) == math.sign(moveInput.x))
            {
                rb.linearVelocityX *= 1.5f;
                rb.linearVelocityX = math.sign(rb.linearVelocityX) * math.max(20f, math.abs(rb.linearVelocityX));
            } else {
                rb.linearVelocityX = moveInput.x * 10f;
                rb.linearVelocityX = math.sign(rb.linearVelocityX) * math.max(50f, math.abs(rb.linearVelocityX));
            }

            rb.linearVelocityY = moveInput.y * 20f;
        }
    }

    private void Move()
    {
        //Drag when turning around
        if (Mathf.Sign(moveInput.x) != Mathf.Sign(rb.linearVelocityX) || Mathf.Abs(moveInput.x) < 0.05f) {
            rb.linearVelocityX *= 1 - Time.deltaTime * drag / 10;
        }
        rb.AddForce(new Vector2(moveInput.x * speed * Time.deltaTime, 0));

        //Drag when exceeding maxSpeed
        if (math.abs(rb.linearVelocityX) > maxSpeed) {
            rb.linearVelocityX *= 1 - Time.deltaTime * drag;
        }

        //Fall faster when holding down
        if (moveInput.y < 0) {
            rb.gravityScale = 6 * fallSpeed;
        } else {
            rb.gravityScale = 6;
        }
    }

    void OnJump()
    {
        Jump();
    }

    void OnDash()
    {
        Dash(); 
    }

    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void FixedUpdate()
    {
        isGrounded = rb.IsTouching(groundFilter);
        isWalled = rb.IsTouching(wallFilter); 
    }

    void Update()
    {

        Move();
        if (checkBuffer > 0) { 
            Jump(); 
        }

        checkBuffer -= Time.deltaTime;
    }
}
