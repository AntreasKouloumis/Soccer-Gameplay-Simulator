using System;
using System.Collections.Generic;
using Utilities;

namespace Simulation
{
    /// <summary>
    /// Object simulator interface.
    /// </summary>
    public interface IObjectSimulator
    {
        event EventHandler<SimulationEventArgs> OnObjectsSimulated;
        event EventHandler<SimulatedObjectEventArgs> OnObjectSimulated;
        
        /// <summary>
        /// Simulates a list of visualizable objects.
        /// </summary>
        /// <param name="visualizables">Visualizable objects to simulate.</param>
        public void SimulateObjects(List<Visualizable> visualizables);

        /// <summary>
        /// Simulates a single visualizable object.
        /// </summary>
        /// <param name="visualizable">Visualizable object to simulate.</param>
        public void SimulateObject(Visualizable visualizable);
        
        /// <summary>
        /// Clears all simulated objects in the simulation.
        /// </summary>
        public void ClearSimulation();
    }
}