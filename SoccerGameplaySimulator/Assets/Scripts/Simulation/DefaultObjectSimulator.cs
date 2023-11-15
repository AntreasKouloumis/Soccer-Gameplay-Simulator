using System;
using System.Collections.Generic;
using UnityEngine;
using Utilities;

namespace Simulation
{
    /// <summary>
    /// Default implementation of an object simulator using simulated objects.
    /// </summary>
    public class DefaultObjectSimulator : IObjectSimulator
    {
        private Transform simulationContainer;
        
        private Simulation simulation = new Simulation();

        public event EventHandler<SimulationEventArgs> OnObjectsSimulated;
        public event EventHandler<SimulatedObjectEventArgs> OnObjectSimulated;

        public DefaultObjectSimulator(Transform simulationContainer)
        {
            this.simulationContainer = simulationContainer;
        }

        public void SimulateObjects(List<Visualizable> visualizables)
        {
            for (int i = 0; i < visualizables.Count; i++)
            {
                if (i == visualizables.Count - 1)
                    OnObjectSimulated += OnLastObjectSimulated;
                
                SimulateObject(visualizables[i]);
            }
        }

        public void SimulateObject(Visualizable visualizable)
        {
            SimulatedObject simulatedObject = simulation.GetSimulatedObjectById(visualizable.Id);
            if (simulatedObject == null)
            {
                simulatedObject = new SimulatedObject(visualizable);
                simulatedObject.Transform.parent = simulationContainer;
                simulation.simulatedObjects.Add(simulatedObject);
            }
            
            simulatedObject.Transform.position = visualizable.PositionVector3;
            
            OnObjectSimulated?.Invoke(this, new SimulatedObjectEventArgs(simulatedObject));
        }

        private void OnLastObjectSimulated(object sender, SimulatedObjectEventArgs e)
        {
            OnObjectSimulated -= OnLastObjectSimulated;
            OnObjectsSimulated?.Invoke(this, new SimulationEventArgs(simulation));
        }

        public void ClearSimulation()
        {
            simulation.Clear();
        }
    }
}