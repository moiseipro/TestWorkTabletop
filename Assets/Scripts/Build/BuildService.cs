using System.Collections.Generic;
using R3;
using UnityEngine;
using VContainer;
using WorldGrid;

namespace Build
{
    public class BuildService
    {
        [Inject] private readonly IObjectResolver _objectResolver;
        [Inject] private readonly GridService _gridService;
        
        private readonly List<BaseStructure> _baseStructures = new();
        
        private ReactiveProperty<BuildStateType> _buildStateType = new ReactiveProperty<BuildStateType>(Build.BuildStateType.Idle);
        private ReactiveProperty<BaseStructure> _currentBuildStructure = new ReactiveProperty<BaseStructure>();
        
        private readonly Subject<BaseStructure> _onStartBuild = new Subject<BaseStructure>();
        private readonly Subject<Unit> _onEndBuild = new Subject<Unit>();
        
        public ReadOnlyReactiveProperty<BuildStateType> BuildStateType => _buildStateType;
        public ReadOnlyReactiveProperty<BaseStructure> CurrentBuildStructure => _currentBuildStructure;
        
        public Observable<BaseStructure> OnStartBuild => _onStartBuild;
        public Observable<Unit> OnEndBuild => _onEndBuild;
        
        public bool CanPlaceStructure(BaseStructure structure)
        {
            return _gridService.ValidatePlacement(structure.Size, structure.Position);
        }

        public void StartBuild(StructureData structure)
        {
            var newBaseStructure = new BaseStructure(structure, Vector2Int.zero);
            _objectResolver.Inject(newBaseStructure);
            newBaseStructure.CreateVisualAsync().Forget();
            newBaseStructure.SetState(StructureStateType.Ghost);
            _currentBuildStructure.Value = newBaseStructure;
            _buildStateType.Value = Build.BuildStateType.Building;
            
            Debug.Log("Start build");
        }
        
        public void StartRemove()
        {
            if (_currentBuildStructure != null)
            {
                RemoveBuilding();
            }
            _buildStateType.Value = Build.BuildStateType.Removing;
            
            Debug.Log("Start remove");
        }
        
        public bool PlaceBuilding()
        {
            if (!CanPlaceStructure(_currentBuildStructure.Value))
                return false;
                
            var occupiedCells = _currentBuildStructure.Value.OccupiedCells;
            _gridService.SetCellsState(occupiedCells, CellStateType.Occupied);
            _baseStructures.Add(_currentBuildStructure.Value);
            _currentBuildStructure.Value.SetState(StructureStateType.Solid);
            _currentBuildStructure.Value = null;
            _buildStateType.Value = Build.BuildStateType.Idle;
            
            Debug.Log("Build placed");
            return true;
        }

        public bool RemoveBuilding()
        {
            if (_currentBuildStructure.Value == null)
                return false;

            var freedCells = _currentBuildStructure.Value.OccupiedCells;
            _gridService.SetCellsState(freedCells, CellStateType.Empty);
            _baseStructures.Remove(_currentBuildStructure.Value);
            _currentBuildStructure.Value.Dispose();
            _currentBuildStructure.Value = null;
            _buildStateType.Value = Build.BuildStateType.Idle;
            
            Debug.Log("Build removed");
            return true;
        }
        
        public bool RemoveBuilding(Vector2Int position)
        {
            var findStructure = _baseStructures.Find(x => x.Position == position);
            if (findStructure == null)
                return false;
            
            _currentBuildStructure.Value = findStructure;
            return RemoveBuilding();
        }
    }
}