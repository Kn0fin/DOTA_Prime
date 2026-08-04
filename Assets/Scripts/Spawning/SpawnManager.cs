using UnityEngine;

/// <summary>
/// Главный оркестратор спавна. Управляет таймингами волн и лагерей.
/// Использует TimeManager (ITimeProvider) для определения игрового времени.
/// 
/// Вешается на: пустой GameObject "SpawnManager" на сцене.
/// Inspector: подключить все LaneWaveSpawner и JungleCampSpawner через массивы.
/// </summary>
public class SpawnManager : MonoBehaviour
{
    [Header("Spawners")]
    [Tooltip("Все лайн-спавнеры (6 шт: 3 линии × 2 команды)")]
    [SerializeField] private LaneWaveSpawner[] _laneSpawners;

    [Tooltip("Все спавнеры лесных лагерей")]
    [SerializeField] private JungleCampSpawner[] _jungleSpawners;

    [Header("Timing")]
    [Tooltip("Интервал между волнами лайновых крипов (секунды)")]
    [SerializeField] private int _waveIntervalSeconds = 30;

    [Tooltip("Интервал респавна лесных лагерей (секунды)")]
    [SerializeField] private int _jungleRespawnSeconds = 60;

    private ITimeProvider _timeProvider;
    private int _lastWaveSpawnSecond = -1;
    private int _lastJungleSpawnSecond = -1;

    private void Start()
    {
        _timeProvider = TimeManager.Instance;
        
        PrewarmAllPools();
    }

    private void Update()
    {
        if (_timeProvider == null) return;

        _timeProvider.GetCurrentTime(out int minutes, out int seconds);
        
        if (minutes < 0) return;

        int totalSeconds = minutes * 60 + seconds;
        
        CheckLaneWaveSpawn(totalSeconds, minutes);
        
        CheckJungleSpawn(totalSeconds, minutes);
    }
    
    private void CheckLaneWaveSpawn(int totalSeconds, int minutes)
    {
        if (totalSeconds < 0) return;
        
        if (totalSeconds % _waveIntervalSeconds != 0) return;
        
        if (totalSeconds == _lastWaveSpawnSecond) return;
        _lastWaveSpawnSecond = totalSeconds;
        
        for (int i = 0; i < _laneSpawners.Length; i++)
        {
            if (_laneSpawners[i] != null)
            {
                _laneSpawners[i].SpawnWave(minutes);
            }
        }
    }
    
    private void CheckJungleSpawn(int totalSeconds, int minutes)
    {
        if (totalSeconds < 60) return;
        
        if (totalSeconds % _jungleRespawnSeconds != 0) return;
        
        if (totalSeconds == _lastJungleSpawnSecond) return;
        _lastJungleSpawnSecond = totalSeconds;
        
        for (int i = 0; i < _jungleSpawners.Length; i++)
        {
            if (_jungleSpawners[i] != null)
            {
                _jungleSpawners[i].TrySpawnCamp();
            }
        }
    }
    
    private void PrewarmAllPools()
    {
        if (_laneSpawners != null)
        {
            for (int i = 0; i < _laneSpawners.Length; i++)
            {
                if (_laneSpawners[i] != null)
                    _laneSpawners[i].PrewarmPool();
            }
        }

        if (_jungleSpawners != null)
        {
            for (int i = 0; i < _jungleSpawners.Length; i++)
            {
                if (_jungleSpawners[i] != null)
                    _jungleSpawners[i].PrewarmPool();
            }
        }
    }
}
