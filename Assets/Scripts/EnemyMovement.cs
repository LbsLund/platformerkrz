using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    public Transform player;
    public float speed = 3f;

    Rigidbody2D rb;
    SpriteRenderer sr;
    float sleepTimer;
    float targetVelocityX;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    public void Sleep(float time)
    {
        sleepTimer = time;
    }

    void Update()
    {
        if (sleepTimer > 0f)
        {
            sleepTimer -= Time.deltaTime;
            targetVelocityX = 0f;
            sr.color = new Color(0.6f, 0.6f, 1f);
            return;
        }
        sr.color = Color.white;

        if (player != null)
        {
            float distanceX = player.position.x - transform.position.x;
            if (distanceX > 0.1f) targetVelocityX = speed;
            else if (distanceX < -0.1f) targetVelocityX = -speed;
            else targetVelocityX = 0f;

            if (targetVelocityX > 0) sr.flipX = false;
            else if (targetVelocityX < 0) sr.flipX = true;
        }
    }

    void FixedUpdate()
    {
        if (sleepTimer > 0f)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(targetVelocityX, rb.linearVelocity.y);
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player took damage!");
        }
    }
    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerHealth>()?.TakeDamage(1);
        }
    }
}