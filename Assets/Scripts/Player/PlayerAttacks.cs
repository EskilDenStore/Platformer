using UnityEngine;

public class PlayerAttacks : MonoBehaviour
{
    Collider2D body;
    void Start()
    {
        body = GetComponent<BoxCollider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (body.IsTouchingLayers(LayerMask.GetMask("Enemy"))) 
        {
            FindAnyObjectByType<LevelManager>().RestartScene();
        }
    }
}
