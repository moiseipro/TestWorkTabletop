using System.Collections.Generic;
using JetBrains.Annotations;
using R3;
using UnityEngine;

namespace WorldGrid
{
    public class GridState
    {
        public Vector2Int HoveredCell { get; set; }
        public Vector2Int SelectedCell { get; set; }
        public Dictionary<Vector2Int, GridCell> Cells { get; }
    }
}