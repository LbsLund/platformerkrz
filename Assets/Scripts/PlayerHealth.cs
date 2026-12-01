using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // i need for UI elements

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    int currentHealth;
    float invulnerabilityTimer;

    public Slider healthSlider;

    void Start()
    {
        currentHealth = maxHealth;
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    void Update()
    {
        if (invulnerabilityTimer > 0f)
        {
            invulnerabilityTimer -= Time.deltaTime;
        }
    }

    public void TakeDamage(int amount)
    {
        if (invulnerabilityTimer > 0f) return;

        currentHealth -= amount;
        invulnerabilityTimer = 1f;

        // health bar because i need one, i don't wanna rely on the console for health
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        if (currentHealth <= 0)
        {
            RestartLevel();
        }
    }

    void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}