using UnityEngine;
using WaypointSystem;
using System.Collections;

public class CreepSpawner : MonoBehaviour, IWaveSpawner
{
    [SerializeField] private Wave[] _waves;
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private Waypoint _initialWaypoint; // можно задать через инспектор

    private CreepPool _pool;
    private ITimeProvider _timeProvider;
    private int _currentWaveIndex = 0;
    private float _nextWaveTime;
    private bool _isSpawning = false;

    private void Awake()
    {
        _pool = GetComponent<CreepPool>() ?? gameObject.AddComponent<CreepPool>();
        _timeProvider = TimeManager.Instance;
    }

    public void StartSpawning()
    {
        _isSpawning = true;
        _currentWaveIndex = 0;
        _nextWaveTime = _waves.Length > 0 ? _waves[0].spawnTime : float.MaxValue;
    }

    public void StopSpawning()
    {
        _isSpawning = false;
    }

    private void Update()
    {
        if (!_isSpawning || _currentWaveIndex >= _waves.Length) return;

        _timeProvider.GetCurrentTime(out int minutes, out int seconds);
        float currentTime = minutes * 60f + seconds;

        if (currentTime >= _nextWaveTime)
        {
            SpawnWave(_waves[_currentWaveIndex]);
            _currentWaveIndex++;
            if (_currentWaveIndex < _waves.Length)
                _nextWaveTime = _waves[_currentWaveIndex].spawnTime;
        }
    }

    private void SpawnWave(Wave wave)
    {
        foreach (var group in wave.groups)
        {
            StartCoroutine(SpawnGroup(group));
        }
    }

    private IEnumerator SpawnGroup(SpawnGroup group)
    {
        for (int i = 0; i < group.count; i++)
        {
            CreepBase creep = _pool.Get(_spawnPoint);

            // Настройка навигации через WaypointNavigation
            WaypointNavigation nav = creep.GetComponent<WaypointNavigation>();
            if (nav != null)
            {
                // Устанавливаем начальную точку маршрута
                nav.SetInitialWaypoint(_initialWaypoint);
                // Если нужно сразу задать destination – можно использовать nav.SetDestination(...)
                // но SetInitialWaypoint сама установит первый waypoint.
            }

            yield return new WaitForSeconds(group.intervalBetween);
        }
    }
}