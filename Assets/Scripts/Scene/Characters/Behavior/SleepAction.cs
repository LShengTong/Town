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
    [NodeDescription(name: "Sleep", story: "[Actor] sleeps using [Resolver]", id: "01000000000000000a00000000000000")]
    public partial class SleepAction : Action
    {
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
            var house = Resolver.Value.Resolve<House>();
            if (!house) return false;
            actor.transform.position = house.transform.position;
            actor.Activity = PersonActivity.Sleeping;
            return true;
        }
    }
}
