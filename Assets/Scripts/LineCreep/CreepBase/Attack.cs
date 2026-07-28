using UnityEngine;

public class Attack : MonoBehaviour
{
    private CreepData _data;
    private CreepRuntimeData _runtime;
    private float _lastAttackTime;

    public void Initialize(CreepData data, CreepRuntimeData runtime)
    {
        _data = data;
        _runtime = runtime;
    }

    public bool CanAttack()
    {
        return Time.time >= _lastAttackTime + _data.attackCooldown;
    }

    public void PerformAttack(Health targetHealth)
    {
        if (!CanAttack()) return;
        _lastAttackTime = Time.time;
        targetHealth.TakeDamage(_data.attackDamage);
    }

    public float GetAttackRange() => _data.attackRange;
}