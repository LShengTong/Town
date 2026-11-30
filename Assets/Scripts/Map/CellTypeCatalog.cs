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
            public Texture2D image;
        }

        [SerializeField] private Entry[] entries = Array.Empty<Entry>();
        public Texture2D GetImage(CellType type)
        {
            foreach (var entry in entries)
                if (entry.type == type) return entry.image;
            return null;
        }
    }
}
