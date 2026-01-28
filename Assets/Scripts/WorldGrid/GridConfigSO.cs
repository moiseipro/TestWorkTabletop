using UnityEngine;

namespace WorldGrid
{
    [CreateAssetMenu(fileName = "Grid Config", menuName = "Grid Service/Grid Config")]
    public class GridConfigSO : ScriptableObject
    {
        [SerializeField] private int _gridWidth = 100;
        [SerializeField] private int _gridHeight = 100;
        [SerializeField] private float _cellSize = 1f;

        public int GridWidth => _gridWidth;
        public int GridHeight => _gridHeight;
        public float CellSize => _cellSize;
    }
}