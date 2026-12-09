using System;
using UnityEngine;

namespace Town
{
    [Serializable]
    public sealed class SerializableGrid<T>
    {
        [SerializeField] private Vector2Int size;
        [SerializeField] private T[] items;
        public Vector2Int Size => size;

        public SerializableGrid(Vector2Int size)
        {
            if (size.x <= 0 || size.y <= 0) throw new ArgumentOutOfRangeException(nameof(size));
            this.size = size;
            items = new T[checked(size.x * size.y)];
        }

        public T this[int x, int y]
        {
            get => items[ToIndex(x, y)];
            set => items[ToIndex(x, y)] = value;
        }

        public bool Contains(Vector2Int position) =>
            position.x >= 0 && position.y >= 0 && position.x < size.x && position.y < size.y;

        public bool TryGet(Vector2Int position, out T value)
        {
            value = default;
            if (!Contains(position) || items == null) return false;
            value = this[position.x, position.y];
            return true;
        }

        private int ToIndex(int x, int y)
        {
            if (!Contains(new Vector2Int(x, y))) throw new ArgumentOutOfRangeException();
            return y * size.x + x;
        }
    }
}
