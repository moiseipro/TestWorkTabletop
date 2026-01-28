using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using R3;
using UnityEngine;
using VContainer;

namespace WorldGrid
{
    public class GridService
    {
        private ReactiveProperty<GridState> _state = new ReactiveProperty<GridState>();
        
        private readonly GridConfigSO _config;
        private readonly Dictionary<Vector2Int, GridCell> _gridCells = new();
        
        private ReactiveProperty<GridCell> _hoveredCell = new();
        private readonly Subject<GridCell> _onCellHovered = new();
        private readonly Subject<GridCell> _onCellDataChanged = new();
        
        private CompositeDisposable _disposables = new();

        public GridState CurrentState => _state.Value;
        public ReadOnlyReactiveProperty<GridState> State => _state;
        public ReadOnlyReactiveProperty<GridCell> HoveredCell => _hoveredCell;
        public Observable<GridCell> OnCellHovered => _onCellHovered;
        public Observable<GridCell> OnCellDataChanged => _onCellDataChanged;

        [Inject]
        public GridService(GridConfigSO config)
        {
            _config = config;
        }
        
        private void SetupObservables()
        {
            // Автоматическая очистка при изменении состояния
            State
                .Subscribe(_ => _hoveredCell.Value = default)
                .AddTo(_disposables);
        }

        public async UniTask InitializeGridAsync(CancellationToken cancellationToken)
        {
            for (int x = 0; x < _config.GridWidth; x++)
            {
                for (int y = 0; y < _config.GridHeight; y++)
                {
                    var coordinates = new Vector2Int(x, y);
                    
                    _gridCells[coordinates] = new GridCell
                    {
                        Position = coordinates,
                        StateType = CellStateType.Empty,
                    };
                    _onCellDataChanged.OnNext(_gridCells[coordinates]);
                }
            }
            
            SetupObservables();
            await UniTask.CompletedTask;
        }

        public bool ValidatePlacement(Vector2Int size, Vector2Int position)
        {
            // 1. Проверка границ сетки
            if (!IsWithinGridBounds(size, position))
                return false;

            // 2. Проверка занятых ячеек
            if (IsOverlappingOther(size, position))
                return false;

            return true;
        }

        private bool IsWithinGridBounds(Vector2Int size, Vector2Int position)
        {
            var occupiedCells = GetOccupiedCells(size, position);
            return occupiedCells.All(IsWithInBounds);
        }

        private bool IsOverlappingOther(Vector2Int size, Vector2Int position)
        {
            var occupiedCells = GetOccupiedCells(size, position);
            
            foreach (var cellPos in occupiedCells)
            {
                var cell = GetCell(cellPos);
                if (cell.IsOccupied)
                    return true;
            }
            
            return false;
        }

        private Vector2Int[] GetOccupiedCells(Vector2Int size, Vector2Int position)
        {
            var cells = new Vector2Int[size.x * size.y];
            int index = 0;
            
            for (int x = 0; x < size.x; x++)
            {
                for (int y = 0; y < size.y; y++)
                {
                    cells[index++] = new Vector2Int(position.x + x, position.y + y);
                }
            }
            
            return cells;
        }

        public void SetCellsState(Vector2Int[] coordinates, CellStateType stateType)
        {
            foreach (var coordinate in coordinates)
            {
                var cell = GetCell(coordinate);
                cell.StateType = stateType;
                _onCellDataChanged.OnNext(cell);
            }
        }
        
        public void SetGridState(GridState state)
        {
            _state.Value = state;
        }

        private GridCell GetCell(Vector2Int coordinates)
        {
            return _gridCells.GetValueOrDefault(coordinates);
        }

        public bool IsWithInBounds(Vector2Int coordinates)
        {
            return coordinates.x >= 0 && coordinates.x < _config.GridWidth &&
                   coordinates.y >= 0 && coordinates.y < _config.GridHeight;
        }

        public void SetHoveredCell(Vector2Int coordinates)
        {
            var cell = GetCell(coordinates);
            _hoveredCell.Value = cell;
            _onCellHovered.OnNext(cell);
        }
        
        public Vector2 GridToWorld(Vector2Int gridPos)
        {
            return new Vector2(
                gridPos.x * _config.CellSize + _config.CellSize / 2f,
                gridPos.y * _config.CellSize + _config.CellSize / 2f
            );
        }

        public Vector2Int WorldToGrid(Vector2 worldPos)
        {
            return new Vector2Int(
                Mathf.FloorToInt(worldPos.x / _config.CellSize),
                Mathf.FloorToInt(worldPos.y / _config.CellSize)
            );
        }

        public void Dispose()
        {
            _disposables.Dispose();
            _onCellHovered.Dispose();
        }
    }
}