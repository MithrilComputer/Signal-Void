using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]

    [SerializeField]
    private float maxHealth = 100f;

    public float Health { get; private set; }

    public float HealthNormalized => Health / maxHealth;

    public bool IsDead => Health <= 0f;


    private void Start()
    {
        Health = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (IsDead)
            return;

        Health -= damage;

        Health = Mathf.Clamp(Health, 0f, maxHealth);

        if (IsDead)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (IsDead)
            return;

        Health += amount;

        Health = Mathf.Clamp(Health, 0f, maxHealth);
    }


    private void Die()
    {
        
    }
}
