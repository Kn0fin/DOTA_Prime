using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewCampConfig", menuName = "Creeps/CampConfig")]
public class CampConfig : ScriptableObject
{
    [Header("Camp Settings")]
    [Tooltip("Тип лагеря")]
    [SerializeField] private CampType _campType;

    [Tooltip("Состав лагеря: список крипов, которые спавнятся в лагере")]
    [SerializeField] private CampCreepEntry[] _creepEntries;

    [Header("Patrol")]
    [Tooltip("Радиус патрулирования крипов внутри лагеря")]
    [SerializeField] private float _patrolRadius = 3f;

    [Header("Spawn Rules")]
    [Tooltip("Интервал проверки респавна (секунды). Стандарт: каждую минуту")]
    [SerializeField] private int _respawnIntervalSeconds = 60;

    [Tooltip("Радиус зоны спавна (если внутри есть юниты — не респавнится)")]
    [SerializeField] private float _spawnBlockRadius = 5f;

    public CampType CampType => _campType;
    public CampCreepEntry[] CreepEntries => _creepEntries;
    public float PatrolRadius => _patrolRadius;
    public int RespawnIntervalSeconds => _respawnIntervalSeconds;
    public float SpawnBlockRadius => _spawnBlockRadius;


    public int TotalCreepCount
    {
        get
        {
            if (_creepEntries == null) return 0;
            int total = 0;
            for (int i = 0; i < _creepEntries.Length; i++)
                total += _creepEntries[i].Count;
            return total;
        }
    }
}

[Serializable]
public struct CampCreepEntry
{
    [Tooltip("Конфигурация крипа")]
    public CreepConfig CreepConfig;

    [Tooltip("Количество крипов данного типа в лагере")]
    [Range(1, 4)]
    public int Count;
}