using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 12f;
    public float sleepTime = 3f;

    Rigidbody2D rb;
    SpriteRenderer sr;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        Destroy(gameObject, 3f); 
    }

    public void Shoot(float direction)
    {
        rb.linearVelocity = new Vector2(direction * speed, 0f);
        sr.flipX = direction < 0;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerMovement>() != null) return; 

        EnemyFollow enemy = other.GetComponent<EnemyFollow>();
        if (enemy != null)
        {
            enemy.Sleep(sleepTime);
        }

        Destroy(gameObject); 
    }
}