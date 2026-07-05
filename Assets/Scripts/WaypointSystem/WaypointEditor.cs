using UnityEditor;
using UnityEngine;
using WaypointSystem;

namespace WaypointSystem.Editor
{
    [InitializeOnLoad]
    public class WaypointEditor : MonoBehaviour
    {
        [DrawGizmo(GizmoType.NonSelected | GizmoType.Selected | GizmoType.Pickable)]
        public static void DrawGizmo(Waypoint waypoint, GizmoType gizmoType)
        {
            if ((gizmoType & GizmoType.Selected) != 0)  
            {
                Gizmos.color = Color.white;   
            }
            else
            {
                Gizmos.color = Color.lightCoral;
            }
            Gizmos.DrawSphere(waypoint.transform.position, 0.1f);
            
            Gizmos.color = Color.white;
            Gizmos.DrawLine(waypoint.transform.position + (waypoint.transform.right * waypoint._wigth / 2),
                waypoint.transform.position - (waypoint.transform.right * waypoint._wigth / 2));

            if (waypoint._previousWaypoint)
            {
                Gizmos.color = Color.red;
                Vector3 offset = waypoint.transform.right * waypoint._previousWaypoint._wigth / 2;
                Vector3 offsetTo = waypoint._previousWaypoint.transform.right * waypoint._previousWaypoint._wigth / 2;
                
                Gizmos.DrawLine(waypoint.transform.position + offset, 
                    waypoint._previousWaypoint.transform.position + offsetTo);
            }

            if (waypoint._nextWaypoint)
            {
                Gizmos.color = Color.limeGreen;
                Vector3 offset = waypoint.transform.right * -waypoint._nextWaypoint._wigth / 2;
                Vector3 offsetTo = waypoint._nextWaypoint.transform.right * -waypoint._nextWaypoint._wigth / 2;
                
                Gizmos.DrawLine(waypoint.transform.position + offset,
                    waypoint._nextWaypoint.transform.position + offsetTo);
            }
        }
    }
}