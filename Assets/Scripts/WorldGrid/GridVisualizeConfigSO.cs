using UnityEngine;
using UnityEngine.AddressableAssets;

namespace WorldGrid
{
    [CreateAssetMenu(fileName = "Grid Visualize Config", menuName = "Grid Service/Grid Visualize Config", order = 0)]
    public class GridVisualizeConfigSO : ScriptableObject
    {
        [SerializeField] private AssetReferenceGameObject _gridPrefab;
        [SerializeField] private LayerMask _groundLayer;
        [SerializeField] private Color _baseCellColor;
        [SerializeField] private Color _occupedCellColor;
        [SerializeField] private Color _validPlacementColor;
        [SerializeField] private Color _invalidPlacementColor;
        
        public AssetReferenceGameObject GridPrefab => _gridPrefab;
        public LayerMask GroundLayer => _groundLayer;

        public Color BaseCellColor => _baseCellColor;

        public Color OccupedCellColor => _occupedCellColor;
        public Color ValidPlacementColor => _validPlacementColor;
        public Color InvalidPlacementColor => _invalidPlacementColor;
    }
}