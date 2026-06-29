using UnityEngine;

namespace WaypointSystem.Point
{
    public class Waypoint : MonoBehaviour
    {
        [SerializeField] internal Waypoint _previousWaypoint;
        [SerializeField] internal Waypoint _nextWaypoint;

        [Range(0, 5)]
        [SerializeField] internal float _wigth = 1f;
        
        public Vector3 GetPosition()
        {
            Vector3 minBound = transform.position + transform.right * _wigth / 2;
            Vector3 maxBound = transform.position - transform.right * _wigth / 2; 
        
            return Vector3.Lerp(minBound, maxBound, Random.Range(0f, 1f));
        }
    } 
}

