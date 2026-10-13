using Unity.VisualScripting;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float roamRange;
    Rigidbody2D rb;
    Vector2 homePosition;
    Vector2 targetPosition;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        homePosition = rb.position;
        InvokeRepeating(nameof(Move),0f,2f);
    }

    void Move()
    {
        targetPosition = Random.onUnitCircle * roamRange + homePosition;
    }
    
    void Update()
    {
       Vector2 dir = (targetPosition - rb.position).normalized;
       rb.position += dir * speed * Time.deltaTime;
    }
}
