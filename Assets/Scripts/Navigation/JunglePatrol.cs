using UnityEngine;

public class JunglePatrol : MonoBehaviour
{
    [Tooltip("Минимальная пауза между патрульными перемещениями (секунды)")]
    [SerializeField] private float _minIdleTime = 2f;

    [Tooltip("Максимальная пауза между патрульными перемещениями (секунды)")]
    [SerializeField] private float _maxIdleTime = 5f;

    private Vector3 _campCenter;
    private float _patrolRadius;
    private LineCreepNavigationController _navigation;
    private float _idleTimer;
    private float _currentIdleDuration;
    private bool _isInitialized;
    private bool _isPatrolling;
    
    public Vector3 CampCenter => _campCenter;
    
    public float PatrolRadius => _patrolRadius;
    
    public void Initialize(Vector3 campCenter, float patrolRadius)
    {
        _campCenter = campCenter;
        _patrolRadius = patrolRadius;
        _isInitialized = true;
        _isPatrolling = false;

        if (_navigation == null)
            _navigation = GetComponent<LineCreepNavigationController>();

        ResetIdleTimer();
    }

    private void Update()
    {
        if (!_isInitialized) return;
        if (_navigation == null) return;
        
        CreepStateMachine sm = GetComponent<CreepStateMachine>();
        if (sm != null && sm.CurrentStateName == "Attacking") return;
        if (sm != null && sm.CurrentStateName == "Returning") return;
        if (sm != null && sm.CurrentStateName == "Dead") return;
        
        if (_isPatrolling)
        {
            if (_navigation._bIsReachedDestination)
            {
                _isPatrolling = false;
                ResetIdleTimer();
            }
            return;
        }
        
        _idleTimer += Time.deltaTime;
        if (_idleTimer >= _currentIdleDuration)
        {
            SetNewPatrolPoint();
        }
    }

    
    private void SetNewPatrolPoint()
    {
        Vector2 randomOffset = Random.insideUnitCircle * _patrolRadius;
        Vector3 patrolPoint = _campCenter + new Vector3(randomOffset.x, 0f, randomOffset.y);

        _navigation.SetDestination(patrolPoint, "Patrol");
        _isPatrolling = true;
    }
    
    private void ResetIdleTimer()
    {
        _idleTimer = 0f;
        _currentIdleDuration = Random.Range(_minIdleTime, _maxIdleTime);
    }
    
    public void StopPatrol()
    {
        _isPatrolling = false;
    }
    
    public void ResumePatrol()
    {
        ResetIdleTimer();
    }
}
