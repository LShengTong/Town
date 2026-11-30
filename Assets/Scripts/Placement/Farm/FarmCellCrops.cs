using UnityEngine;

namespace Town.Placement
{
    [DisallowMultipleComponent]
    public sealed class FarmCellCrops : MonoBehaviour
    {
        [Range(0, 1), SerializeField] private float sowProgress;
        [Range(0, 1), SerializeField] private float growth;
        private FarmCell cell;
        [SerializeField] private Crop[] plants = System.Array.Empty<Crop>();
        public bool IsMature => growth >= 1;

        private void Awake()
        {
            cell = GetComponentInParent<FarmCell>();
            RefreshModels();
        }

        private void Update()
        {
            if (!cell || sowProgress < 1f || IsMature) return;
            growth = Mathf.Clamp01(growth + cell.Settings.DeltaMinutes / Mathf.Max(0.01f, cell.Settings.growthMinutes));
            if (IsMature) RefreshModels();
        }

        public bool Sow(float minutes)
        {
            sowProgress = Mathf.Clamp01(sowProgress + minutes / Mathf.Max(0.01f, cell.Settings.sowingMinutes));
            return sowProgress >= 1f;
        }

        public void ResetForSowing()
        {
            sowProgress = 0;
            growth = 0;
            RefreshModels();
        }

        private void RefreshModels()
        {
            foreach (var plant in plants)
                if (plant) plant.SetMature(IsMature);
        }
    }
}
