using Data;

namespace Gameplay
{
    public class FrameSimulator
    {
        private IObjectSimulator objectSimulator;
        
        public FrameSimulator(IObjectSimulator objectSimulator)
        {
            this.objectSimulator = objectSimulator;
        }

        // function for spawning
        public void InitializeFrameSimulation(Frame initialframe)
        {
            objectSimulator.SimulateObject(initialframe.Ball);
            for (int i = 0; i < initialframe.Persons.Count; i++)
            {
                objectSimulator.SimulateObject(initialframe.Persons[i]);
            }
        }
        
        // function for moving
        public void SimulateFrame(Frame frame)
        {

        }
    }
}