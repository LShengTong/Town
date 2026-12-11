using System.Collections.Generic;
using Town.Characters;
using UnityEngine;
using VContainer;

namespace Town.Placement
{
    [ExecuteAlways, RequireComponent(typeof(GridPlacement))]
    public sealed class ResearchInstitute : MonoBehaviour
    {
        private static readonly Vector2Int size = new(6, 6);

        private PersonRegistry personRegistry;
        private Player player;
        private readonly Dictionary<Character, int> researchReservations = new();
        public GridPlacement Placement => GetComponent<GridPlacement>();

        [Inject]
        public void Construct(PersonRegistry personRegistry, Player player)
        {
            this.personRegistry = personRegistry;
            this.player = player;
        }

        private void OnEnable() => Placement.SetSize(size);
        public RectInt.PositionEnumerator GetOccupiedCells() => Placement.GetOccupiedCells();

        public int GetResearchFood(Character person) =>
            Mathf.FloorToInt(player.ResearchBudget * person.ResearchSpecialization);

        public int GetReservedResearchFood(Character person) =>
            researchReservations.TryGetValue(person, out int reserved) ? reserved : 0;

        public int EstimateResearchCount()
        {
            int available = player.FoodAmount;
            int count = 0;
            foreach (var person in personRegistry.Persons)
            {
                if (!person || person.HasLeft) continue;
                int cost = GetResearchFood(person);
                if (cost > available || person.GetWorkPreference(cost) != CharacterWork.Research) continue;
                available -= cost;
                count++;
            }
            return count;
        }

        public void ArrangeDailyWork()
        {
            var applicants = new List<Character>();
            foreach (var person in personRegistry.Persons)
            {
                if (!person || person.HasLeft) continue;
                var preference = person.GetWorkPreference(GetResearchFood(person));
                if (preference == CharacterWork.Research) applicants.Add(person);
            }

            researchReservations.Clear();
            int available = player.FoodAmount;
            for (int i = applicants.Count - 1; i >= 0; i--)
            {
                int index = Random.Range(0, i + 1);
                var person = applicants[index];
                applicants[index] = applicants[i];
                int cost = GetResearchFood(person);
                if (cost > available) continue;

                researchReservations.Add(person, cost);
                available -= cost;
            }
            foreach (var person in personRegistry.Persons)
                if (person && !person.HasLeft)
                    person.SetResearchAdmission(researchReservations.ContainsKey(person));
        }

        public int SettleResearch(Character person) =>
            researchReservations.Remove(person, out int reserved) ? player.PayResearchFood(reserved) : 0;
    }
}
