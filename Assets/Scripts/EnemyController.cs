using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private Vector3 rotationSpeed = new Vector3(0f, 1f, 0f);
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float patrolSpeed = 2f;

    private Vector3 startPoint;
    private Transform currentTarget;
    private int routeIndex;

    private void Start()
    {
        startPoint = transform.position;
        currentTarget = pointA;
    }

    private void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime, Space.Self);
        Patrol();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.AddScore();
            Destroy(gameObject);
        }
    }

    private void Patrol()
    {
        if (pointA == null || pointB == null) return;

        Vector3 targetPosition = routeIndex == 3
            ? startPoint
            : currentTarget.position;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            patrolSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            routeIndex = (routeIndex + 1) % 4;
            currentTarget = routeIndex switch
            {
                0 => pointA,
                1 => pointB,
                2 => pointA,
                _ => null
            };
        }
    }
}
