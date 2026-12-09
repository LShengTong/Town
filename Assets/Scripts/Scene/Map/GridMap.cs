using Town.Placement;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

namespace Town.Map
{
    [DisallowMultipleComponent]
    public sealed class GridMap : MonoBehaviour
    {
        [SerializeField] private Vector2Int size = new(10, 10);
        [SerializeField] private MapCell cellPrefab;
        [SerializeField, HideInInspector] private SerializableGrid<MapCell> cells;

        public MapCellType? GetType(Vector2Int position)
        {
            if (position.x < 0 || position.y < 0) return null;
            var index = new Vector2Int(position.x / MapCell.Size.x, position.y / MapCell.Size.y);
            return TryGetCell(index, out var cell) ? cell.Type : null;
        }

        private bool TryGetCell(Vector2Int index, out MapCell cell)
        {
            cell = null;
            return cells != null && cells.TryGet(index, out cell) && cell;
        }

        public Vector2Int GetGeneratedGridSize() =>
            cells == null ? Vector2Int.zero : Vector2Int.Scale(cells.Size, MapCell.Size);

#if UNITY_EDITOR
        [ContextMenu("Generate Map")]
        private void Generate()
        {
            if (!cellPrefab || !PrefabUtility.IsPartOfPrefabAsset(cellPrefab) ||
                EditorUtility.IsPersistent(this) || size.x < 1 || size.y < 1) return;

            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Generate Map");
            Undo.RegisterFullObjectHierarchyUndo(gameObject, "Generate Map");
            var grid = new SerializableGrid<MapCell>(size);
            if (cells != null)
            {
                foreach (var index in new RectInt(Vector2Int.zero, cells.Size).allPositionsWithin)
                {
                    if (!cells.TryGet(index, out var old) || !old) continue;
                    if (grid.Contains(index))
                        grid[index.x, index.y] = old;
                    else
                        Undo.DestroyObjectImmediate(old.gameObject);
                }
            }

            foreach (var index in new RectInt(Vector2Int.zero, size).allPositionsWithin)
            {
                var cell = grid[index.x, index.y];
                if (cell && PrefabUtility.GetCorrespondingObjectFromSource(cell) != cellPrefab)
                {
                    Undo.DestroyObjectImmediate(cell.gameObject);
                    cell = null;
                }
                if (!cell)
                {
                    var root = (GameObject)PrefabUtility.InstantiatePrefab(cellPrefab.gameObject, transform);
                    Undo.RegisterCreatedObjectUndo(root, "Generate Map");
                    cell = root.GetComponent<MapCell>();
                }
                cell.name = $"Cell ({index.x}, {index.y})";
                cell.SetGridPosition(Vector2Int.Scale(index, MapCell.Size));
                cell.transform.localScale = Vector3.Scale(cellPrefab.transform.localScale,
                    new Vector3(MapCell.Size.x, MapCell.Size.y, 1));
                grid[index.x, index.y] = cell;
            }

            cells = grid;
            PrefabUtility.RecordPrefabInstancePropertyModifications(this);
            EditorUtility.SetDirty(this);
            Undo.CollapseUndoOperations(group);
        }
#endif
    }
}
