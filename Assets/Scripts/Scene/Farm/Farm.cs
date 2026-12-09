using System.Collections.Generic;
using Town.Map;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Town.Placement
{
    public sealed class Farm : MonoBehaviour
    {
        [SerializeField] private FarmPlot plotPrefab;
        private readonly Dictionary<Vector2Int, FarmPlot> plots = new();
        private IObjectResolver resolver;
        public IReadOnlyDictionary<Vector2Int, FarmPlot> Plots => plots;

        [Inject]
        public void Construct(IObjectResolver resolver)
        {
            this.resolver = resolver;
        }

        public bool TryCultivateAt(Vector2Int position, out FarmPlot plot)
        {
            plot = null;
            if (!plotPrefab || resolver == null || (plots.TryGetValue(position, out var existing) && existing)) return false;

            plot = resolver.Instantiate(plotPrefab, transform);
            plot.SetGridPosition(position);
            plots[position] = plot;
            return true;
        }
    }
}