using System.Collections.Generic;
using UnityEngine;

public class AggroDetector : MonoBehaviour
{
    [Tooltip("Радиус обнаружения врагов (устанавливается из CreepConfig)")]
    [SerializeField] private float _aggroRange = 5f;

    [Tooltip("Как часто сканировать окружение (секунды)")]
    [SerializeField] private float _scanInterval = 0.25f;

    [Tooltip("Слой юнитов для поиска")]
    [SerializeField] private LayerMask _unitLayer;

    private Team _team;
    private IDamageable _currentTarget;
    private float _lastScanTime;
    private bool _isEnabled = true;

    private static readonly Collider[] _overlapBuffer = new Collider[32];
    
    public bool HasTarget => _currentTarget != null && _currentTarget.IsAlive;
    
    public IDamageable CurrentTarget => _currentTarget;
    
    public void Initialize(Team team, float aggroRange)
    {
        _team = team;
        _aggroRange = aggroRange;
        _currentTarget = null;
        _lastScanTime = 0f;
        _isEnabled = true;
    }
    
    public void SetEnabled(bool enabled)
    {
        _isEnabled = enabled;
        if (!enabled)
        {
            _currentTarget = null;
        }
    }
    
    public void ClearTarget()
    {
        _currentTarget = null;
    }

    private void Update()
    {
        if (!_isEnabled) return;
        
        if (_currentTarget != null && !_currentTarget.IsAlive)
        {
            _currentTarget = null;
        }

        if (Time.time - _lastScanTime >= _scanInterval)
        {
            _lastScanTime = Time.time;
            ScanForTargets();
        }
    }
    
    private void ScanForTargets()
    {
        int hitCount = Physics.OverlapSphereNonAlloc(
            transform.position, _aggroRange, _overlapBuffer, _unitLayer);

        IDamageable bestTarget = null;
        float bestDistance = float.MaxValue;
        float bestPriority = float.MaxValue;

        for (int i = 0; i < hitCount; i++)
        {
            Collider col = _overlapBuffer[i];
            if (col == null) continue;
            
            if (col.gameObject == gameObject) continue;

            IDamageable damageable = col.GetComponent<IDamageable>();
            if (damageable == null) continue;
            
            if (damageable.Team == _team) continue;
            if (!damageable.IsAlive) continue;

            float distance = Vector3.Distance(transform.position, damageable.Transform.position);
            float priority = CalculatePriority(damageable, distance);
            
            if (priority < bestPriority || 
                (Mathf.Approximately(priority, bestPriority) && distance < bestDistance))
            {
                bestTarget = damageable;
                bestDistance = distance;
                bestPriority = priority;
            }
        }

        _currentTarget = bestTarget;
    }
    
    private float CalculatePriority(IDamageable target, float distance)
    {
        IAttacker targetAsAttacker = target.Transform.GetComponent<IAttacker>();
        if (targetAsAttacker != null)
        {
            CreepAttacker creepAttacker = target.Transform.GetComponent<CreepAttacker>();
            if (creepAttacker != null && creepAttacker.IsAttackingTeam(_team))
            {

                return distance;
            }
        }
        
        return 1000f + distance;
    }
    
    public void ForceTarget(IAttacker attacker)
    {
        if (!_isEnabled) return;
        if (attacker == null) return;

        IDamageable attackerDamageable = attacker.Transform.GetComponent<IDamageable>();
        if (attackerDamageable != null && attackerDamageable.IsAlive && attackerDamageable.Team != _team)
        {
            _currentTarget = attackerDamageable;
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _aggroRange);
    }
#endif
}
