using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Town.Placement;

namespace Town.Characters.Behavior
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(
        name: "Find Farm Task",
        description: "Finds the nearest cell that needs sowing or harvesting.",
        story: "Find farm task for [PersonObject] and store in [TargetCell]",
        id: "39bb78b43cd34d78b8eec3e00b693f65")]
    public partial class FindFarmTaskAction : Unity.Behavior.Action
    {
        [SerializeReference] public BlackboardVariable<GameObject> PersonObject;
        [SerializeReference] public BlackboardVariable<GameObject> TargetCell;

        protected override Status OnStart()
        {
            if (TargetCell == null) return Status.Failure;
            TargetCell.Value = null;
            if (PersonObject == null || !PersonObject.Value) return Status.Failure;
            var person = PersonObject.Value.GetComponent<Person>();
            if (!person || !person.CanWork || !person.farm) return Status.Failure;

            float nearestDistance = float.PositiveInfinity;
            var origin = person.transform.position;
            FarmCell nearest = null;
            foreach (var cell in person.farm.Cells)
            {
                if (!cell || !cell.isActiveAndEnabled) continue;
                var crop = cell.GetCrop();
                bool needsWork = !crop || crop.IsMature;
                if (!needsWork) continue;
                var offset = cell.transform.position - origin;
                float distance = offset.x * offset.x + offset.z * offset.z;
                if (distance >= nearestDistance) continue;
                nearestDistance = distance;
                nearest = cell;
            }
            if (!nearest) return Status.Failure;
            TargetCell.Value = nearest.gameObject;
            return Status.Success;
        }
    }
}
