using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

namespace Town.Characters.Behavior
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Move To House Center", story: "[PersonObject] moves to the house center", id: "01000000000000000600000000000000")]
    public partial class MoveToHouseCenterAction : Unity.Behavior.Action
    {
        [SerializeReference] public BlackboardVariable<GameObject> PersonObject;

        protected override Status OnStart() => OnUpdate();

        protected override Status OnUpdate()
        {
            if (!PersonObject?.Value || !PersonObject.Value.TryGetComponent<Person>(out var person))
                return Status.Failure;
            if (!person.house) return Status.Failure;
            return person.MoveTo(person.house.transform.position) ? Status.Success : Status.Running;
        }
    }
}
