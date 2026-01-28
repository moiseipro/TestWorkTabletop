using System;
using JetBrains.Annotations;
using Newtonsoft.Json;
using UnityEngine;

namespace WorldGrid
{
    public enum CellStateType { Empty, Occupied, Invalid, Preview }
    
    [Serializable]
    public sealed class GridCell
    {
        [JsonProperty] public Vector2Int Position;
        [JsonProperty] public CellStateType StateType;

        [JsonIgnore] public bool IsEmpty => StateType == CellStateType.Empty;
        [JsonIgnore] public bool IsOccupied => StateType == CellStateType.Occupied;
        
    }
}