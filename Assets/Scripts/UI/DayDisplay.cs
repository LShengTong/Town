using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Town
{
    [RequireComponent(typeof(Text))]
    public sealed class DayDisplay : MonoBehaviour
    {
        [SerializeField] private Text pauseButtonLabel;
        private DayProcessor dayProcessor;
        private Text label;
        private long displayedDay;

        [Inject]
        public void Construct(DayProcessor processor) => dayProcessor = processor;

        private void Awake() => label = GetComponent<Text>();

        private void LateUpdate()
        {
            if (!dayProcessor) return;

            string buttonText = dayProcessor.IsPaused ? "Resume" : "Pause";
            if (pauseButtonLabel && pauseButtonLabel.text != buttonText)
                pauseButtonLabel.text = buttonText;

            long day = dayProcessor.DayNumber;
            if (displayedDay == day) return;
            displayedDay = day;
            label.text = $"Day {day}";
        }

        public void TogglePause()
        {
            if (dayProcessor) dayProcessor.IsPaused = !dayProcessor.IsPaused;
        }
    }
}
