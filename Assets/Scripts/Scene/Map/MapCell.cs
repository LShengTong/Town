using Town.Placement;
using UnityEngine;

namespace Town.Map
{
    public enum MapCellType { Land, River }

    [RequireComponent(typeof(MeshRenderer), typeof(GridPlacement))]
    public sealed class MapCell : MonoBehaviour
    {
        public static readonly Vector2Int Size = new(10, 10);
        [SerializeField] private MapCellType type;
        [SerializeField] private Renderer terrainRenderer;
        [SerializeField] private Material landMaterial;
        [SerializeField] private Material riverMaterial;
        [SerializeField] private GridPlacement placement;

        public MapCellType Type => type;

        private void OnEnable()
        {
            placement = GetComponent<GridPlacement>();
            placement.SetSize(Size);
            RefreshMaterial();
        }

        private void OnValidate() => RefreshMaterial();

        public void SetGridPosition(Vector2Int position) => placement?.SetGridPosition(position);

        private void RefreshMaterial()
        {
            if (!terrainRenderer) return;
            terrainRenderer.sharedMaterial = type == MapCellType.River ? riverMaterial : landMaterial;
        }
    }
}
