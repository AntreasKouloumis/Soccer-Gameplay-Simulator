using System;

namespace Simulation
{
    public class SimulationEventArgs : EventArgs
    {
        public Simulation Simulation { get; set; }

        public SimulationEventArgs(Simulation simulation)
        {
            Simulation = simulation;
        }
    }
}