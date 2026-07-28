using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    private CreepData _data;
    private CreepRuntimeData _runtime;

    public event Action<float, float> OnHealthChanged; // текущее, максимальное
    public event Action OnDeath;

    public void Initialize(CreepData data, CreepRuntimeData runtime)
    {
        _data = data;
        _runtime = runtime;
        _runtime.currentHealth = data.maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (_runtime.currentHealth <= 0) return;

        _runtime.currentHealth = Mathf.Max(0, _runtime.currentHealth - damage);
        OnHealthChanged?.Invoke(_runtime.currentHealth, _data.maxHealth);

        if (_runtime.currentHealth <= 0)
            OnDeath?.Invoke();
    }

    public void Heal(float amount)
    {
        _runtime.currentHealth = Mathf.Min(_data.maxHealth, _runtime.currentHealth + amount);
        OnHealthChanged?.Invoke(_runtime.currentHealth, _data.maxHealth);
    }

    public float GetCurrentHealth() => _runtime.currentHealth;
    public float GetMaxHealth() => _data.maxHealth;
    public bool IsAlive => _runtime.currentHealth > 0;
}