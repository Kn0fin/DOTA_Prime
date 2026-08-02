using UnityEngine;

public class CreepAttacker : MonoBehaviour, IAttacker
{
    private CreepStats _stats;
    private Team _team;
    private float _lastAttackTime;
    private IDamageable _lastAttackTarget;
    
    public float Damage => _stats != null ? _stats.Damage : 0f;
    public float AttackRange => _stats != null ? _stats.AttackRange : 0f;
    public float AttackSpeed => _stats != null ? _stats.AttackSpeed : 1f;
    public Team Team => _team;
    public Transform Transform => transform;
    
    public void Initialize(CreepStats stats, Team team)
    {
        _stats = stats;
        _team = team;
        _lastAttackTime = -999f;
        _lastAttackTarget = null;
    }
    
    public bool TryAttack(IDamageable target)
    {
        if (target == null || !target.IsAlive) return false;
        if (_stats == null) return false;
        
        float attackInterval = 1f / _stats.AttackSpeed;
        if (Time.time - _lastAttackTime < attackInterval) return false;
        
        float distance = Vector3.Distance(transform.position, target.Transform.position);
        if (distance > _stats.AttackRange) return false;
        
        _lastAttackTime = Time.time;
        _lastAttackTarget = target;
        target.TakeDamage(_stats.Damage, this);

        return true;
    }
    
    public bool IsAttackingTeam(Team allyTeam)
    {
        if (_lastAttackTarget == null) return false;
        if (!_lastAttackTarget.IsAlive) return false;
        
        float attackInterval = _stats != null ? 1f / _stats.AttackSpeed : 1f;
        if (Time.time - _lastAttackTime > attackInterval * 2f) return false;

        return _lastAttackTarget.Team == allyTeam; 
    }
    
    public void ResetAttack()
    {
        _lastAttackTime = -999f;
        _lastAttackTarget = null;
    }
}
