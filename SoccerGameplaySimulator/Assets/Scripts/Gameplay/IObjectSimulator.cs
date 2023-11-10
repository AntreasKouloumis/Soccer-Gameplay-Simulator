using Data;
using UnityEngine;

namespace Gameplay
{
    public interface IObjectSimulator
    {
        public GameObject SimulateObject(VisualObject visualObject);
    }
}