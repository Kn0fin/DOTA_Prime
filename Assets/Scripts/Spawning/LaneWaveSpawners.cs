using System.Collections;
using UnityEngine;
using WaypointSystem;

public class LaneWaveSpawner : MonoBehaviour
{
    [Header("Configuration")]
    [Tooltip("Конфигурация волны")]
    [SerializeField] private WaveConfig _waveConfig;

    [Tooltip("Команда")]
    [SerializeField] private Team _team;

    [Tooltip("Линия")]
    [SerializeField] private Lane _lane;

    [Header("Spawn Settings")]
    [Tooltip("Точка спавна крипов")]
    [SerializeField] private Transform _spawnPoint;

    [Tooltip("Начальный waypoint маршрута")]
    [SerializeField] private Waypoint _initialWaypoint;

    private int _waveNumber;
    
    public WaveConfig WaveConfig => _waveConfig;
    
    public Team Team => _team;
    
    public Lane Lane => _lane;
    
    public void SpawnWave(int gameTimeMinutes)
    {
        if (_waveConfig == null || _spawnPoint == null)
        {
            Debug.LogWarning($"[LaneWaveSpawner] Missing config or spawn point on {gameObject.name}");
            return;
        }

        _waveNumber++;
        StartCoroutine(SpawnWaveCoroutine(gameTimeMinutes));
    }

    private IEnumerator SpawnWaveCoroutine(int gameTimeMinutes)
    {
        float delay = _waveConfig.SpawnDelay;

        for (int i = 0; i < _waveConfig.MeleeCount; i++)
        {
            SpawnCreep(_waveConfig.MeleeCreepConfig, gameTimeMinutes);
            if (delay > 0f)
                yield return new WaitForSeconds(delay);
        }
        
        for (int i = 0; i < _waveConfig.RangedCount; i++)
        {
            SpawnCreep(_waveConfig.RangedCreepConfig, gameTimeMinutes);
            if (delay > 0f)
                yield return new WaitForSeconds(delay);
        }
        
        if (_waveConfig.ShouldSpawnSiege(gameTimeMinutes))
        {
            SpawnCreep(_waveConfig.SiegeCreepConfig, gameTimeMinutes);
        }

        CreepEvents.RaiseWaveSpawned(_team, _lane, _waveNumber);
    }

    private void SpawnCreep(CreepConfig config, int gameTimeMinutes)
    {
        if (config == null || config.Prefab == null) return;
        
        Vector3 spawnPos = _spawnPoint.position + Random.insideUnitSphere * 0.5f;
        spawnPos.y = _spawnPoint.position.y;

        GameObject creepObj = CreepPool.Instance.Get(
            config.Prefab, spawnPos, _spawnPoint.rotation);

        if (creepObj == null) return;
        
        creepObj.name = $"{_team}_{config.DisplayName}_{_waveNumber}";
        
        CreepStats stats = creepObj.GetComponent<CreepStats>();
        if (stats != null)
        {
            stats.Initialize(config, gameTimeMinutes);
        }
        
        ISpawnable spawnable = creepObj.GetComponent<ISpawnable>();
        if (spawnable != null)
        {
            spawnable.OnSpawn(spawnPos, _spawnPoint.rotation, _team);
        }
        
        WaypointNavigation waypointNav = creepObj.GetComponent<WaypointNavigation>();
        if (waypointNav != null && _initialWaypoint != null)
        {
            waypointNav.SetInitialWaypoint(_initialWaypoint);
        }
    }

    public void PrewarmPool()
    {
        if (_waveConfig == null) return;

        if (_waveConfig.MeleeCreepConfig != null && _waveConfig.MeleeCreepConfig.Prefab != null)
            CreepPool.Instance.Prewarm(_waveConfig.MeleeCreepConfig.Prefab, _waveConfig.MeleeCount * 2);

        if (_waveConfig.RangedCreepConfig != null && _waveConfig.RangedCreepConfig.Prefab != null)
            CreepPool.Instance.Prewarm(_waveConfig.RangedCreepConfig.Prefab, _waveConfig.RangedCount * 2);

        if (_waveConfig.SiegeCreepConfig != null && _waveConfig.SiegeCreepConfig.Prefab != null)
            CreepPool.Instance.Prewarm(_waveConfig.SiegeCreepConfig.Prefab, 2);
    }
}
