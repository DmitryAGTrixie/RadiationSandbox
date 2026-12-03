using UnityEngine;
using Radiation.Core.Objects;
using Unity.Mathematics;

namespace Radiation.Simulation.Authoring
{
    public enum ObjectType
    {
        Blocker,
        Attenuator,
        Mirror,
        Dosimeter,
        Magnet,
        Moderator,
        SecondarySource 
    }

    public class FieldObjectView : MonoBehaviour
    {
        public ObjectType Type = ObjectType.Blocker;

        [Header("Настройки для Attenuator (Бетона/Стекла)")]
        public float Density = 2.4f;
        public float AttenuationCoeff = 0.5f;

        [Header("Настройки для Magnet (Магнита)")]
        public Vector3 MagneticField = new Vector3(0, 1, 0);
        public float MagnetStrength = 5f;

        [Header("Настройки для Moderator (Газовой зоны)")]
        public float Drag = 2f;

        [Header("Настройки для SecondarySource (Графита)")]
        public float Threshold = 100f;      
        public float EmissionRate = 200f;   
        public float CooldownRate = 10f;    

        public FieldObject CoreObject { get; private set; }

        void Awake()
        {
            SyncMathObject();
        }

        void Update()
        {
            if (CoreObject == null) return;
            Vector3 pos = transform.position;
            CoreObject.Position = new float3(pos.x, pos.y, pos.z);
            Quaternion rot = transform.rotation;
            CoreObject.Rotation = new quaternion(rot.x, rot.y, rot.z, rot.w);
        }

        private void SyncMathObject()
        {
            Vector3 baseSize = Vector3.one;
            Vector3 baseCenter = Vector3.zero;

            BoxCollider col = GetComponent<BoxCollider>();
            if (col != null)
            {
                baseSize = col.size;
                baseCenter = col.center;
            }
            else
            {
                MeshFilter mf = GetComponent<MeshFilter>();
                if (mf != null && mf.sharedMesh != null)
                {
                    baseSize = mf.sharedMesh.bounds.size;
                    baseCenter = mf.sharedMesh.bounds.center;
                }
            }

            Vector3 scale = transform.lossyScale;
            Vector3 worldSize = new Vector3(
                baseSize.x * Mathf.Abs(scale.x),
                baseSize.y * Mathf.Abs(scale.y),
                baseSize.z * Mathf.Abs(scale.z)
            );

            Vector3 worldCenterOffset = transform.rotation * Vector3.Scale(baseCenter, scale);

            if (Type == ObjectType.Blocker)
                CoreObject = new Blocker { Size = new float3(worldSize.x, worldSize.y, worldSize.z) };
            else if (Type == ObjectType.Attenuator)
                CoreObject = new Attenuator { Size = new float3(worldSize.x, worldSize.y, worldSize.z), Density = Density, AttenuationCoeff = AttenuationCoeff };
            else if (Type == ObjectType.Mirror)
                CoreObject = new Mirror { Size = new float3(worldSize.x, worldSize.y, worldSize.z) };
            else if (Type == ObjectType.Dosimeter)
                CoreObject = new Dosimeter { Size = new float3(worldSize.x, worldSize.y, worldSize.z) };
            else if (Type == ObjectType.Magnet)
                CoreObject = new Magnet { Size = new float3(worldSize.x, worldSize.y, worldSize.z), MagneticField = new float3(MagneticField.x, MagneticField.y, MagneticField.z), Strength = MagnetStrength };
            else if (Type == ObjectType.Moderator)
                CoreObject = new Moderator { Size = new float3(worldSize.x, worldSize.y, worldSize.z), Drag = Drag };
            else if (Type == ObjectType.SecondarySource)
                CoreObject = new SecondarySource
                {
                    Size = new float3(worldSize.x, worldSize.y, worldSize.z),
                    Threshold = Threshold,
                    EmissionRate = EmissionRate,
                    CooldownRate = CooldownRate
                };

            Vector3 worldPos = transform.position + worldCenterOffset;
            CoreObject.Position = new float3(worldPos.x, worldPos.y, worldPos.z);
        }

        private void OnDrawGizmos()
        {
            BoxCollider col = GetComponent<BoxCollider>();
            Vector3 baseSize = col != null ? col.size : Vector3.one;
            Vector3 baseCenter = col != null ? col.center : Vector3.zero;

            if (col == null)
            {
                MeshFilter mf = GetComponent<MeshFilter>();
                if (mf != null && mf.sharedMesh != null)
                {
                    baseSize = mf.sharedMesh.bounds.size;
                    baseCenter = mf.sharedMesh.bounds.center;
                }
            }

            Color gizmoColor = Color.red;
            if (Type == ObjectType.Attenuator) gizmoColor = Color.blue;
            if (Type == ObjectType.Mirror) gizmoColor = Color.green;
            if (Type == ObjectType.Dosimeter) gizmoColor = Color.yellow;
            if (Type == ObjectType.Magnet) gizmoColor = Color.magenta;
            if (Type == ObjectType.Moderator) gizmoColor = Color.cyan;
            if (Type == ObjectType.SecondarySource) gizmoColor = new Color(1f, 0.5f, 0f); 

            Gizmos.color = new Color(gizmoColor.r, gizmoColor.g, gizmoColor.b, 0.3f);
            Gizmos.matrix = Matrix4x4.TRS(transform.TransformPoint(baseCenter), transform.rotation, transform.lossyScale);
            Gizmos.DrawWireCube(Vector3.zero, baseSize * 1.01f);

            Gizmos.color = new Color(gizmoColor.r, gizmoColor.g, gizmoColor.b, 0.1f);
            Gizmos.DrawCube(Vector3.zero, baseSize * 1.01f);
        }
    }
}