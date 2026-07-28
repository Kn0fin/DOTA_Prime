using UnityEngine;

public class CreepStateMachine : MonoBehaviour
{
    private CreepData _data;
    private CreepRuntimeData _runtime;

    public void Initialize(CreepData data, CreepRuntimeData runtime)
    {
        _data = data;
        _runtime = runtime;
    }

    public void UpdateState()
    {
        // Реализация конечного автомата (Idle, Chase, Attack, etc.)
    }

    public void ResetState()
    {
        // Сброс к начальному состоянию
    }
}