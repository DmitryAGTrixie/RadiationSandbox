using Unity.Mathematics;

namespace Radiation.Core.Objects
{
    public class SecondarySource : Dosimeter
    {
        
        public float Threshold = 100f;
        
        public float EmissionRate = 200f;
        
        public float CooldownRate = 10f;

        public bool IsEmitting => AccumulatedDose >= Threshold;
    }
}