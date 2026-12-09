using System;
using UnityEngine;

namespace Town
{
    [Serializable]
    public sealed class Array2D<T>
    {
        [SerializeField, HideInInspector] private Vector2Int size;
        [SerializeField, HideInInspector] private Column[] cols = Array.Empty<Column>();

        [Serializable]
        private struct Column
        {
            [SerializeField] private T[] items;

            public Column(int height) => items = new T[height];

            public T this[int y]
            {
                get => items[y];
                set => items[y] = value;
            }
        }

        public Vector2Int Size => size;

        public T this[int x, int y]
        {
            get
            {
                ValidateCoordinates(x, y);
                return cols[x][y];
            }
            set
            {
                ValidateCoordinates(x, y);
                cols[x][y] = value;
            }
        }

        public void Set(T[,] array)
        {
            if (array == null) throw new ArgumentNullException(nameof(array));

            size = new Vector2Int(array.GetLength(0), array.GetLength(1));
            cols = new Column[size.x];
            int lowerX = array.GetLowerBound(0);
            int lowerY = array.GetLowerBound(1);
            for (int x = 0; x < size.x; x++)
            {
                cols[x] = new Column(size.y);
                for (int y = 0; y < size.y; y++)
                    cols[x][y] = array[x + lowerX, y + lowerY];
            }
        }

        private void ValidateCoordinates(int x, int y)
        {
            if (x < 0 || x >= size.x) throw new ArgumentOutOfRangeException(nameof(x));
            if (y < 0 || y >= size.y) throw new ArgumentOutOfRangeException(nameof(y));
        }
    }
}
