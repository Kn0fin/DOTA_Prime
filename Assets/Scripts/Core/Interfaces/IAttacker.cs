using UnityEngine;

public interface IAttacker
{
    float Damage { get; }
    
    float AttackRange { get; }
    
    float AttackSpeed { get; }
    
    Team Team { get; }
    
    Transform Transform { get; }
}