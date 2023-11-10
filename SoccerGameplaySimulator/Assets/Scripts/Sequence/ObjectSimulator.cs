using Data;
using UnityEngine;

namespace Sequence
{
    public class ObjectSimulator : MonoBehaviour
    {
        public GameObject SimulateObject(VisualObject visualObject)
        {
            GameObject simulatedObject = GameObject.CreatePrimitive(visualObject.GetVisual());
            simulatedObject.transform.position = visualObject.PositionVector3;
            return simulatedObject;
        }
    }
}