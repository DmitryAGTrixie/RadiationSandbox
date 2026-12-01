using UnityEngine;
using Radiation.Core.Objects;
using Unity.Mathematics;

namespace Radiation.Simulation.Authoring
{
    public enum ObjectType
    {
        Blocker,
        Attenuator,
        Mirror      
    }

    public class FieldObjectView : MonoBehaviour
    {
        public ObjectType Type = ObjectType.Blocker;
        public Vector3 Size = new Vector3(1, 1, 1);

        [Header("Настройки для Attenuator (Бетона)")]
        public float Density = 2.4f;
        public float AttenuationCoeff = 0.5f;

        public FieldObject CoreObject { get; private set; }

        void Awake()
        {
            if (Type == ObjectType.Blocker)
            {
                CoreObject = new Blocker { Size = new float3(Size.x, Size.y, Size.z) };
            }
            else if (Type == ObjectType.Attenuator)
            {
                CoreObject = new Attenuator
                {
                    Size = new float3(Size.x, Size.y, Size.z),
                    Density = this.Density,
                    AttenuationCoeff = this.AttenuationCoeff
                };
            }
            else if (Type == ObjectType.Mirror)
            {
                CoreObject = new Mirror { Size = new float3(Size.x, Size.y, Size.z) };
            }

            SyncTransform();
        }

        void Update() => SyncTransform();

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
            
            Color gizmoColor = Color.red;
            if (Type == ObjectType.Attenuator) gizmoColor = Color.blue;
            if (Type == ObjectType.Mirror) gizmoColor = Color.green;

            Vector3 gizmoSize = Size * 1.01f;

            Gizmos.color = new Color(gizmoColor.r, gizmoColor.g, gizmoColor.b, 0.3f);
            Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, gizmoSize);

            Gizmos.color = new Color(gizmoColor.r, gizmoColor.g, gizmoColor.b, 0.1f);
            Gizmos.DrawCube(Vector3.zero, gizmoSize);
        }
    }
}