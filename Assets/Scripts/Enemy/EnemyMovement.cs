using Unity.VisualScripting;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float roamRange;
    Rigidbody2D rb;
    Vector2 homePosition;
    Vector2 targetPosition;
    bool isChasing = false;
    float chaseRange = 12f;
    [SerializeField] GameObject player;
    Rigidbody2D playerRb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerRb = player.GetComponent<Rigidbody2D>();
        homePosition = rb.position;

        transform.parent.Find("Circle").transform.localScale = new Vector3(roamRange * 2f,roamRange * 2f,1);

        InvokeRepeating(nameof(Move),0f,2f);
    }

    void Move()
    {
        targetPosition = Random.onUnitCircle * roamRange + homePosition;
    }

    void ShouldChase()
    {
        isChasing = Vector3.Distance(player.transform.position, transform.position) < chaseRange;
    }
    
    void Update()
    {
        ShouldChase();

        if (isChasing) {
            Vector2 dir = (playerRb.position - rb.position).normalized;
            rb.position += dir * speed * Time.deltaTime;
        } else {
            Vector2 dir = (targetPosition - rb.position).normalized;
            rb.position += dir * speed * Time.deltaTime;
            if (Vector3.Distance(targetPosition, rb.position) < speed * Time.deltaTime * 2f) {rb.position = targetPosition;}
        }
    }
}
