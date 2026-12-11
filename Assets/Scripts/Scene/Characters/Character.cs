using Town.Placement;
using UnityEngine;

namespace Town.Characters
{
    public enum CharacterWork { None, Farming, Research, Rest }

    public sealed class Character : MonoBehaviour
    {
        private const int InitialFood = 6;
        private const float InitialHappiness = 70;
        private const int DailyFoodConsumption = 3;
        private const int FoodReserveDaysToRest = 3;
        private const float WorkHappinessCost = 8;
        private const float RestHappinessGain = 16;
        private const float LeaveHappinessThreshold = 15;
        private const float HappinessLossPerMissingFood = 3;
        private const float HappinessLossPerUnpaidFood = 2;

        [SerializeField] private Farm assignedFarm;
        [SerializeField] private House assignedHouse;

        public CharacterWork CurrentWork { get; private set; }
        public float FarmingSpecialization { get; internal set; } = 1f;
        public float ResearchSpecialization { get; internal set; } = 1f;
        public int FoodAmount { get; private set; } = InitialFood;
        public float Happiness { get; private set; } = InitialHappiness;
        public bool HasLeft { get; private set; }
        public event System.Action<Character> Departed;

        private int farmingFood;
        private bool admittedToResearch;
        public Farm GetFarm() => assignedFarm;
        public House GetHouse() => assignedHouse;

        public int GetFarmingFood() =>
            assignedFarm ? Mathf.FloorToInt(assignedFarm.FoodYield * FarmingSpecialization) : 0;

        public CharacterWork GetWorkPreference(int researchFood)
        {
            if (HasEnoughFoodToRest()) return CharacterWork.Rest;
            if (researchFood > 0 && (!assignedFarm || researchFood > GetFarmingFood()))
                return CharacterWork.Research;
            return assignedFarm ? CharacterWork.Farming : CharacterWork.Rest;
        }

        public void SetResearchAdmission(bool admitted) => admittedToResearch = admitted;

        private bool HasEnoughFoodToRest() =>
            FoodAmount >= DailyFoodConsumption * FoodReserveDaysToRest;

        public void StartWork(ResearchInstitute institute)
        {
            if (HasLeft) return;
            if (admittedToResearch) CurrentWork = CharacterWork.Research;
            else if (HasEnoughFoodToRest() || !assignedFarm) CurrentWork = CharacterWork.Rest;
            else CurrentWork = CharacterWork.Farming;

            farmingFood = CurrentWork == CharacterWork.Farming ? GetFarmingFood() : 0;
            Transform destination = CurrentWork switch
            {
                CharacterWork.Farming when assignedFarm => assignedFarm.transform,
                CharacterWork.Research when institute => institute.transform,
                CharacterWork.Rest when assignedHouse => assignedHouse.transform,
                _ => null
            };
            if (destination) transform.position = destination.position;
        }

        public void FinishDayWork(int researchFood)
        {
            if (HasLeft) return;

            float happinessChange = 0;
            switch (CurrentWork)
            {
                case CharacterWork.Farming:
                    FoodAmount += farmingFood;
                    happinessChange = -WorkHappinessCost;
                    break;
                case CharacterWork.Research:
                    FoodAmount += researchFood;
                    happinessChange = -WorkHappinessCost;
                    break;
                case CharacterWork.Rest:
                    happinessChange = RestHappinessGain;
                    break;
            }
            CurrentWork = CharacterWork.None;
            ChangeHappiness(happinessChange);
            if (HasLeft) return;

            int missingFood = DailyFoodConsumption - TakeFood(DailyFoodConsumption);
            ChangeHappiness(-missingFood * HappinessLossPerMissingFood);
        }

        public int EstimateTaxPayment(int tax, int reservedResearchFood)
        {
            int workFood = CurrentWork switch
            {
                CharacterWork.Farming => farmingFood,
                CharacterWork.Research => reservedResearchFood,
                _ => 0
            };
            long foodAfterConsumption = (long)FoodAmount + workFood - DailyFoodConsumption;
            float happinessAfterWork = Mathf.Clamp(Happiness + (CurrentWork switch
            {
                CharacterWork.Farming or CharacterWork.Research => -WorkHappinessCost,
                CharacterWork.Rest => RestHappinessGain,
                _ => 0
            }), 0, 100);
            if (happinessAfterWork < LeaveHappinessThreshold || foodAfterConsumption <= 0) return 0;
            return (int)System.Math.Min(tax, foodAfterConsumption);
        }

        public int TakeFood(int amount)
        {
            int taken = Mathf.Min(FoodAmount, amount);
            FoodAmount -= taken;
            return taken;
        }

        public void ApplyTaxPenalty(int unpaidFood) =>
            ChangeHappiness(-unpaidFood * HappinessLossPerUnpaidFood);

        private void ChangeHappiness(float delta)
        {
            if (HasLeft) return;
            Happiness = Mathf.Clamp(Happiness + delta, 0, 100);
            if (Happiness >= LeaveHappinessThreshold) return;

            HasLeft = true;
            CurrentWork = CharacterWork.None;
            Departed?.Invoke(this);
            gameObject.SetActive(false);
        }
    }
}
