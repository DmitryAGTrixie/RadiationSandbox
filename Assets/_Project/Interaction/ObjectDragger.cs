using UnityEngine;

namespace Radiation.Interaction
{
    public class ObjectDragger : MonoBehaviour
    {
        private Camera _cam;
        private GameObject _selectedObject;
        private Vector3 _offset;
        private float _zCoord;

        
        private Renderer _lastRenderer;
        private Color _originalColor;

        void Start()
        {
            _cam = GetComponent<Camera>();
        }

        void Update()
        {
            
            if (Input.GetMouseButtonDown(0))
            {
                Ray ray = _cam.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    
                    if (hit.collider != null && hit.collider.GetComponent<Radiation.Simulation.Authoring.FieldObjectView>() != null)
                    {
                        _selectedObject = hit.collider.gameObject;

                        
                        _lastRenderer = _selectedObject.GetComponent<Renderer>();
                        if (_lastRenderer != null)
                        {
                            _originalColor = _lastRenderer.material.color;
                            _lastRenderer.material.color = Color.yellow;
                        }

                        
                        _zCoord = _cam.WorldToScreenPoint(_selectedObject.transform.position).z;
                        _offset = _selectedObject.transform.position - GetMouseWorldPos();
                    }
                }
                else
                {
                    Deselect();
                }
            }

            
            if (Input.GetMouseButton(0) && _selectedObject != null)
            {
                _selectedObject.transform.position = GetMouseWorldPos() + _offset;

                
                var fov = _selectedObject.GetComponent<Radiation.Simulation.Authoring.FieldObjectView>();
                if (fov != null)
                {
                    
                }
            }

            
            if (Input.GetMouseButtonUp(0))
            {
                Deselect();
            }
        }

        private Vector3 GetMouseWorldPos()
        {
            Vector3 mousePoint = Input.mousePosition;
            mousePoint.z = _zCoord;
            return _cam.ScreenToWorldPoint(mousePoint);
        }

        private void Deselect()
        {
            if (_lastRenderer != null)
            {
                _lastRenderer.material.color = _originalColor;
                _lastRenderer = null;
            }
            _selectedObject = null;
        }
    }
}