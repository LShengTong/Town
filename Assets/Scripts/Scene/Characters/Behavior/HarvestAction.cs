using System;
using Town.Placement;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using VContainer;
using Action = Unity.Behavior.Action;

namespace Town.Characters.Behavior
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Harvest", story: "[Actor] performs harvest using [Resolver]", id: "01000000000000000c00000000000000")]
    public partial class HarvestAction : Action
    {
        private const int MaxPlotsPerAction = 256;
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
            var farm = actor ? actor.GetFarm() : null;
            if (!farm) return false;
            FarmPlot first = null;
            int processed = 0;
            foreach (var plot in farm.Plots.Values)
            {
                if (!plot || !plot.Harvest()) continue;
                if (!first) first = plot;
                if (++processed == MaxPlotsPerAction) break;
            }
            if (!first) return false;
            actor.transform.position = first.transform.position;
            actor.Activity = PersonActivity.Harvesting;
            return true;
        }
    }
}
