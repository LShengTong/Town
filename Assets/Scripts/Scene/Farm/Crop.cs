using UnityEngine;
using VContainer;

namespace Town.Placement
{
    public enum CropState { Seed, Growing, Mature }

    public sealed class Crop : MonoBehaviour
    {
        [SerializeField] private GameClock clock;
        [SerializeField, Min(0f)] private double hoursToMature = 2400;
        [SerializeField] private GameObject seedling;
        [SerializeField] private GameObject mature;
        private bool planted;
        public GameClock Clock => clock;
        public double HoursToMature => hoursToMature;
        public GameObject SeedlingVisual => seedling;
        public GameObject MatureVisual => mature;
        public CropState State { get; private set; }
        public double SownAtHour { get; private set; }

        [Inject]
        public void Construct(GameClock gameClock)
        {
            if (!clock) clock = gameClock;
        }

        public void ResetToSeed()
        {
            planted = true;
            SownAtHour = clock.GetElapsedHours();
            State = CropState.Seed;
            RefreshVisuals();
        }

        public bool Harvest()
        {
            if (!planted || State != CropState.Mature) return false;
            planted = false;
            RefreshVisuals();
            return true;
        }

        private void Update() => UpdateGrowth();

        private void UpdateGrowth()
        {
            if (!planted || !clock || State == CropState.Mature) return;
            double age = clock.GetElapsedHours() - SownAtHour;
            if (age >= hoursToMature) SetMature(true);
            else if (age > 0) State = CropState.Growing;
        }

        private void SetMature(bool isMature)
        {
            if (!isMature && clock) SownAtHour = clock.GetElapsedHours();
            State = isMature ? CropState.Mature : CropState.Growing;
            RefreshVisuals();
        }

        private void RefreshVisuals()
        {
            if (seedling) seedling.SetActive(planted && State != CropState.Mature);
            if (mature) mature.SetActive(planted && State == CropState.Mature);
        }
    }
}
