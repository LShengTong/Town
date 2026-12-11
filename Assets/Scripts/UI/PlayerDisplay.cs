using Town.Placement;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Town
{
    [RequireComponent(typeof(Text))]
    public sealed class PlayerDisplay : MonoBehaviour
    {
        private Player player;
        private PersonRegistry personRegistry;
        private ResearchInstitute researchInstitute;
        private Text label;
        private Font displayFont;

        [Inject]
        public void Construct(Player player, PersonRegistry personRegistry, ResearchInstitute researchInstitute)
        {
            this.player = player;
            this.personRegistry = personRegistry;
            this.researchInstitute = researchInstitute;
        }

        private void Awake()
        {
            label = GetComponent<Text>();
            displayFont = Font.CreateDynamicFontFromOSFont(
                new[] { "Microsoft YaHei", "PingFang SC", "Noto Sans CJK SC", "Droid Sans Fallback" }, label.fontSize);
            if (displayFont) label.font = displayFont;
            if (!player) return;

            Refresh();
        }

        private void OnDestroy()
        {
            if (displayFont) Destroy(displayFont);
        }

        private void LateUpdate()
        {
            if (player) Refresh();
        }

        private void Refresh()
        {
            if (!personRegistry || !researchInstitute) return;

            long estimatedTax = 0;
            float? lowestHappiness = null;
            foreach (var person in personRegistry.Persons)
            {
                if (!person || person.HasLeft) continue;
                estimatedTax += person.EstimateTaxPayment(player.FoodTax, researchInstitute.GetReservedResearchFood(person));
                lowestHappiness = Mathf.Min(lowestHappiness ?? person.Happiness, person.Happiness);
            }
            int estimatedResearchers = researchInstitute.EstimateResearchCount();
            string happiness = lowestHappiness?.ToString("0.#") ?? "—";
            string text = displayFont
                ? $"粮食：{player.FoodAmount}\n每日粮食税：{player.FoodTax}\n标准研究工资：{player.ResearchBudget}"
                : $"Food: {player.FoodAmount}\nDaily tax: {player.FoodTax}\nResearch wage: {player.ResearchBudget}";
            text += displayFont
                ? $"\n预计税收：{estimatedTax}\n预计研究人数：{estimatedResearchers}\n最低幸福度：{happiness}"
                : $"\nEstimated tax: {estimatedTax}\nEstimated researchers: {estimatedResearchers}\nLowest happiness: {happiness}";
            if (label.text != text) label.text = text;
        }

        public void DecreaseTax() { if (player) player.FoodTax = Adjust(player.FoodTax, -1); }
        public void IncreaseTax() { if (player) player.FoodTax = Adjust(player.FoodTax, 1); }
        public void DecreaseWage() { if (player) player.ResearchBudget = Adjust(player.ResearchBudget, -1); }
        public void IncreaseWage() { if (player) player.ResearchBudget = Adjust(player.ResearchBudget, 1); }
        private static int Adjust(int value, int delta) =>
            delta > 0 && value == int.MaxValue ? value : Mathf.Max(0, value + delta);
    }
}
