using UnityEngine;

namespace Town.Placement
{
    [ExecuteAlways, RequireComponent(typeof(GridPlacement))]
    public sealed class Farm : MonoBehaviour
    {
        private static readonly Vector2Int size = new(6, 6);
        private const int BaseFoodYield = 8;

        public GridPlacement Placement => GetComponent<GridPlacement>();
        public int FoodYield => BaseFoodYield;

        private void OnEnable() => Placement.SetSize(size);

        public RectInt.PositionEnumerator GetOccupiedCells() => Placement.GetOccupiedCells();
    }
}
