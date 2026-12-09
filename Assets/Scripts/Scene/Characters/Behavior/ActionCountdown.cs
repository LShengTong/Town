namespace Town.Characters.Behavior
{
    internal sealed class ActionCountdown
    {
        private const double DurationHours = 8;
        private GameClock clock;
        private double endHour;

        public void Start(GameClock gameClock)
        {
            clock = gameClock;
            endHour = clock.GetElapsedHours() + DurationHours;
        }

        public bool HasClock => clock;
        public bool IsFinished => clock && clock.GetElapsedHours() >= endHour;
    }
}
