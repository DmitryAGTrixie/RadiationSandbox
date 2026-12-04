using System;

namespace Radiation.Core.Events
{
    public static class SimulationEvents
    {
        
        public static Action<float, float, float, int, int> OnStatsUpdated;
    }
}