using System.Collections.Generic;
using Utilities;

namespace Gameplay
{
    public class DefaultObjectSimulator : IObjectSimulator
    {
        private Simulation simulation;
        
        public void SimulateObjects(List<Visualizable> visualizables)
        {
            for (int i = 0; i < visualizables.Count; i++)
            {
                SimulateObject(visualizables[i]);
                
                // on last object simulated event throw on objects simulated event
            }
        }

        private void SimulateObject(Visualizable visualizable)
        {
            SimulatedObject simulatedObject = simulation.GetSimulatedObjectById(visualizable.Id);
            if (simulatedObject == null)
            {
                simulatedObject = new SimulatedObject(visualizable);
                simulation.simulatedObjects.Add(simulatedObject);
            }
            
            simulatedObject.transform.position = visualizable.PositionVector3;
            
            // on object simulated event
        }
    }
}