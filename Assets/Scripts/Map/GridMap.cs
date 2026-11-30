using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using System.IO;
using System.Collections.Generic;
#endif

namespace Town.Map
{
    [DisallowMultipleComponent]
    public sealed class GridMap : MonoBehaviour
    {
        [Min(1)] public int width = 20;
        [Min(1)] public int height = 20;
        public const float CellSize = 10f;
        [Range(0, 0.2f)] public float gap = 0.025f;
        public CellType defaultType = CellType.Land;
        public CellTypeCatalog catalog;
        public Material surfaceMaterial;
        [Tooltip("Shared prefab for every cell. The root must have a MapCell component; use a unit-sized surface centered at the origin.")]
        public MapCell cellPrefab;
        public MapCell[] Cells => GetComponentsInChildren<MapCell>(true);

#if UNITY_EDITOR
        private bool refreshing;
        private bool hasAppliedSettings;
        private int appliedSettings;
        private int SettingsHash() => System.HashCode.Combine(width, height, CellSize, gap,
            defaultType, catalog, surfaceMaterial, cellPrefab);
        private void OnValidate()
        {
            UnityEditor.EditorApplication.delayCall -= ApplyDeferred;
            UnityEditor.EditorApplication.delayCall += ApplyDeferred;
        }
        private void OnDisable()
        {
            UnityEditor.EditorApplication.delayCall -= ApplyDeferred;
        }
        private void ApplyDeferred()
        {
            if (!this || !isActiveAndEnabled || UnityEditor.EditorUtility.IsPersistent(this)) return;
            if (refreshing || (hasAppliedSettings && appliedSettings == SettingsHash())) return;
            refreshing = true;
            try
            {
                if (cellPrefab) Generate();
                appliedSettings = SettingsHash();
                hasAppliedSettings = true;
            }
            finally { refreshing = false; }

        }
        [ContextMenu("Generate / Update Grid")]
        public void Generate()
        {
            if (!cellPrefab) return;
            if (!PrefabUtility.IsPartOfPrefabAsset(cellPrefab) || cellPrefab.transform.parent)
            {
                Debug.LogError("Cell Prefab must be a prefab asset with MapCell on its root.", this);
                return;
            }
            var cells = new Dictionary<Vector2Int, MapCell>();
            foreach (var existing in Cells)
            {
                var p = existing.Coordinates;
                if (p.x < 0 || p.y < 0 || p.x >= Mathf.Max(1, width) || p.y >= Mathf.Max(1, height))
                    Undo.DestroyObjectImmediate(existing.gameObject);
                else cells[p] = existing;
            }
            for (int z = 0; z < Mathf.Max(1, height); z++)
            for (int x = 0; x < Mathf.Max(1, width); x++)
            {
                var position = new Vector2Int(x, z);
                cells.TryGetValue(position, out var cell);
                var type = cell ? cell.Type : defaultType;
                if (cell && PrefabUtility.GetCorrespondingObjectFromSource(cell) != cellPrefab)
                {
                    Undo.DestroyObjectImmediate(cell.gameObject);
                    cell = null;
                }
                if (!cell)
                {
                    cell = (MapCell)PrefabUtility.InstantiatePrefab(cellPrefab, transform);
                    Undo.RegisterCreatedObjectUndo(cell.gameObject, "Create Cell");
                }
                Undo.RecordObject(cell, "Update Cell");
                Undo.RecordObject(cell.transform, "Position Cell");
                cell.name = $"Cell ({x}, {z})";
                cell.transform.localPosition = new Vector3((x + 0.5f) * CellSize, 0, (z + 0.5f) * CellSize);
                cell.transform.localRotation = cellPrefab.transform.localRotation;
                cell.transform.localScale = cellPrefab.transform.localScale * Mathf.Max(0.001f, CellSize * (1 - gap));
                cell.Initialize(position, type, catalog);
                PrefabUtility.RecordPrefabInstancePropertyModifications(cell);
                PrefabUtility.RecordPrefabInstancePropertyModifications(cell.transform);
                EditorUtility.SetDirty(cell);
            }
        }
#endif

        public MapCell GetCell(int x, int z)
        {
            foreach (var cell in Cells)
                if (cell.Coordinates == new Vector2Int(x, z)) return cell;
            return null;
        }
    }
}
