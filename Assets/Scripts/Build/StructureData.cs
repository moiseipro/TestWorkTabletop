using System;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace WorldGrid
{
    [Serializable]
    public sealed class StructureData
    {
        [JsonProperty] [field:SerializeField] public string Name { get; private set; }
        [JsonIgnore] [field:SerializeField] public Vector2Int Size { get; private set; }
        [JsonIgnore] [field:SerializeField] public Sprite SpriteIcon { get; private set; }
        [JsonIgnore] [field:SerializeField] public AssetReferenceGameObject Prefab { get; private set; }
        [JsonIgnore] [field:SerializeField] public bool CanRotate { get; private set; }

    }
}