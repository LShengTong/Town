using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Town.Placement
{
    [DisallowMultipleComponent]
    public sealed class Farm : MonoBehaviour
    {
        [SerializeField, HideInInspector] private FarmCell[] cells = System.Array.Empty<FarmCell>();

        public IReadOnlyList<FarmCell> Cells => cells;

#if UNITY_EDITOR
        public void SetCells(FarmCell[] cells)
        {
            this.cells = cells.ToArray();
        }
#endif
    }
}
