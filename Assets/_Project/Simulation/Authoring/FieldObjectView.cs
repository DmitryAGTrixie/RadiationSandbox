using UnityEngine;
using Radiation.Core.Objects;
using Unity.Mathematics;

namespace Radiation.Simulation.Authoring
{
    public class FieldObjectView : MonoBehaviour
    {
        
        public Vector3 Size = new Vector3(1, 1, 1);

        
        public FieldObject CoreObject { get; private set; }

        void Awake()
        {
            
          
            CoreObject = new Blocker
            {
                Size = new float3(Size.x, Size.y, Size.z)
            };

            SyncTransform();
        }

        void Update()
        {       
            SyncTransform();
        }

        
        private void SyncTransform()
        {
            if (CoreObject == null) return;

            Vector3 pos = transform.position;
            CoreObject.Position = new float3(pos.x, pos.y, pos.z);

            Quaternion rot = transform.rotation;
            CoreObject.Rotation = new quaternion(rot.x, rot.y, rot.z, rot.w);
        }

        
        private void OnDrawGizmos()
        {
            
            Vector3 gizmoSize = Size * 1.01f;

            Gizmos.color = new Color(1f, 0f, 0f, 0.3f); 
            Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, gizmoSize); 

            Gizmos.color = new Color(1f, 0f, 0f, 0.1f); 
            Gizmos.DrawCube(Vector3.zero, gizmoSize);
        }
    }
}