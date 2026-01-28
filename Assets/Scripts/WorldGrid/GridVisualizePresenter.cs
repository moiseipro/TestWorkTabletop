using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using R3;
using UnityEngine;
using UnityEngine.AddressableAssets;
using VContainer;
using VContainer.Unity;

namespace WorldGrid
{
    public class GridVisualizePresenter: IAsyncStartable, IDisposable
    {
        private readonly IObjectResolver _objectResolver;
        private readonly GridService _gridService;
        private readonly GridVisualizeConfigSO _gridVisualizeConfigSo;
        private readonly GridConfigSO _gridConfigSO;
        
        private readonly CompositeDisposable _disposables = new CompositeDisposable();

        private GameObject _gridRoot;
        private Transform _gridRootTransform;
        private Dictionary<Vector2Int, CellView> _cellViews = new Dictionary<Vector2Int, CellView>();

        public GridVisualizePresenter(
            IObjectResolver objectResolver, 
            GridService gridService, 
            GridVisualizeConfigSO gridVisualizeConfigSo, 
            GridConfigSO gridConfigSO)
        {
            _objectResolver = objectResolver;
            _gridService = gridService;
            _gridVisualizeConfigSo = gridVisualizeConfigSo;
            _gridConfigSO = gridConfigSO;
            
            _gridService.OnCellDataChanged.SubscribeAwait(OnCellDataChanged).AddTo(_disposables);
            
            _gridRoot = new GameObject("GridRoot");
            _gridRootTransform = _gridRoot.transform;
        }

        private async ValueTask OnCellDataChanged(GridCell cell, CancellationToken token)
        {
            CellView cellView;
            if (!_cellViews.TryGetValue(cell.Position, out cellView))
            {
                var newGameObject = 
                    await Addressables.InstantiateAsync(
                        _gridVisualizeConfigSo.GridPrefab, 
                        _gridService.GridToWorld(cell.Position),
                        Quaternion.identity,
                        _gridRootTransform);
                if (!newGameObject.TryGetComponent(out CellView newGridView))
                {
                    Addressables.Release(newGameObject);
                }
                _objectResolver.Inject(newGridView);
                _cellViews.Add(cell.Position, newGridView);
                cellView = newGridView;
            }

            cellView.Transform.position = _gridService.GridToWorld(cell.Position);
            
            switch (cell.StateType)
            {
                case CellStateType.Empty:
                    cellView.SpriteRenderer.color = _gridVisualizeConfigSo.BaseCellColor;
                    break;
                case CellStateType.Occupied:
                    cellView.SpriteRenderer.color = _gridVisualizeConfigSo.OccupedCellColor;
                    break;
            }
        }
        
        public async UniTask StartAsync(CancellationToken cancellation = new CancellationToken())
        {
            await _gridService.InitializeGridAsync(cancellation);
        }

        public void Dispose()
        {
            _disposables?.Dispose();
        }
    }
}