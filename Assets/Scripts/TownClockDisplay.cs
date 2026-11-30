using UnityEngine;
using UnityEngine.UI;

namespace Town
{
    [RequireComponent(typeof(Text))]
    public sealed class TownClockDisplay : MonoBehaviour
    {
        [SerializeField] private TownClock clock;
        private Text label;
        private int displayedMinute = -1;

        private void Awake()
        {
            label = GetComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        private void LateUpdate()
        {
            if (!clock || displayedMinute == clock.MinuteOfDay) return;
            displayedMinute = clock.MinuteOfDay;
            label.text = $"{clock.Hour:00}:{clock.Minute:00}";
        }
    }
}
