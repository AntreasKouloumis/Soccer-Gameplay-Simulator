using System.Collections.Generic;
using System.Linq;

namespace Simulation
{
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
    }
}