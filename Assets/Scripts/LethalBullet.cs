using UnityEngine;

public class LethalBullet : MonoBehaviour
{
    public float speed = 12f;
    private float direction = 1f;

    // Call this right after spawning the bullet to set its direction
    public void SetDirection(float dir)
    {
        direction = dir;

        // Flip the sprite if shooting left
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.flipX = direction < 0;
        }
    }

    void Update()
    {
        // Move straight across the screen every frame
        transform.Translate(Vector3.right * direction * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // If it hits an enemy with the SimpleGuard script, destroy the enemy
        SimpleGuard enemy = other.GetComponent<SimpleGuard>();
        if (enemy != null)
        {
            Destroy(enemy.gameObject);
        }

        // Destroy the bullet on impact with anything else (walls, enemy, etc.)
        Destroy(gameObject);
    }
}