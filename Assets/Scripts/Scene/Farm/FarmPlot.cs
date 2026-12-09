using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Town.Placement
{
    [RequireComponent(typeof(GridPlacement))]
    public sealed class FarmPlot : MonoBehaviour
    {
        public static readonly Vector2Int Size = Vector2Int.one;
        [SerializeField] private Crop cropPrefab;
        [SerializeField] private Transform cropPoint;
        [SerializeField] GridPlacement placement;
        public IObjectResolver Resolver { get; private set; }
        public Crop CropInstance { get; private set; }
        public bool HasCrop { get; private set; }

        private void Start()
        {
            placement?.SetSize(Size);
        }

        [Inject] public void Construct(IObjectResolver resolver)
        {
            placement = GetComponent<GridPlacement>();
            Resolver = resolver;
        }
        public void SetGridPosition(Vector2Int position) => placement?.SetGridPosition(position);
        public bool CanSow() => !HasCrop && cropPrefab && cropPoint;

        public bool Sow()
        {
            if (!CanSow()) return false;
            if (!CropInstance) CropInstance = Resolver.Instantiate(cropPrefab, cropPoint);
            CropInstance.ResetToSeed();
            HasCrop = true;
            return true;
        }

        public bool CanHarvest() => HasCrop && CropInstance && CropInstance.State == CropState.Mature;
        public bool Harvest()
        {
            if (!CanHarvest() || !CropInstance.Harvest()) return false;
            HasCrop = false;
            return true;
        }
    }
}
