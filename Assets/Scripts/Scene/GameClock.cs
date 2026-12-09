using UnityEngine;

namespace Town
{
    public sealed class GameClock : MonoBehaviour
    {
        [SerializeField, Min(0f)] private double gameHoursPerRealSecond = 8;
        public double ElapsedHours { get; private set; }
        public double GameHoursPerRealSecond => gameHoursPerRealSecond;
        public double GetElapsedHours() => ElapsedHours;
        private void Update() => ElapsedHours += Time.deltaTime * gameHoursPerRealSecond;
    }
}
