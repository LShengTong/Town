using UnityEngine;
using UnityEngine.UI;

namespace Town
{
    [RequireComponent(typeof(Text))]
    public sealed class TownClockDisplay : MonoBehaviour
    {
        [SerializeField] private GameClock clock;
        private Text label;
        private int displayedMinute = -1;

        private void Awake() => label = GetComponent<Text>();

        private void LateUpdate()
        {
            if (!clock) return;
            int minute = (int)((clock.ElapsedHours + 6) * 60 % 1440);
            if (displayedMinute == minute) return;
            displayedMinute = minute;
            label.text = $"{minute / 60:00}:{minute % 60:00}";
        }
    }
}
