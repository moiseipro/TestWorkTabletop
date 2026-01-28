using UnityEngine;
using WorldGrid;

namespace Build
{
    [CreateAssetMenu(fileName = "Structure Definition", menuName = "Build/Structure Definition", order = 0)]
    public class StructureDefinitionSO : ScriptableObject
    {
        [SerializeField] private StructureData _structureData;
        public StructureData StructureData => _structureData;
    }
}