using System;
using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth = 100f;

    [Header("Eventos")]
    public UnityEvent OnDeath = new UnityEvent();
    public UnityEvent OnHealthChanged = new UnityEvent();

    public event Action<float, float> OnHealthValuesChanged; // current, max
    public event Action<float> OnDamageTaken;
    public event Action<float> OnHealed;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public float HealthPercentage => maxHealth > 0f ? Mathf.Clamp01(currentHealth / maxHealth) : 0f;

    public bool IsDead => currentHealth <= 0f;

    private void Awake()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
    }

    public void TakeDamage(float damage)
    {
        if (IsDead || damage <= 0f)
            return;

        float previousHealth = currentHealth;
        currentHealth = Mathf.Max(
            0f,
            currentHealth - damage
        );

        float appliedDamage = previousHealth - currentHealth;
        if (appliedDamage > 0f)
        {
            OnDamageTaken?.Invoke(appliedDamage);
        }

        NotifyHealthChanged();

        if (IsDead)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f)
            return;

        float previousHealth = currentHealth;
        currentHealth = Mathf.Min(
            maxHealth,
            currentHealth + amount
        );

        float appliedHeal = currentHealth - previousHealth;
        if (appliedHeal > 0f)
        {
            OnHealed?.Invoke(appliedHeal);
        }

        NotifyHealthChanged();
    }

    public void SetHealth(float value)
    {
        currentHealth = Mathf.Clamp(value, 0f, maxHealth);
        NotifyHealthChanged();

        if (IsDead)
        {
            Die();
        }
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        NotifyHealthChanged();
    }

    private void NotifyHealthChanged()
    {
        OnHealthChanged?.Invoke();
        OnHealthValuesChanged?.Invoke(currentHealth, maxHealth);
    }

    private void Die()
    {
        Debug.Log("El jugador ha muerto.");

        OnDeath?.Invoke();
    }

    [ContextMenu("Probar Daño (-20)")]
    private void DebugTakeDamage()
    {
        TakeDamage(20f);
    }

    [ContextMenu("Probar Curación (+20)")]
    private void DebugHeal()
    {
        Heal(20f);
    }
}
