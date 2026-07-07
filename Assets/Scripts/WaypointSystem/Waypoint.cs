using UnityEngine;

namespace WaypointSystem
{
    public class Waypoint : MonoBehaviour
    {
        public Waypoint _previousWaypoint;
        public Waypoint _nextWaypoint;

        [Range(0, 5)]
        [SerializeField] internal float _width = 1f;
        
        public Vector3 GetPosition()
        {
            Vector3 minBound = transform.position + transform.right * _width / 2;
            Vector3 maxBound = transform.position - transform.right * _width / 2; 
        
            return Vector3.Lerp(minBound, maxBound, Random.Range(0f, 1f));
        }
    } 
}

