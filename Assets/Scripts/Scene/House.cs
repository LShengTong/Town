using UnityEngine;

namespace Town.Placement
{
    [ExecuteAlways, RequireComponent(typeof(GridPlacement)), DisallowMultipleComponent]
    public sealed class House : MonoBehaviour
    {
        private static readonly Vector2Int size = new(6, 6);
        public GridPlacement Placement => GetComponent<GridPlacement>();
        private void OnEnable() => Placement.SetSize(size);
        public RectInt.PositionEnumerator GetOccupiedCells() => Placement.GetOccupiedCells();
    }
}
