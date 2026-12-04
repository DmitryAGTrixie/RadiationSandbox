using UnityEngine;
using Radiation.Core.Objects;

namespace Radiation.View
{
    [RequireComponent(typeof(MeshRenderer))]
    public class DosimeterView : MonoBehaviour
    {
        public float MaxDose = 50f;        

        private Dosimeter _dosimeter;
        private MeshRenderer _renderer;
        private MaterialPropertyBlock _propertyBlock;
        private Color _originalColor;      

        public void Initialize(Dosimeter dosimeter)
        {
            _dosimeter = dosimeter;
        }

        void Start()
        {
            _renderer = GetComponent<MeshRenderer>();
            _propertyBlock = new MaterialPropertyBlock();

            
            
            if (_renderer.sharedMaterial != null)
            {
                _originalColor = _renderer.sharedMaterial.GetColor("_BaseColor");
            }
            else
            {
                _originalColor = Color.white;
            }
        }

        void Update()
        {
            if (_dosimeter == null) return;

            
            float dosePercent = Mathf.Clamp01(_dosimeter.AccumulatedDose / MaxDose);

            
            Color currentColor = Color.Lerp(_originalColor, Color.red, dosePercent);

            
            _renderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetColor("_BaseColor", currentColor);
            _renderer.SetPropertyBlock(_propertyBlock);
        }
    }
}