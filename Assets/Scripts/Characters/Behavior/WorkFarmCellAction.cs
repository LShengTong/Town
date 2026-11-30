using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Town.Placement;

namespace Town.Characters.Behavior
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Work Farm Cell", story: "[PersonObject] works on [TargetCell]", id: "01000000000000000400000000000000")]
    public partial class WorkFarmCellAction : Unity.Behavior.Action
    {
        [SerializeReference] public BlackboardVariable<GameObject> PersonObject;
        [SerializeReference] public BlackboardVariable<GameObject> TargetCell;
        private FarmCell target;
        private Person person;

        protected override Status OnStart()
        {
            if (!PersonObject?.Value || !PersonObject.Value.TryGetComponent(out person) || !person.CanWork)
                return Status.Failure;
            if (!TargetCell?.Value || !TargetCell.Value.TryGetComponent(out target) || !target.isActiveAndEnabled)
                return Status.Failure;
            if (!target.HasCrop()) return Status.Running;
            return target.Harvest() ? Status.Success : Status.Failure;
        }

        protected override Status OnUpdate()
        {
            if (!person || !person.CanWork || !target || !target.isActiveAndEnabled || (!target.crop && !target.cropPrefab))
                return Status.Failure;
            return target.Sow() ? Status.Success : Status.Running;
        }
    }
}
