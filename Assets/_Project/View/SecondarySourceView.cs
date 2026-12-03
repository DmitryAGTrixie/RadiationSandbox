using UnityEngine;
using Radiation.Core.Objects;

namespace Radiation.View
{
    [RequireComponent(typeof(MeshRenderer))]
    public class SecondarySourceView : MonoBehaviour
    {
        private SecondarySource _secondarySource;
        private MeshRenderer _renderer;
        private MaterialPropertyBlock _propertyBlock;

        public void Initialize(SecondarySource source)
        {
            _secondarySource = source;
        }

        void Start()
        {
            _renderer = GetComponent<MeshRenderer>();
            _propertyBlock = new MaterialPropertyBlock();
        }

        void Update()
        {
            if (_secondarySource == null) return;

            Color targetColor = _secondarySource.IsEmitting ? new Color(1f, 0.2f, 0f) : Color.white;

            _renderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetColor("_BaseColor", targetColor);
            _renderer.SetPropertyBlock(_propertyBlock);
        }
    }
}