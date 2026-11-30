using UnityEditor;
using UnityEngine;

namespace Town.Map.Editor
{
    public static class GridMapEditor
    {
        [MenuItem("GameObject/Town/Grid Map", false, 10)]
        private static void CreateMap()
        {
            var root = new GameObject("Grid Map");
            Undo.RegisterCreatedObjectUndo(root, "Create Grid Map");
            root.AddComponent<GridMap>();
            Selection.activeGameObject = root;
        }
    }
}