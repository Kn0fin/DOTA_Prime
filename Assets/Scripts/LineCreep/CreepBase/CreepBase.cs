using UnityEngine;

public class CreepBase : MonoBehaviour
{
    [SerializeField] private CreepData _data; // назначается в префабе

    private CreepRuntimeData _runtime = new CreepRuntimeData();

    // Публичные компоненты (можно получать через GetComponent, но для удобства храним ссылки)
    private Health _health;
    private Movement _movement;
    private Attack _attack;
    private CreepStateMachine _stateMachine;

    private void Awake()
    {
        // Получаем компоненты (предполагается, что они лежат на том же объекте)
        _health = GetComponent<Health>();
        _movement = GetComponent<Movement>();
        _attack = GetComponent<Attack>();
        _stateMachine = GetComponent<CreepStateMachine>();

        // Инициализируем компоненты ссылками на данные
        _health?.Initialize(_data, _runtime);
        _movement?.Initialize(_data, _runtime);
        _attack?.Initialize(_data, _runtime);
        _stateMachine?.Initialize(_data, _runtime);
    }

    // Вызывается пулом при получении из пула
    public virtual void OnSpawn()
    {
        // Сбрасываем состояние (здоровье, позиция и т.д.)
        _runtime.currentHealth = _data.maxHealth;
        _runtime.targetPosition = transform.position;
        _runtime.targetTransform = null;

        _stateMachine?.ResetState();
        // Не включаем/выключаем объект – это делает пул
    }

    // Вызывается пулом при возврате в пул
    public virtual void OnDespawn()
    {
        // Останавливаем анимации, корутины и т.п.
        // Объект будет деактивирован пулом
    }

    // Свойства для доступа к компонентам (опционально)
    public Health Health => _health;
    public Movement Movement => _movement;
    public Attack Attack => _attack;
    public CreepStateMachine StateMachine => _stateMachine;
    public CreepData Data => _data;
}