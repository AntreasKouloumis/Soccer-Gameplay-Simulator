using System;
using System.Collections.Generic;
using Data;
using Utilities;

namespace Simulation
{
    /// <summary>
    /// Simulator of a frame of soccer gameplay.
    /// </summary>
    public class FrameSimulator
    {
        private IObjectSimulator objectSimulator;
        
        public event EventHandler<FrameEventArgs> OnFrameSimulated;

        private EventHandler<SimulationEventArgs> onObjectsSimulated;
        
        public FrameSimulator(IObjectSimulator objectSimulator)
        {
            this.objectSimulator = objectSimulator;
        }

        /// <summary>
        /// Simulates all the visualizable objects from the frame.
        /// </summary>
        /// <param name="frame">Frame from which to simulate all the visualizable objects.</param>
        public void SimulateFrame(Frame frame)
        {
            List<Visualizable> visualizables = new List<Visualizable>();
            visualizables.Add(frame.Ball);
            visualizables.AddRange(frame.Persons);

            onObjectsSimulated = (sender, e) => OnFrameObjectsSimulated(frame, sender, e);
            objectSimulator.OnObjectsSimulated += onObjectsSimulated;
            
            objectSimulator.SimulateObjects(visualizables);
        }

        /// <summary>
        /// Invokes an event once all the visualizable objects present in the frame have been simulated.
        /// </summary>
        /// <param name="frame">Frame from which all the visualizable objects were simulated.</param>
        /// <param name="sender">Sender of the event.</param>
        /// <param name="e">Event arguments containing a complete simulation.</param>
        private void OnFrameObjectsSimulated(Frame frame, object sender, SimulationEventArgs e)
        {
            objectSimulator.OnObjectsSimulated -= onObjectsSimulated;
            OnFrameSimulated?.Invoke(this, new FrameEventArgs(frame));
        }
        
        /// <summary>
        /// Clears all simulated objects in the simulation.
        /// </summary>
        public void ClearSimulation()
        {
            objectSimulator.ClearSimulation();
        }
    }
}