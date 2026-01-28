using System;
using UnityEngine;

namespace WorldGrid
{
    public class CellView : MonoBehaviour
    {
        private Transform _transform;
        private SpriteRenderer _spriteRenderer;
        
        public Transform Transform => _transform;
        public SpriteRenderer SpriteRenderer => _spriteRenderer;

        private void Awake()
        {
            _transform = transform;
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }
}