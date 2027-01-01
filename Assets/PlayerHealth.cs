using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("VYROX INDIA Player Health")]
    public float maxHealth = 100f;
    public float currentHealth = 100f;

    public bool isDead = false;

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log("Player Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Clamp(
            currentHealth + amount, 0, maxHealth
        );
    }

    private void Die()
    {
        isDead = true;
        Debug.Log("Player Eliminated!");
    }

    public void Respawn()
    {
        currentHealth = maxHealth;
        isDead = false;
        Debug.Log("Player Respawned!");
    }
}
