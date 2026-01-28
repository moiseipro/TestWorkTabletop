using System;
using System.Collections.Generic;
using Build;
using UnityEngine;
using UnityEngine.UI;
using VContainer;
using VContainer.Unity;

namespace UI.Build
{
    public class UIStructureSelector : MonoBehaviour
    {
        [Inject] private IObjectResolver _objectResolver;
        [Inject] private BuildService _buildService;
        
        [SerializeField] private StructureDefinitionSO[] _structureDefinitions;
        [SerializeField] private Button _structureSelectButtonPrefab;
        [SerializeField] private RectTransform _content;
        [SerializeField] private Button _removeStateButton;
        
        private List<Button> _structureButtons = new List<Button>();

        private void Awake()
        {
            foreach (var structureDefinition in _structureDefinitions)
            {
                var structureButton = Instantiate(_structureSelectButtonPrefab, _content);
                structureButton.image.sprite = structureDefinition.StructureData.SpriteIcon;
                structureButton.onClick.AddListener(() =>
                {
                    _buildService.StartBuild(structureDefinition.StructureData);
                });
                _structureButtons.Add(structureButton);
            }
            _removeStateButton.onClick.AddListener(() =>
            {
                _buildService.StartRemove();
            });
        }
    }
}