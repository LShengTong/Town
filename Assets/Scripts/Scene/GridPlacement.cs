using UnityEngine;

namespace Town.Placement
{
    [ExecuteAlways, DisallowMultipleComponent]
    public sealed class GridPlacement : MonoBehaviour
    {
        public const float CellSize = 1f;
        public static readonly Vector3 Origin = Vector3.zero;
        [SerializeField] private Vector2Int origin;
        [SerializeField] private Vector2Int size = Vector2Int.one;

        public Vector2Int GridPosition => origin;
        public Vector2Int Size => Vector2Int.Max(size, Vector2Int.one);
        public RectInt Bounds => new(origin, Size);

        private void OnEnable() => ApplyPlacement();

        public void SetGridPosition(Vector2Int position)
        {
            origin = position;
            ApplyPlacement();
        }

        public void SetSize(Vector2Int footprint)
        {
            size = Vector2Int.Max(footprint, Vector2Int.one);
            ApplyPlacement();
        }

        public void ApplyPlacement()
        {
            var half = (Vector2)Size * (CellSize * 0.5f);
            transform.position = GridToWorld(origin) + new Vector3(half.x, 0f, half.y);
        }

        public static Vector3 GridToWorld(Vector2Int position) =>
            Origin + new Vector3(position.x * CellSize, 0f, position.y * CellSize);

        public RectInt.PositionEnumerator GetOccupiedCells() => Bounds.allPositionsWithin;
    }
}
