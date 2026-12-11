using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 100;

    private int value;
    private bool damageBlocked;

    public int Value => value;
    public int MaxHealth => maxHealth;
    public bool IsDead => value <= 0;
    public float NormalizedHealth => (float)value / maxHealth;

    public event Action<Vector3> OnDamageTaken;
    public event Action OnHealthChanged;
    public event Action OnDeath;

    private void Awake()
    {
        value = maxHealth;
    }

    public void TakeDamage(int amount, Vector3 direction = default)
    {
        if (damageBlocked || IsDead || amount <= 0)
            return;

        value = Mathf.Max(0, value - amount);

        OnHealthChanged?.Invoke();

        if (IsDead)
            OnDeath?.Invoke();
        else
            OnDamageTaken?.Invoke(direction);
    }

    public void BlockDamage() => damageBlocked = true;

    public void Heal(int amount)
    {
        if (IsDead || amount <= 0)
            return;

        value = Mathf.Min(maxHealth, value + amount);

        OnHealthChanged?.Invoke();
    }

    public void ResetHealth()
    {
        value = maxHealth;

        OnHealthChanged?.Invoke();
    }
}
