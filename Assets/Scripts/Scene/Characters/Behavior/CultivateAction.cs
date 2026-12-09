using System;
using System.Collections.Generic;
using System.Linq;
using Town.Map;
using Town.Placement;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using VContainer;
using Action = Unity.Behavior.Action;

namespace Town.Characters.Behavior
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Cultivate", story: "[Actor] performs cultivate using [Resolver]", id: "01000000000000000b00000000000000")]
    public partial class CultivateAction : Action
    {
        private const int MaxPlotsPerAction = 64;
        [SerializeReference] public BlackboardVariable<Character> Actor;
        [SerializeReference] public BlackboardVariable<IObjectResolver> Resolver;

        private readonly ActionCountdown countdown = new();

        protected override Status OnStart()
        {
            var resolver = Resolver?.Value;
            if (resolver == null) return Status.Failure;
            var clock = resolver.Resolve<GameClock>();
            if (!clock || !Begin()) return Status.Failure;
            countdown.Start(clock);
            return Status.Running;
        }

        protected override Status OnUpdate()
        {
            if (!countdown.HasClock) return Status.Failure;
            return countdown.IsFinished ? Status.Success : Status.Running;
        }

        protected override void OnEnd()
        {
            if (Actor?.Value) Actor.Value.Activity = PersonActivity.Idle;
        }

        private bool Begin()
        {
            var actor = Actor?.Value;
            if (!actor) return false;
            var farm = actor.GetFarm();
            var house = actor.GetHouse();
            if (!farm || !house) return false;
            var map = Resolver.Value.Resolve<GridMap>();
            var houseBounds = house.Placement.Bounds;
            var plots = farm.Plots;
            var bounds = new RectInt(Vector2Int.zero, map.GetGeneratedGridSize());
            var candidates = new List<Vector2Int>();
            foreach (var position in bounds.allPositionsWithin)
                if (!houseBounds.Contains(position) && (!plots.TryGetValue(position, out var existing) || !existing) &&
                    map.GetType(position) == MapCellType.Land) candidates.Add(position);

            var targets = candidates.OrderBy(position =>
            {
                var nearest = new Vector2Int(
                    Mathf.Clamp(position.x, houseBounds.xMin, houseBounds.xMax - 1),
                    Mathf.Clamp(position.y, houseBounds.yMin, houseBounds.yMax - 1));
                return (position - nearest).sqrMagnitude;
            });
            FarmPlot first = null;
            int processed = 0;
            foreach (var position in targets)
            {
                if (!farm.TryCultivateAt(position, out var plot)) continue;
                if (!first) first = plot;
                if (++processed == MaxPlotsPerAction) break;
            }
            if (first) actor.transform.position = first.transform.position;
            actor.Activity = PersonActivity.Reclaiming;
            return true;
        }
    }
}
