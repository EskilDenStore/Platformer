using UnityEditor.Callbacks;
using UnityEngine;

public class PlayerJumping : MonoBehaviour
{
    [SerializeField] float jumpStrength = 0f;

    Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void OnJump()
    {
        rb.linearVelocityY = jumpStrength;
    }
}
