using Build;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using WorldGrid;

namespace Game
{
    public class GameLifetimeScope : LifetimeScope
    {
        [SerializeField] private GridConfigSO _gridConfig;
        [SerializeField] private GridVisualizeConfigSO _gridVisualizeConfig;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterInstance(_gridConfig);
            builder.RegisterInstance(_gridVisualizeConfig);
            
            builder.Register<GridService>(Lifetime.Singleton);
            builder.Register<BuildService>(Lifetime.Singleton);
            builder.Register<GridInputProvider>(Lifetime.Singleton);

            builder.RegisterEntryPoint<GridVisualizePresenter>();
            builder.RegisterEntryPoint<BuildVisualizePresenter>();
            builder.RegisterEntryPoint<GridInputPresenter>();
        }
    }
}