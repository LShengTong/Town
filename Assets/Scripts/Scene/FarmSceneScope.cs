using Town.Characters;
using Town.Map;
using Town.Placement;
using VContainer;
using VContainer.Unity;

namespace Town
{
    public sealed class FarmSceneScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponentInHierarchy<GridMap>();
            builder.RegisterComponentInHierarchy<GameClock>();
            builder.RegisterComponentInHierarchy<House>();
            builder.RegisterComponentInHierarchy<Farm>();
            builder.RegisterComponentInHierarchy<Character>();
        }
    }
}
