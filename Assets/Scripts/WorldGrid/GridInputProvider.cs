using R3;
using UnityEngine;

namespace WorldGrid
{
    public class GridInputProvider
    {
        private readonly GameInput _gameInput;
        private readonly GridService _gridService;
        
        private Camera _mainCamera;
        private ReactiveProperty<Vector2Int> _currentGridPosition = new ReactiveProperty<Vector2Int>();
        public ReadOnlyReactiveProperty<Vector2Int> CurrentGridPosition => _currentGridPosition;

        GridInputProvider(GameInput gameInput, GridService gridService)
        {
            _gameInput = gameInput;
            _gridService = gridService;
            _mainCamera = Camera.main;
        }
        
        public void UpdateInput()
        {
            var mousePos = _gameInput.UI.Point.ReadValue<Vector2>();
            var worldPos = _mainCamera.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, 10));
            var gridPos = _gridService.WorldToGrid(worldPos);
            
            //Debug.Log($"GridPos: {gridPos}, WorldPos: {worldPos}");
            
            if (gridPos != _currentGridPosition.Value)
            {
                _currentGridPosition.Value = gridPos;
                _gridService.SetHoveredCell(gridPos);
            }
        }
    }
}