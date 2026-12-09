using UnityEngine;

namespace Town.Placement
{
    [RequireComponent(typeof(GridPlacement)), DisallowMultipleComponent]
    public sealed class House : MonoBehaviour
    {
        public GridPlacement Placement => GetComponent<GridPlacement>();
        public RectInt.PositionEnumerator GetOccupiedCells() => Placement.GetOccupiedCells();
    }
}
