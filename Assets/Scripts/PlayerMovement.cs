using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 6f;
    public GameObject bulletPrefab;
    public Vector2 gunOffset = new Vector2(0.6f, 0f);
    public float jumpForce = 2f;

    Rigidbody2D rb;
    SpriteRenderer sr;
    bool isGrounded;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        float move = 0f;
        if (kb.aKey.isPressed) move = -1f;
        if (kb.dKey.isPressed) move = 1f;

        if (move > 0) sr.flipX = false;
        else if (move < 0) sr.flipX = true;

        rb.linearVelocity = new Vector2(move * moveSpeed, rb.linearVelocity.y);

        if (kb.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        if (kb.fKey.wasPressedThisFrame)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        float direction = sr.flipX ? -1f : 1f;
        Vector3 spawnPos = transform.position + new Vector3(direction * gunOffset.x, gunOffset.y, 0f);

        GameObject bullet = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);

        // Check if it's the normal Bullet script and call its method
        Bullet normalBullet = bullet.GetComponent<Bullet>();
        if (normalBullet != null)
        {
            normalBullet.Shoot(direction);
        }

        // Check if it's the LethalBullet script and call its method
        LethalBullet lethalBullet = bullet.GetComponent<LethalBullet>();
        if (lethalBullet != null)
        {
            lethalBullet.SetDirection(direction);
        }
    }

    void FixedUpdate()
    {
        isGrounded = false;
    }

    void OnCollisionStay2D(Collision2D other)
    {
        foreach (ContactPoint2D contact in other.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
            }
        }
    }
}