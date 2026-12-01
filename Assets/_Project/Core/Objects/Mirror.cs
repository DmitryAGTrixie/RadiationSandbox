using Unity.Mathematics;

namespace Radiation.Core.Objects
{
    public class Mirror : FieldObject
    {
        
        public float3 HitNormal { get; private set; }

        public override bool Intersect(float3 rayOrigin, float3 rayDir, float maxDistance, out float entryDistance, out float exitDistance)
        {
            entryDistance = 0f;
            exitDistance = 0f;

            float3 localOrigin = math.mul(math.inverse(Rotation), rayOrigin - Position);
            float3 localDir = math.mul(math.inverse(Rotation), rayDir);

            float3 boxMin = -Size * 0.5f;
            float3 boxMax = Size * 0.5f;

            float3 tMin = (boxMin - localOrigin) / localDir;
            float3 tMax = (boxMax - localOrigin) / localDir;

            float3 t1 = math.min(tMin, tMax);
            float3 t2 = math.max(tMin, tMax);

            float tNear = math.max(math.max(t1.x, t1.y), t1.z);
            float tFar = math.min(math.min(t2.x, t2.y), t2.z);

            if (tNear <= tFar && tFar > 0 && tNear < maxDistance)
            {
                entryDistance = math.max(0, tNear);
                exitDistance = tFar;

                
                float3 localNormal = float3.zero;
                if (tNear == t1.x) localNormal = new float3(localDir.x < 0 ? 1 : -1, 0, 0);
                else if (tNear == t1.y) localNormal = new float3(0, localDir.y < 0 ? 1 : -1, 0);
                else localNormal = new float3(0, 0, localDir.z < 0 ? 1 : -1);

                
                HitNormal = math.mul(Rotation, localNormal);

                return true;
            }
            return false;
        }

        
        public float3 Reflect(float3 incomingDir, float3 hitNormal)
        {
            return incomingDir - 2f * math.dot(incomingDir, hitNormal) * hitNormal;
        }
    }
}