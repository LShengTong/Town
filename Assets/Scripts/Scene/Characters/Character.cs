using Town.Placement;
using UnityEngine;
using Unity.Behavior;
using VContainer;

namespace Town.Characters
{
    public enum PersonActivity { Idle, Reclaiming, Sowing, Harvesting, Sleeping }

    [RequireComponent(typeof(BehaviorGraphAgent))]
    public sealed class Character : MonoBehaviour
    {
        [SerializeField] private Farm assignedFarm;
        [SerializeField] private House assignedHouse;
        public PersonActivity Activity { get; internal set; }

        [Inject]
        public void Construct(IObjectResolver resolver)
        {
            var agent = GetComponent<BehaviorGraphAgent>();
            agent.SetVariableValue("Actor", this);
            agent.SetVariableValue("Resolver", resolver);
        }

        public Farm GetFarm() => assignedFarm;
        public House GetHouse() => assignedHouse;
    }
}
