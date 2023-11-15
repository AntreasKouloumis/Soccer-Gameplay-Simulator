using System;
using System.Collections.Generic;
using System.Linq;

namespace Simulation
{
    /// <summary>
    /// Assortment of simulation objects comprising the simulation.
    /// </summary>
    [Serializable]
    public class Simulation
    {
        public List<SimulatedObject> simulatedObjects { get; set; } = new List<SimulatedObject>();

        public Simulation()
        {
            
        }
        
        public Simulation(IEnumerable<SimulatedObject> simulatedObjects)
        {
            this.simulatedObjects = simulatedObjects.ToList();
        }

        public SimulatedObject GetSimulatedObjectById(int id)
            => simulatedObjects.FirstOrDefault(simulatedObject => simulatedObject.Id == id);

        /// <summary>
        /// Destroys all gameObjects and clears the simulatedObjects list.
        /// </summary>
        public void Clear()
        {
            for (int i = 0; i < simulatedObjects.Count; i++)
            {
                UnityEngine.Object.Destroy(simulatedObjects[i].GameObject);
                simulatedObjects[i] = null;
            }
            simulatedObjects.Clear();
        }
    }
}