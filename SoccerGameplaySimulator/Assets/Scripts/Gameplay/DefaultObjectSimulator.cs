using Data;
using UnityEngine;

namespace Gameplay
{
    public class DefaultObjectSimulator : IObjectSimulator
    {
        // function for spawning, need one for moving
        public GameObject SimulateObject(VisualObject visualObject)
        {
            GameObject simulatedObject = GameObject.CreatePrimitive(visualObject.GetVisual());
            simulatedObject.transform.position = visualObject.PositionVector3;
            return simulatedObject;
        }
    }
}