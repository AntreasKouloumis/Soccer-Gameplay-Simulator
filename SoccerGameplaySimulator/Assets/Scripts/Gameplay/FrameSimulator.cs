using System.Collections.Generic;
using Data;
using Utilities;

namespace Gameplay
{
    public class FrameSimulator
    {
        private IObjectSimulator objectSimulator;
        
        public FrameSimulator(IObjectSimulator objectSimulator)
        {
            this.objectSimulator = objectSimulator;
        }

        public void SimulateFrame(Frame frame)
        {
            List<Visualizable> visualizables = new List<Visualizable>();
            visualizables.Add(frame.Ball);
            visualizables.AddRange(frame.Persons);

            // subscribe to on objects simulated event
            
            objectSimulator.SimulateObjects(visualizables);
        }

        private void OnFrameSimulated()
        {
            // unsubscribe from on objects simulated event
            
            // on frame simulated event
        }
    }
}