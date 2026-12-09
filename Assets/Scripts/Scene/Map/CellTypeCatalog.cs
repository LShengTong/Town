using System;
using UnityEngine;

namespace Town.Map
{
    [CreateAssetMenu(menuName = "Town/Cell Type Catalog")]
    public sealed class CellTypeCatalog : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            public CellType type;
            public Material material;
        }

        [SerializeField] private Entry[] entries = Array.Empty<Entry>();
        public Material GetMaterial(CellType type)
        {
            foreach (var entry in entries)
                if (entry.type == type) return entry.material;
            return null;
        }
    }
}
