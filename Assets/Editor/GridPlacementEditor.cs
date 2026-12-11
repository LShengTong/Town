using Town.Map;
using Town.Placement;
using UnityEditor;
using UnityEngine;

namespace Town.Editor
{
    [CustomEditor(typeof(GridPlacement))]
    public sealed class GridPlacementEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            var placement = (GridPlacement)target;
            serializedObject.Update();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("origin"), new GUIContent("Grid Position"));
            using (new EditorGUI.DisabledScope(placement.GetComponent<MapCell>() || placement.GetComponent<Farm>() ||
                placement.GetComponent<House>() || placement.GetComponent<ResearchInstitute>()))
                EditorGUILayout.PropertyField(serializedObject.FindProperty("size"));
            if (!serializedObject.ApplyModifiedProperties()) return;
            Undo.RecordObject(placement.transform, "Apply Grid Placement");
            placement.ApplyPlacement();
            PrefabUtility.RecordPrefabInstancePropertyModifications(placement.transform);
        }
    }
}
