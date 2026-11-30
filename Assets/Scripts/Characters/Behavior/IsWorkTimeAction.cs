using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

namespace Town.Characters.Behavior
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Is Work Time", story: "Check if [PersonObject] can work now", id: "01000000000000000700000000000000")]
    public partial class IsWorkTimeAction : Unity.Behavior.Action
    {
        [SerializeReference] public BlackboardVariable<GameObject> PersonObject;

        protected override Status OnStart()
        {
            if (!PersonObject?.Value || !PersonObject.Value.TryGetComponent<Person>(out var person))
                return Status.Failure;
            return person.CanWork ? Status.Success : Status.Failure;
        }
    }
}
