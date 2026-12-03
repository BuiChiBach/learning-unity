using UnityEngine;

public class HunterController : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float chaseSpeed = 3f;
    [SerializeField] private float detectionRange = 6f;
    [SerializeField] private int damage = 1;
    private Rigidbody rb;
    private Vector3 homePosition;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        homePosition = transform.position;
    }
    void FixedUpdate()
    {
        if (player == null) return;
        float distance = Vector3.Distance(transform.position, player.position);
        Vector3 target = (distance < detectionRange) ? player.position : homePosition;
        target.y = rb.position.y;
        Vector3 nextPosition = Vector3.MoveTowards(rb.position, target,
        chaseSpeed * Time.deltaTime);
        rb.MovePosition(nextPosition);
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }

    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }
    }
}