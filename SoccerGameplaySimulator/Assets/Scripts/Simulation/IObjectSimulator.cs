using System;
using System.Collections.Generic;
using Utilities;

namespace Simulation
{
    public interface IObjectSimulator
    {
        event EventHandler<SimulationEventArgs> OnObjectsSimulated;
        event EventHandler<SimulatedObjectEventArgs> OnObjectSimulated;
        
        public void SimulateObjects(List<Visualizable> visualizables);

        public void SimulateObject(Visualizable visualizable);
        
        public void ClearSimulation();
    }
}