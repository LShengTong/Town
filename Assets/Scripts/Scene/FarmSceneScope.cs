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
            builder.RegisterComponentInHierarchy<Player>();
            builder.RegisterComponentInHierarchy<PersonRegistry>();
            builder.RegisterComponentInHierarchy<ResearchInstitute>();
            builder.RegisterComponentInHierarchy<DayProcessor>();
            builder.RegisterComponentInHierarchy<PlayerDisplay>();
            builder.RegisterComponentInHierarchy<DayDisplay>();
            builder.RegisterComponentInHierarchy<PersonDisplay>();
        }
    }
}
