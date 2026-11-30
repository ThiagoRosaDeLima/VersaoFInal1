using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] float maxHealth = 100f;
    [SerializeField] float invulnerabilityTime = 0.2f;   // evita dano duplicado no mesmo instante

    public float Max => maxHealth;
    public float Current { get; private set; }
    public bool IsDead { get; private set; }

    public event Action<float, float> OnChanged;   // vida atual, vida máxima
    public event Action<float> OnDamaged;          // quantidade de dano
    public event Action<Health> OnDied;

    float lastHitTime = -999f;

    void Awake()
    {
        Current = maxHealth;
    }

    public void TakeDamage(float amount, Vector3 direction = default, float knockback = 0f)
    {
        if (IsDead || amount <= 0f) return;
        if (Time.time - lastHitTime < invulnerabilityTime) return;
        lastHitTime = Time.time;

        Current = Mathf.Max(0f, Current - amount);
        OnDamaged?.Invoke(amount);
        OnChanged?.Invoke(Current, maxHealth);

        // Empurrão (só em quem tem PlayerMotor)
        if (knockback > 0f && TryGetComponent(out PlayerMotor motor))
            motor.AddImpulse(direction.normalized * knockback + Vector3.up * (knockback * 0.35f));

        if (Current <= 0f)
        {
            IsDead = true;
            OnDied?.Invoke(this);
        }
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f) return;
        Current = Mathf.Min(maxHealth, Current + amount);
        OnChanged?.Invoke(Current, maxHealth);
    }

    public void ResetHealth()
    {
        IsDead = false;
        Current = maxHealth;
        OnChanged?.Invoke(Current, maxHealth);
    }
}