using UnityEngine;

namespace Town
{
    [CreateAssetMenu(menuName = "Town/Simulation Settings")]
    public sealed class TownSimulationSettings : ScriptableObject
    {
        [Header("Clock")]
        [Min(0)] public float gameMinutesPerSecond = 20f;

        [Header("Farm (game minutes)")]
        [Min(0.01f)] public float sowingMinutes = 40f;
        [Min(0.01f)] public float growthMinutes = 1200f;

        [Header("Movement")]
        [Min(0)] public float metersPerGameMinute = 0.1f;

        public float DeltaMinutes => Time.deltaTime * gameMinutesPerSecond;
    }
}
