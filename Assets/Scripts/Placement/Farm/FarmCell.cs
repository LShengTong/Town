using UnityEngine;

namespace Town.Placement
{
    [DisallowMultipleComponent]
    public sealed class FarmCell : MonoBehaviour
    {
        [SerializeField] private TownSimulationSettings settings;
        public TownSimulationSettings Settings => settings;
        public FarmCellCrops cropPrefab;
        [field: SerializeField] public FarmCellCrops crop { get; private set; }
        public bool HasCrop() => crop && crop.gameObject.activeSelf;
        public FarmCellCrops GetCrop() => HasCrop() ? crop : null;

        public bool Sow()
        {
            if (HasCrop()) return true;
            if (!crop)
            {
                if (!cropPrefab) return false;
                crop = Instantiate(cropPrefab, transform, false);
                crop.transform.localRotation = Quaternion.Inverse(transform.localRotation);
                var scale = transform.localScale;
                crop.transform.localScale = new Vector3(1f / scale.x, 1f / scale.y, 1f / scale.z);
                crop.gameObject.SetActive(false);
                crop.ResetForSowing();
            }
            if (!crop.Sow(settings.DeltaMinutes)) return false;
            crop.gameObject.SetActive(true);
            return true;
        }

        public bool Harvest()
        {
            if (!HasCrop() || !crop.IsMature) return false;
            crop.gameObject.SetActive(false);
            crop.ResetForSowing();
            return true;
        }
    }
}
