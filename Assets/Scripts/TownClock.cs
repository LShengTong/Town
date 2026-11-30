using UnityEngine;

namespace Town
{
    public sealed class TownClock : MonoBehaviour
    {
        [SerializeField] private TownSimulationSettings settings;
        public TownSimulationSettings Settings => settings;

        private const int MinutesPerDay = 24 * 60;
        [SerializeField, Range(0, MinutesPerDay - 1)] private float minutesOfDay = 6 * 60;

        public int MinuteOfDay => Mathf.FloorToInt(minutesOfDay);
        public int Hour => MinuteOfDay / 60;
        public int Minute => MinuteOfDay % 60;
        public bool IsWorkTime => Hour >= 6 && Hour < 22;

        private void Update()
        {
            minutesOfDay = Mathf.Repeat(minutesOfDay + settings.DeltaMinutes, MinutesPerDay);
        }
    }
}
