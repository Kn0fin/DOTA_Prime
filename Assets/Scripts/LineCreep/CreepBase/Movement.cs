using UnityEngine;

public class Movement : MonoBehaviour
{
    private CreepData _data;
    private CreepRuntimeData _runtime;
    private Transform _transform;

    private void Awake()
    {
        _transform = transform;
    }

    public void Initialize(CreepData data, CreepRuntimeData runtime)
    {
        _data = data;
        _runtime = runtime;
    }

    public void MoveTo(Vector3 target)
    {
        _runtime.targetPosition = target;
        // Здесь можно реализовать движение через NavMeshAgent, CharacterController или просто Translate
        // Пример упрощённого движения:
        Vector3 direction = (target - _transform.position).normalized;
        _transform.position += direction * _data.moveSpeed * Time.deltaTime;
    }

    public void StopMoving()
    {
        // Остановка движения
    }

    public bool HasReachedTarget()
    {
        return Vector3.Distance(_transform.position, _runtime.targetPosition) <= _data.stoppingDistance;
    }
}