using UnityEngine;

namespace Town.Map
{
    [ExecuteAlways, DisallowMultipleComponent, RequireComponent(typeof(MeshRenderer))]
    public sealed class MapCell : MonoBehaviour
    {
        [SerializeField] private Vector2Int coordinates;
        [SerializeField] private CellType type;
        [SerializeField] private CellTypeCatalog catalog;
        private MaterialPropertyBlock properties;
        public Vector2Int Coordinates => coordinates;
        public CellType Type { get => type; set { type = value; Refresh(); } }

        public void Initialize(Vector2Int position, CellType initialType, CellTypeCatalog images)
        {
            coordinates = position;
            type = initialType;
            catalog = images;
            Refresh();
        }

        private void OnEnable() => Refresh();
        private void OnValidate() => Refresh();
        // Also reflects edits to the shared catalog while editing the scene.
        private void Update() => Refresh();

        public void Refresh()
        {
            var renderer = GetComponent<MeshRenderer>();
            if (!renderer) return;
            properties ??= new MaterialPropertyBlock();
            properties.Clear();
            var texture = catalog ? catalog.GetImage(type) : null;
            properties.SetTexture("_BaseMap", texture ? texture : Texture2D.whiteTexture);
            properties.SetTexture("_MainTex", texture ? texture : Texture2D.whiteTexture);
            var color = texture ? Color.white : type == CellType.Water
                ? new Color(0.15f, 0.55f, 0.8f) : new Color(0.45f, 0.65f, 0.25f);
            properties.SetColor("_BaseColor", color);
            properties.SetColor("_Color", color);
            renderer.SetPropertyBlock(properties);
        }
    }
}
