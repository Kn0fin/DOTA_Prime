using UnityEngine;

public class JungleCampSpawner : MonoBehaviour
{
    [Header("Configuration")]
    [Tooltip("Конфигурация лагеря")]
    [SerializeField] private CampConfig _campConfig;

    [Header("Spawn Settings")]
    [Tooltip("Точка спавна (центр лагеря)")]
    [SerializeField] private Transform _spawnPoint;

    [Tooltip("Слой юнитов (для проверки блокировки спавна)")]
    [SerializeField] private LayerMask _unitLayer;

    [Tooltip("Команда лесных крипов (обычно Neutral, но для упрощения — Dire/Radiant)")]
    [SerializeField] private Team _campTeam;

    private bool _isAlive;
    private static readonly Collider[] _blockCheckBuffer = new Collider[8];
    
    public CampConfig CampConfig => _campConfig;
    
    public bool IsAlive => _isAlive;
    
    public Vector3 CampPosition => _spawnPoint != null ? _spawnPoint.position : transform.position;
    
    public bool TrySpawnCamp()
    {
        if (_campConfig == null)
        {
            Debug.LogWarning($"[JungleCampSpawner] Missing CampConfig on {gameObject.name}");
            return false;
        }
        
        if (IsSpawnBlocked())
        {
            return false;
        }

        SpawnCamp();
        return true;
    }
    
    private bool IsSpawnBlocked()
    {
        Vector3 center = CampPosition;
        float radius = _campConfig.SpawnBlockRadius;

        int hitCount = Physics.OverlapSphereNonAlloc(center, radius, _blockCheckBuffer, _unitLayer);

        for (int i = 0; i < hitCount; i++)
        {
            if (_blockCheckBuffer[i] == null) continue;

            IDamageable damageable = _blockCheckBuffer[i].GetComponent<IDamageable>();
            if (damageable != null && damageable.IsAlive)
            {
                return true; // Зона заблокирована — живой юнит внутри
            }
        }

        return false;
    }
    
    private void SpawnCamp()
    {
        Vector3 center = CampPosition;

        foreach (CampCreepEntry entry in _campConfig.CreepEntries)
        {
            if (entry.CreepConfig == null || entry.CreepConfig.Prefab == null) continue;

            for (int i = 0; i < entry.Count; i++)
            {
                Vector2 randomOffset = Random.insideUnitCircle * (_campConfig.PatrolRadius * 0.5f);
                Vector3 spawnPos = center + new Vector3(randomOffset.x, 0f, randomOffset.y);

                GameObject creepObj = CreepPool.Instance.Get(
                    entry.CreepConfig.Prefab, spawnPos, Quaternion.identity);

                if (creepObj == null) continue;
                
                ISpawnable spawnable = creepObj.GetComponent<ISpawnable>();
                if (spawnable != null)
                {
                    spawnable.OnSpawn(spawnPos, Quaternion.identity, _campTeam);
                }
                
                CreepStats stats = creepObj.GetComponent<CreepStats>();
                if (stats != null)
                {
                    stats.Initialize(entry.CreepConfig, 0);
                }
                
                JunglePatrol patrol = creepObj.GetComponent<JunglePatrol>();
                if (patrol != null)
                {
                    patrol.Initialize(center, _campConfig.PatrolRadius);
                }
            }
        }

        _isAlive = true;
        CreepEvents.RaiseCampSpawned(_campConfig.CampType, center);
    }
    
    public void PrewarmPool()
    {
        if (_campConfig == null) return;

        foreach (CampCreepEntry entry in _campConfig.CreepEntries)
        {
            if (entry.CreepConfig != null && entry.CreepConfig.Prefab != null)
            {
                CreepPool.Instance.Prewarm(entry.CreepConfig.Prefab, entry.Count);
            }
        }
    }
    
    public void NotifyCampCleared()
    {
        _isAlive = false;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (_campConfig == null) return;

        Vector3 center = _spawnPoint != null ? _spawnPoint.position : transform.position;
        
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(center, _campConfig.PatrolRadius);
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(center, _campConfig.SpawnBlockRadius);
    }
#endif
}
