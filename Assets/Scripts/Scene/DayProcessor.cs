using Town.Placement;
using System.Linq;
using UnityEngine;
using VContainer;

namespace Town
{
    public sealed class DayProcessor : MonoBehaviour
    {
        private const double SecondsPerDay = 2;

        [SerializeField] private Player player;
        [SerializeField] private PersonRegistry personRegistry;
        private ResearchInstitute researchInstitute;
        private double dayProgress;
        private bool hasStarted;
        public bool IsPaused { get; set; } = true;
        public long DayNumber { get; private set; } = 1;

        [Inject]
        public void Construct(ResearchInstitute institute) => researchInstitute = institute;

        private void Start()
        {
            if (!player || !personRegistry || !researchInstitute)
            {
                Debug.LogError("DayProcessor requires a player, person registry and research institute.", this);
                enabled = false;
            }
        }

        private void Update()
        {
            if (IsPaused) return;
            if (!hasStarted)
            {
                hasStarted = true;
                StartDay();
            }

            dayProgress += Time.deltaTime / SecondsPerDay;
            while (dayProgress >= 1)
            {
                dayProgress -= 1;
                ProcessDay();
            }
        }

        private void ProcessDay()
        {
            foreach (var person in personRegistry.Persons.ToArray())
                if (person && !person.HasLeft) person.FinishDayWork(researchInstitute.SettleResearch(person));

            player.SettleDailyTax();
            DayNumber++;
            StartDay();
        }

        private void StartDay()
        {
            researchInstitute.ArrangeDailyWork();
            foreach (var person in personRegistry.Persons)
                if (person && !person.HasLeft) person.StartWork(researchInstitute);
        }
    }
}
