using UnityEngine;

namespace Build
{
    public class BuildView : MonoBehaviour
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

        public void SetState(StructureStateType stateType)
        {
            var color = _spriteRenderer.color;
            switch (stateType)
            {
                case StructureStateType.Ghost:
                    color.a = 0.5f;
                    _spriteRenderer.color = color;
                    break;
                case StructureStateType.Solid:
                    color.a = 1f;
                    _spriteRenderer.color = color;
                    break;
            }
        }
    }
}