using Unity.Mathematics;

namespace Radiation.Core.Objects
{
    public abstract class FieldObject
    {
        public float3 Position;
        public float3 Size;
        public quaternion Rotation = quaternion.identity;

        
        public abstract bool Intersect(float3 rayOrigin, float3 rayDir, float maxDistance, out float entryDistance, out float exitDistance);
    }
}