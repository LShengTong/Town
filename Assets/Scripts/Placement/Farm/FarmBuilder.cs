using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using System.Linq;
#endif

namespace Town.Placement
{
    [ExecuteAlways, RequireComponent(typeof(Farm)), DisallowMultipleComponent]
    public sealed class FarmBuilder : MonoBehaviour
    {
#if UNITY_EDITOR
        public Farm farm;
        [Tooltip("Width and height in tiles.")]
        public Vector2Int size = Vector2Int.one;
        [Min(0.01f), Tooltip("Tile edge length in metres.")]
        public float tileSize = 4f;
        public FarmCell cellPrefab;

        private void Reset() => farm = GetComponent<Farm>();

        private void OnValidate()
        {
            size = Vector2Int.Max(Vector2Int.one, size);
            RequestRebuild();
        }

        private void RequestRebuild()
        {
            EditorApplication.delayCall -= Rebuild;
            EditorApplication.delayCall += Rebuild;
        }

        private void OnDisable()
        {
            EditorApplication.delayCall -= Rebuild;
        }

        public void Rebuild()
        {
            if (!this || !isActiveAndEnabled || EditorApplication.isPlayingOrWillChangePlaymode ||
                EditorUtility.IsPersistent(this) || !gameObject.scene.IsValid()) return;
            if (!farm || EditorUtility.IsPersistent(farm) || !farm.gameObject.scene.IsValid()) return;
            int count = size.x * size.y;
            var cells = farm.Cells.Where(cell => cell && cell.GetComponentInParent<Farm>() == farm).ToList();
            if (cells.Count < count && (!cellPrefab || !PrefabUtility.IsPartOfPrefabAsset(cellPrefab))) return;

            while (cells.Count > count)
            {
                int last = cells.Count - 1;
                DestroyImmediate(cells[last].gameObject);
                cells.RemoveAt(last);
            }
            while (cells.Count < count)
            {
                var cell = (FarmCell)PrefabUtility.InstantiatePrefab(cellPrefab, farm.transform);
                cells.Add(cell);
            }

            for (int i = 0; i < cells.Count; i++)
            {
                var cell = cells[i];
                int x = i % size.x;
                int y = i / size.x;
                if (cell.transform.parent != farm.transform)
                    cell.transform.SetParent(farm.transform, true);

                var position = new Vector3((x + 0.5f) * tileSize, 0.015f, (y + 0.5f) * tileSize);
                var source = PrefabUtility.GetCorrespondingObjectFromSource(cell);
                var scale = (source ? source.transform.localScale : Vector3.one) * tileSize;
                if (cell.transform.localPosition != position || cell.transform.localScale != scale)
                {
                    cell.transform.localPosition = position;
                    cell.transform.localScale = scale;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(cell.transform);
                }
                string cellName = $"Farm ({x}, {y})";
                if (cell.name != cellName)
                {
                    cell.name = cellName;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(cell.gameObject);
                }
            }
            if (farm.Cells.SequenceEqual(cells)) return;
            farm.SetCells(cells.ToArray());
            EditorUtility.SetDirty(farm);
            if (PrefabUtility.IsPartOfPrefabInstance(farm))
                PrefabUtility.RecordPrefabInstancePropertyModifications(farm);
        }
#endif
    }
}
