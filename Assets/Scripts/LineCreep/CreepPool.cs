using System.Collections.Generic;
using UnityEngine;

public class CreepPool : MonoBehaviour
{
    [SerializeField] private int initialPoolSize = 20;
    [SerializeField] private CreepBase _prefab; // префаб с компонентом CreepBase

    private Queue<CreepBase> _available = new Queue<CreepBase>();
    private List<CreepBase> _active = new List<CreepBase>();

    private void Awake()
    {
        // Предварительное наполнение пула
        for (int i = 0; i < initialPoolSize; i++)
        {
            CreepBase creep = CreateNewCreep();
            creep.OnDespawn();
            creep.gameObject.SetActive(false);
            _available.Enqueue(creep);
        }
    }

    private CreepBase CreateNewCreep()
    {
        CreepBase creep = Instantiate(_prefab, transform);
        return creep;
    }

    public CreepBase Get(Transform parent)
    {
        CreepBase creep;
        if (_available.Count > 0)
        {
            creep = _available.Dequeue();
            creep.transform.SetParent(parent);
            creep.gameObject.SetActive(true);
        }
        else
        {
            creep = CreateNewCreep();
            creep.transform.SetParent(parent);
            // Новый экземпляр уже активен по умолчанию, но можно сразу установить
        }

        _active.Add(creep);
        creep.OnSpawn(); // Сброс состояния
        return creep;
    }

    public void Return(CreepBase creep)
    {
        if (!_active.Contains(creep)) return;

        creep.OnDespawn();
        creep.gameObject.SetActive(false);
        _active.Remove(creep);
        _available.Enqueue(creep);
    }

    // Опционально: метод для возврата всех активных
    public void ReturnAll()
    {
        foreach (var creep in _active.ToArray())
            Return(creep);
    }
}