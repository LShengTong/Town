using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

namespace Town.Characters.Behavior
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Move To", story: "Move [PersonObject] to [TargetCell]", id: "01000000000000000300000000000000")]
    public partial class MoveToAction : Unity.Behavior.Action
    {
        [SerializeReference] public BlackboardVariable<GameObject> PersonObject;
        [SerializeReference] public BlackboardVariable<GameObject> TargetCell;

        protected override Status OnStart() => OnUpdate();

        protected override Status OnUpdate()
        {
            if (!PersonObject?.Value || !PersonObject.Value.TryGetComponent<Person>(out var person))
                return Status.Failure;
            if (!person.CanWork || !TargetCell?.Value || !TargetCell.Value.activeInHierarchy) return Status.Failure;
            return person.MoveTo(TargetCell.Value.transform.position) ? Status.Success : Status.Running;
        }
    }
}
