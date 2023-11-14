using System;
using System.Collections.Generic;
using UnityEngine;
using Utilities;

namespace Simulation
{
    public class DefaultObjectSimulator : IObjectSimulator
    {
        private Transform simulationContainer;
        
        private string materialPath;
        
        private Simulation simulation = new Simulation();

        public event EventHandler<SimulationEventArgs> OnObjectsSimulated;
        public event EventHandler<SimulatedObjectEventArgs> OnObjectSimulated;

        public DefaultObjectSimulator(Transform simulationContainer, string materialPath)
        {
            this.simulationContainer = simulationContainer;
            this.materialPath = materialPath;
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

        private void SimulateObject(Visualizable visualizable)
        {
            SimulatedObject simulatedObject = simulation.GetSimulatedObjectById(visualizable.Id);
            if (simulatedObject == null)
            {
                simulatedObject = new SimulatedObject(visualizable, materialPath);
                simulatedObject.transform.parent = simulationContainer;
                simulation.simulatedObjects.Add(simulatedObject);
            }
            
            simulatedObject.transform.position = visualizable.PositionVector3;
            
            OnObjectSimulated?.Invoke(this, new SimulatedObjectEventArgs(simulatedObject));
        }

        private void OnLastObjectSimulated(object sender, SimulatedObjectEventArgs e)
        {
            OnObjectSimulated -= OnLastObjectSimulated;
            OnObjectsSimulated?.Invoke(this, new SimulationEventArgs(simulation));
        }
    }
}