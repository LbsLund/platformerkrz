using UnityEngine;

public class SimpleGuard : MonoBehaviour
{
    public float speed = 2f;
    public int damage = 1;

    private Vector3 pointAWorldPos;
    private Vector3 pointBWorldPos;
    private bool movingToB = true;

    void Start()
    {
        Transform pointA = transform.Find("PointA");
        Transform pointB = transform.Find("PointB");

        if (pointA == null || pointB == null)
        {
            Debug.LogError("Make sure PointA and PointB are child objects under " + gameObject.name);
            enabled = false;
            return;
        }

        // Save point a (first point to walk to) and point b (second point to walk to) world positions at start, the kies used to walk into one position and get fucking stuck
        pointAWorldPos = pointA.position;
        pointBWorldPos = pointB.position;
    }

    void Update()
    {
        // Pick the target based on our boolean state
        Vector3 targetPos = movingToB ? pointBWorldPos : pointAWorldPos;

        // Move towards the target position
        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

        // Check horizontal distance only (ignoring Y height) so gravity doesn't break it
        float distance = Mathf.Abs(transform.position.x - targetPos.x);

        if (distance < 0.2f)
        {
            // Switch direction
            movingToB = !movingToB;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // If we touch the player, deal damage
        if (collision.gameObject.TryGetComponent(out PlayerHealth player))
        {
            player.TakeDamage(damage);
        }
    }
}