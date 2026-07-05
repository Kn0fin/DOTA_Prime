using UnityEditor;
using UnityEngine;
using WaypointSystem;

namespace WaypointSystem.Editor
{
    public class WaypointManagerEditor : EditorWindow
    {
        [MenuItem("Tools/Waypoint")]

        public static void Open()
        {
            GetWindow<WaypointManagerEditor>(); 
        }

        public Transform waypointRoot;

        private void OnGUI()
        {
            SerializedObject obj = new SerializedObject(this);
            EditorGUILayout.PropertyField(obj.FindProperty("waypointRoot"));

            if (!waypointRoot)
            {
                EditorGUILayout.HelpBox("Waypoint is missing", MessageType.Warning);
            }
            else
            {
                EditorGUILayout.BeginVertical("box");
                DrawButtons();
                EditorGUILayout.EndVertical();
            }
            obj.ApplyModifiedProperties();
        }

        private void DrawButtons()
        {
            if (GUILayout.Button("Create Waypoint"))
                CreateWaypoint();
            
            if(GUILayout.Button("Delete Waypoint"))
                DeleteButton();
        }

        private void CreateWaypoint()
        {
            GameObject waypointObject = new GameObject(
                "Waypoint" + waypointRoot.childCount,
                typeof(Waypoint));
            
            waypointObject.transform.SetParent(waypointRoot, false);
            
            Waypoint waypoint = waypointObject.GetComponent<Waypoint>();
            if (waypointRoot.childCount > 1)
            {
                waypoint._previousWaypoint = waypointRoot.GetChild(waypointRoot.childCount - 2).GetComponent<Waypoint>();
                waypoint._previousWaypoint._nextWaypoint = waypoint;
                
                waypoint.transform.position = waypoint._previousWaypoint.transform.position;
                waypoint.transform.forward = waypoint._previousWaypoint.transform.forward;
            }
            Selection.activeGameObject = waypointObject.gameObject;
            RenameWaypoint();
        }

        private void DeleteButton()
        {
            Waypoint selectedWaypoint = Selection.activeGameObject.GetComponent<Waypoint>();

            if (selectedWaypoint._nextWaypoint)
            {
                selectedWaypoint._nextWaypoint._previousWaypoint = selectedWaypoint._previousWaypoint;
            }

            if (selectedWaypoint._previousWaypoint)
            {
                selectedWaypoint._previousWaypoint._nextWaypoint = selectedWaypoint._nextWaypoint;
                Selection.activeGameObject = selectedWaypoint._previousWaypoint.gameObject;
            }
            DestroyImmediate(selectedWaypoint.gameObject); 
            RenameWaypoint();
        }

        private void RenameWaypoint()
        {
            for (int i = 0; i < waypointRoot.childCount; i++)
            {
                waypointRoot.GetChild(i).name = "Waypoint" + i;
            }
        }
    }
}