using System;
using UnityEngine;
using WaypointSystem;
using Random = UnityEngine.Random;

public class WaypointNavigation : MonoBehaviour
{
    public Waypoint _currentWaypoint;

    private LineCreepNavigationController _lineCreepNavigationController;
    private int _direction;

    private void Awake()
    {
        if (!_lineCreepNavigationController)
        {
            _lineCreepNavigationController = GetComponent<LineCreepNavigationController>();
        }
    }

    private void Start()
    {
        _direction = Mathf.RoundToInt(Random.Range(0f, 1f));
        _lineCreepNavigationController.SetDestination(_currentWaypoint.GetPosition(), _currentWaypoint.name);
    }

    private void Update()
    {
        if (_lineCreepNavigationController._bIsReachedDestination)
        {
            if (_direction == 0)
            {
                if (_currentWaypoint._nextWaypoint)
                {
                    _currentWaypoint = _currentWaypoint._nextWaypoint;   
                }
                else
                {
                    _currentWaypoint = _currentWaypoint._previousWaypoint;
                    _direction = 1;
                }
            }
            else if(_direction == 1)
            {
                if (_currentWaypoint._previousWaypoint)
                {
                    _currentWaypoint = _currentWaypoint._previousWaypoint;
                }
                else
                {
                    _currentWaypoint = _currentWaypoint._nextWaypoint;
                    _direction = 0;
                }
            }
            _lineCreepNavigationController.SetDestination(_currentWaypoint.GetPosition(), _currentWaypoint.name);
            
        }
    }
    
}
