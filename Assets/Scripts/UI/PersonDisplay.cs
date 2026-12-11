using System.Text;
using Town.Characters;
using Town.Placement;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Town
{
    [RequireComponent(typeof(Text))]
    public sealed class PersonDisplay : MonoBehaviour
    {
        private readonly StringBuilder rows = new();
        private PersonRegistry personRegistry;
        private Player player;
        private ResearchInstitute researchInstitute;
        private DayProcessor dayProcessor;
        private Text label;
        private Font displayFont;
        private long displayedDay;
        private int displayedBudget;
        private int displayedCount;

        [Inject]
        public void Construct(PersonRegistry personRegistry, Player player, DayProcessor dayProcessor, ResearchInstitute researchInstitute)
        {
            this.personRegistry = personRegistry;
            this.player = player;
            this.dayProcessor = dayProcessor;
            this.researchInstitute = researchInstitute;
        }

        private void Awake()
        {
            label = GetComponent<Text>();
            displayFont = Font.CreateDynamicFontFromOSFont(
                new[] { "Microsoft YaHei", "PingFang SC", "Noto Sans CJK SC", "Droid Sans Fallback" }, label.fontSize);
            if (displayFont) label.font = displayFont;
        }

        private void OnDestroy()
        {
            if (displayFont) Destroy(displayFont);
        }

        private void LateUpdate()
        {
            if (!personRegistry || !player || !dayProcessor || !researchInstitute) return;

            var persons = personRegistry.Persons;
            int budget = player.ResearchBudget;
            long day = dayProcessor.DayNumber;
            if (displayedDay == day && displayedBudget == budget && displayedCount == persons.Count) return;

            displayedDay = day;
            displayedBudget = budget;
            displayedCount = persons.Count;
            rows.Clear();
            rows.Append(displayFont ? "居民状态" : "Residents");
            foreach (var person in persons)
            {
                if (!person || person.HasLeft) continue;

                int farmingFood = person.GetFarmingFood();
                int researchFood = researchInstitute.GetResearchFood(person);
                var preference = person.GetWorkPreference(researchFood);
                rows.AppendLine();
                rows.Append(person.name);
                rows.Append(displayFont
                    ? $"  存粮 {person.FoodAmount}  幸福 {person.Happiness:0.#}  意愿 {WorkLabel(preference)}  农田 {farmingFood} (×{person.FarmingSpecialization:0.00})  研究 {researchFood} (×{person.ResearchSpecialization:0.00})"
                    : $"  Food {person.FoodAmount}  Happy {person.Happiness:0.#}  Prefers {WorkLabel(preference)}  Farm {farmingFood} (×{person.FarmingSpecialization:0.00})  Research {researchFood} (×{person.ResearchSpecialization:0.00})");
            }
            label.text = rows.ToString();
        }

        private string WorkLabel(CharacterWork work) => work switch
        {
            CharacterWork.Farming => displayFont ? "种田" : "Farm",
            CharacterWork.Research => displayFont ? "研究" : "Research",
            CharacterWork.Rest => displayFont ? "休息" : "Rest",
            _ => displayFont ? "待分配" : "Idle"
        };
    }
}
