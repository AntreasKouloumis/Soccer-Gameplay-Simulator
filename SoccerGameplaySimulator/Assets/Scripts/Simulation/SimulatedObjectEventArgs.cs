using System;

namespace Simulation
{
    public class SimulatedObjectEventArgs : EventArgs
    {
        public SimulatedObject SimulatedObject { get; set; }

        public SimulatedObjectEventArgs(SimulatedObject simulatedObject)
        {
            SimulatedObject = simulatedObject;
        }
    }
}