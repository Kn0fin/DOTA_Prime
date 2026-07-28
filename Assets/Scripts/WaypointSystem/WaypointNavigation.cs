using UnityEngine;
using WaypointSystem;
using Random = UnityEngine.Random;

public class WaypointNavigation : MonoBehaviour
{
    [SerializeField] private Waypoint _initialWaypoint; // теперь задаётся через инспектор, чтобы не присваивать снаружи

    private LineCreepNavigationController _lineCreepNavigationController;
    private int _direction;
    private Waypoint _currentWaypoint;

    private void Awake()
    {
        _lineCreepNavigationController = GetComponent<LineCreepNavigationController>();
        if (_lineCreepNavigationController == null)
            Debug.LogError("LineCreepNavigationController not found on " + gameObject.name);
    }

    private void Start()
    {
        if (_initialWaypoint != null)
        {
            _currentWaypoint = _initialWaypoint;
            _direction = Mathf.RoundToInt(Random.Range(0f, 1f));
            SetDestinationToCurrentWaypoint();
        }
    }

    private void Update()
    {
        if (_lineCreepNavigationController != null && _lineCreepNavigationController._bIsReachedDestination)
        {
            // Переход к следующему или предыдущему waypoint
            if (_direction == 0)
            {
                if (_currentWaypoint._nextWaypoint != null)
                    _currentWaypoint = _currentWaypoint._nextWaypoint;
                else
                {
                    _currentWaypoint = _currentWaypoint._previousWaypoint;
                    _direction = 1;
                }
            }
            else // _direction == 1
            {
                if (_currentWaypoint._previousWaypoint != null)
                    _currentWaypoint = _currentWaypoint._previousWaypoint;
                else
                {
                    _currentWaypoint = _currentWaypoint._nextWaypoint;
                    _direction = 0;
                }
            }
            SetDestinationToCurrentWaypoint();
        }
    }

    // Метод для установки начальной точки (вызывается из спавнера)
    public void SetInitialWaypoint(Waypoint waypoint)
    {
        _initialWaypoint = waypoint;
        _currentWaypoint = waypoint;
        SetDestinationToCurrentWaypoint();
    }

    // Публичный метод для установки пункта назначения (обёртка над контроллером)
    public void SetDestination(Vector3 position, string name)
    {
        if (_lineCreepNavigationController != null)
            _lineCreepNavigationController.SetDestination(position, name);
    }

    private void SetDestinationToCurrentWaypoint()
    {
        if (_currentWaypoint != null && _lineCreepNavigationController != null)
            _lineCreepNavigationController.SetDestination(_currentWaypoint.GetPosition(), _currentWaypoint.name);
    }

    // Свойство для доступа к текущему waypoint (если нужно)
    public Waypoint CurrentWaypoint => _currentWaypoint;
}