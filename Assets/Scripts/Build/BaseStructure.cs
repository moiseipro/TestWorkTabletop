using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using R3;
using UnityEngine;
using UnityEngine.AddressableAssets;
using VContainer;
using WorldGrid;

namespace Build
{
    [Serializable]
    public class BaseStructure: IDisposable
    {
        [JsonProperty] private readonly StructureData _data;
        [JsonProperty] private Vector2Int _position = Vector2Int.zero;
        [JsonProperty] private StructureRotation _rotation;
        [JsonProperty] private List<Vector2Int> _occupiedCells = new List<Vector2Int>();
        [JsonProperty] private StructureStateType _stateType;
        
        [JsonIgnore] private ReactiveProperty<StructureStateType> _stateTypeReactive = new ReactiveProperty<StructureStateType>(StructureStateType.Ghost);
        [JsonIgnore] private CompositeDisposable _disposables = new CompositeDisposable();
        
        [JsonIgnore] public string Name => _data.Name;
        [JsonIgnore]
        public Vector2Int Size =>
            _rotation is StructureRotation.Deg0 or StructureRotation.Deg180
                ? _data.Size
                : new Vector2Int(_data.Size.y, _data.Size.x);
        [JsonIgnore] public Vector2Int Position => _position;
        [JsonIgnore] public StructureRotation Rotation => _rotation;
        [JsonIgnore] public Vector2Int[] OccupiedCells => _occupiedCells.ToArray();
        [JsonIgnore] public StructureStateType StateType => _stateType;
        
        [JsonIgnore] private GameObject _visualInstance;
        [JsonIgnore] private BuildView _visualBuildView;
        
        [JsonIgnore] [Inject] private readonly GridService _gridService;
        
        public BaseStructure(StructureData data, Vector2Int postition, StructureStateType stateType = StructureStateType.Ghost)
        {
            _data = data;
            _position =  postition;
            _stateType = stateType;
        }

        public async UniTaskVoid CreateVisualAsync()
        {
            _visualInstance = await _data.Prefab.InstantiateAsync();
            if (!_visualInstance.TryGetComponent(out BuildView buildView))
            {
                Addressables.Release(_visualInstance);
                _visualInstance = null;
                return;
            }
            _visualBuildView = buildView;

            _stateTypeReactive.Subscribe(_visualBuildView.SetState).AddTo(_disposables);
        }

        public void SetState(StructureStateType stateType)
        {
            _stateType = stateType;
            _stateTypeReactive.Value = _stateType;
        }
        
        public void SetPosition(Vector2Int position)
        {
            if (_position == position)
                return;
            if (!_gridService.IsWithInBounds(position))
                return;
            _position = position;
            RecalculateOccupiedCells();
            ApplyTransform();
        }
        
        public void SetRotation(StructureRotation rotation)
        {
            if (_rotation == rotation)
                return;

            _rotation = rotation;
            RecalculateOccupiedCells();
            ApplyTransform();
        }
        
        public void RotateClockwise()
        {
            _rotation = (StructureRotation)(((int)_rotation + 1) % 4);
            RecalculateOccupiedCells();
            ApplyTransform();
        }
        
        private void ApplyTransform()
        {
            if (_visualBuildView == null)
                return;

            _visualBuildView.Transform.position = _gridService.GridToWorld(_position);
            _visualBuildView.Transform.rotation = Quaternion.Euler(0f, 0f, GetRotationAngle());
        }
        
        private float GetRotationAngle()
        {
            return _rotation switch
            {
                StructureRotation.Deg0 => 0f,
                StructureRotation.Deg90 => -90f,
                StructureRotation.Deg180 => -180f,
                StructureRotation.Deg270 => -270f,
                _ => 0f
            };
        }
        
        private void RecalculateOccupiedCells()
        {
            _occupiedCells.Clear();

            for (int x = 0; x < Size.x; x++)
                for (int y = 0; y < Size.y; y++)
                {
                    _occupiedCells.Add(_position + new Vector2Int(x, y));
                }
        }

        public void Dispose()
        {
            _disposables?.Dispose();
            if (_visualInstance != null)
            {
                Addressables.ReleaseInstance(_visualInstance);
                _visualInstance = null;
                _visualBuildView = null;
            }
        }
    }
}