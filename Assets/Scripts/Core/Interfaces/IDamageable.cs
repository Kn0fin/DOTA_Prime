using UnityEngine;

public interface IDamageable
{
    float CurrentHealth { get; }
    
    float MaxHealth { get; }
    
    bool IsAlive { get; }
    
    Team Team { get; }
    
    Transform Transform { get; }
    
    void TakeDamage(float damage, IAttacker source);
    
    
    
    
}