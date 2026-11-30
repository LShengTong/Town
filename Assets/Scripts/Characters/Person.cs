using UnityEngine;
using Town.Placement;

namespace Town.Characters
{
    [ExecuteAlways, DisallowMultipleComponent]
    public sealed class Person : MonoBehaviour
    {
        public Transform house;
        public Farm farm;
        public TownClock clock;
        public bool CanWork => clock && clock.IsWorkTime;

        public bool MoveTo(Vector3 destination)
        {
            var position = transform.position;
            destination.y = position.y;
            var direction = destination - position;
            if (direction != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
            transform.position = Vector3.MoveTowards(position, destination, clock.Settings.metersPerGameMinute * clock.Settings.DeltaMinutes);
            return transform.position == destination;
        }

        private void OnValidate(){
            if (Application.isPlaying || !isActiveAndEnabled || !house) return;
            transform.position = house.transform.position;
        }
    }
}
