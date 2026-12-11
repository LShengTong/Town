using UnityEngine;

using System.Linq;

namespace Town
{
    public sealed class Player : MonoBehaviour
    {
        private const int InitialFood = 30;
        [SerializeField] private PersonRegistry personRegistry;
        [SerializeField, Min(0)] private int foodTax = 2;
        [SerializeField, Min(0)] private int researchBudget = 7;
        public int FoodAmount { get; private set; } = InitialFood;
        public int FoodTax
        {
            get => foodTax;
            set => foodTax = Mathf.Max(0, value);
        }

        public int ResearchBudget
        {
            get => researchBudget;
            set => researchBudget = Mathf.Max(0, value);
        }

        public int PayResearchFood(int reservedFood)
        {
            int paid = Mathf.Min(FoodAmount, reservedFood);
            FoodAmount -= paid;
            return paid;
        }

        public void SettleDailyTax()
        {
            foreach (var person in personRegistry.Persons.ToArray())
            {
                if (!person || person.HasLeft) continue;
                int paid = person.TakeFood(FoodTax);
                FoodAmount += paid;
                person.ApplyTaxPenalty(FoodTax - paid);
            }
        }
    }
}
