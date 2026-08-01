using UnityEngine;

[CreateAssetMenu(fileName = "NewWaveConfig", menuName = "Creeps/WaveConfig")]
public class WaveConfig : ScriptableObject
{
    [Header("Base Wave Composition")] 
    [Tooltip("Конфигурация melee крипа")] [SerializeField]
    private CreepConfig _meleeCreepConfig;

    [Tooltip("Количество melee крипов в волне")] [SerializeField]
    private int _meleeCount = 3;

    [Tooltip("Конфигурация ranged крипа")] [SerializeField]
    private CreepConfig _rangedCreepConfig;

    [Tooltip("Количество ranged крипов в волне")] [SerializeField]
    private int _rangedCount = 1;

    [Header("Siege Creep")] [Tooltip("Конфигурация siege крипа (катапульта)")] [SerializeField]
    private CreepConfig _siegeCreepConfig;

    [Tooltip("Катапульта появляется каждые N минут")] [SerializeField]
    private int _siegeIntervalMinutes = 3;

    [Header("Timing")] [Tooltip("Интервал между волнами (секунды)")] [SerializeField]
    private int _waveIntervalSeconds = 30;

    [Tooltip("Задержка между спавном крипов в одной волне (секунды)")] [SerializeField]
    private float _spawnDelay = 0.3f;
    
    public CreepConfig MeleeCreepConfig => _meleeCreepConfig;
    public int MeleeCount => _meleeCount;
    public CreepConfig RangedCreepConfig => _rangedCreepConfig;
    public int RangedCount => _rangedCount;
    public CreepConfig SiegeCreepConfig => _siegeCreepConfig;
    public int SiegeIntervalMinutes => _siegeIntervalMinutes;
    public int WaveIntervalSeconds => _waveIntervalSeconds;
    public float SpawnDelay => _spawnDelay;

    public bool ShouldSpawnSiege(int gameTimeMinutes)
    {
        if (_siegeCreepConfig == null) return false;
        return gameTimeMinutes > 0 && gameTimeMinutes % _siegeIntervalMinutes == 0;
    }

    public int GetTotalCreepCount(int gameTimeMinutes)
    {
        int total = _meleeCount + _rangedCount;
        if (ShouldSpawnSiege(gameTimeMinutes))
            total += 1;
        return total;
    }
}

