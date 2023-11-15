using System;
using System.Collections.Generic;
using Data;
using Utilities;

namespace Simulation
{
    public class FrameSimulator
    {
        private IObjectSimulator objectSimulator;
        
        public event EventHandler<FrameEventArgs> OnFrameSimulated;

        private EventHandler<SimulationEventArgs> onObjectsSimulated;
        
        public FrameSimulator(IObjectSimulator objectSimulator)
        {
            this.objectSimulator = objectSimulator;
        }

        public void SimulateFrame(Frame frame)
        {
            List<Visualizable> visualizables = new List<Visualizable>();
            visualizables.Add(frame.Ball);
            visualizables.AddRange(frame.Persons);

            onObjectsSimulated = (sender, e) => OnFrameObjectsSimulated(frame, sender, e);
            objectSimulator.OnObjectsSimulated += onObjectsSimulated;
            
            objectSimulator.SimulateObjects(visualizables);
        }

        private void OnFrameObjectsSimulated(Frame frame, object sender, SimulationEventArgs e)
        {
            objectSimulator.OnObjectsSimulated -= onObjectsSimulated;
            OnFrameSimulated?.Invoke(this, new FrameEventArgs(frame));
        }
        
        public void ClearSimulation()
        {
            objectSimulator.ClearSimulation();
        }
    }
}