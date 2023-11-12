using UnityEngine;
using Utilities;

namespace Gameplay
{
    public class SimulatedObject
    {
        public GameObject GameObject { get; private set; }
        
        public Visualizable Visualizable { get; private set; }

        public int Id => Visualizable.Id;

        public Transform transform => GameObject.transform;

        public SimulatedObject(Visualizable visualizable)
        {
            GameObject = GameObject.CreatePrimitive(visualizable.GetVisual());
            Visualizable = visualizable;
        }
    }
}