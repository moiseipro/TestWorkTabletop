using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using R3;
using UnityEngine;
using UnityEngine.AddressableAssets;
using VContainer;
using VContainer.Unity;
using WorldGrid;
using Object = UnityEngine.Object;

namespace Build
{
    public class BuildVisualizePresenter: IAsyncStartable, IDisposable
    {
        private readonly IObjectResolver _objectResolver;
        private readonly GameInput _gameInput;
        private readonly BuildService _buildService;
        private readonly GridInputProvider _gridInputProvider;

        private readonly CompositeDisposable _disposables = new();

        private GameObject _rootBuildView;
        private Transform _rootBuildViewTransform;

        public BuildVisualizePresenter(
            IObjectResolver objectResolver,
            BuildService buildService,
            GameInput gameInput,
            GridInputProvider gridInputProvider)
        {
            _objectResolver = objectResolver;
            _buildService = buildService;
            _gameInput = gameInput;
            _gridInputProvider = gridInputProvider;
        }

        public async UniTask StartAsync(CancellationToken cancellation = default)
        {
            _rootBuildView = new GameObject("RootBuildView");
            _rootBuildViewTransform = _rootBuildView.transform;
            
            var buildContext =
                Observable.CombineLatest(
                        _gridInputProvider.CurrentGridPosition,
                        _buildService.BuildStateType,
                        _buildService.CurrentBuildStructure,
                        (gridPosition, state, structure) =>
                            new BuildContext(gridPosition, state, structure)
                    )
                    .Share();
            
            buildContext
                .Where(x =>
                    x.State == BuildStateType.Building &&
                    x.Structure != null)
                .Subscribe(x =>
                {
                    x.Structure.SetPosition(x.GridPosition);
                })
                .AddTo(_disposables);
            
            var leftClick =
                Observable.EveryUpdate()
                    .Where(_ => _gameInput.UI.Click.WasPressedThisFrame());

            var rightClick =
                Observable.EveryUpdate()
                    .Where(_ => _gameInput.UI.RightClick.WasPressedThisFrame());
            
            leftClick
                .WithLatestFrom(buildContext, (_, ctx) => ctx)
                .Where(ctx =>
                    ctx.State == BuildStateType.Building &&
                    ctx.Structure != null)
                .Subscribe(_ =>
                {
                    _buildService.PlaceBuilding();
                })
                .AddTo(_disposables);
            
            rightClick
                .WithLatestFrom(buildContext, (_, ctx) => ctx)
                .Where(ctx =>
                    ctx.State == BuildStateType.Building &&
                    ctx.Structure != null)
                .Subscribe(_ =>
                {
                    _buildService.RemoveBuilding();
                })
                .AddTo(_disposables);
            
            leftClick
                .WithLatestFrom(buildContext, (_, ctx) => ctx)
                .Where(ctx =>
                    ctx.State == BuildStateType.Removing)
                .Subscribe(ctx =>
                {
                    _buildService.RemoveBuilding(ctx.GridPosition);
                })
                .AddTo(_disposables);
        }

        public void Dispose()
        {
            _disposables.Dispose();

            if (_rootBuildView != null)
            {
                Object.Destroy(_rootBuildView);
                _rootBuildView = null;
            }
        }

        private readonly struct BuildContext
        {
            public readonly Vector2Int GridPosition;
            public readonly BuildStateType State;
            public readonly BaseStructure Structure;

            public BuildContext(
                Vector2Int gridPosition,
                BuildStateType state,
                BaseStructure structure)
            {
                GridPosition = gridPosition;
                State = state;
                Structure = structure;
            }
        }
    }
}