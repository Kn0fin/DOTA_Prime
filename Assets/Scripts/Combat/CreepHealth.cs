using System;
using UnityEngine;

public class CreepHealth : MonoBehaviour, IDamageable
{
    private CreepStats _stats;
    private float _currentHealth;
    private Team _team;
    private bool _isAlive;

    /// <summary>
    /// Событие при получении урона (для UI, эффектов).
    /// Параметры: текущее HP, максимальное HP.
    /// </summary>
    public event Action<float, float> OnHealthChanged;
    
    public event Action<IAttacker> OnDied;

    public float CurrentHealth => _currentHealth;
    public float MaxHealth => _stats != null ? _stats.MaxHealth : 0f;
    public bool IsAlive => _isAlive;
    public Team Team => _team;
    public Transform Transform => transform;
    
    public void Initialize(CreepStats stats, Team team)
    {
        _stats = stats;
        _team = team;
        _currentHealth = stats.MaxHealth;
        _isAlive = true;
    }
    
    public void ResetHealth()
    {
        if (_stats == null) return;
        _currentHealth = _stats.MaxHealth;
        _isAlive = true;
        OnHealthChanged?.Invoke(_currentHealth, _stats.MaxHealth);
    }
    
    public void TakeDamage(float damage, IAttacker source)
    {
        if (!_isAlive) return;
        if (damage <= 0f) return;

        // Вычет армора
        float actualDamage = _stats != null
            ? _stats.CalculateDamageAfterArmor(damage)
            : damage;

        _currentHealth -= actualDamage;
        OnHealthChanged?.Invoke(_currentHealth, MaxHealth);

        AggroDetector aggro = GetComponent<AggroDetector>();
        if (aggro != null)
        {
            aggro.ForceTarget(source);
        }
        
        if (_currentHealth <= 0f)
        {
            _currentHealth = 0f;
            Die(source);
        }
    }

    private void Die(IAttacker killer)
    {
        _isAlive = false;
        OnDied?.Invoke(killer);
        CreepEvents.RaiseCreepDied(this, killer);
    }
}