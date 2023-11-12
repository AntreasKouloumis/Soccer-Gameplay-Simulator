using System;
using UnityEngine;

namespace Utilities
{
    [Serializable]
    public class Visualizable : Locatable
    {
        public virtual PrimitiveType GetVisual() => PrimitiveType.Cube;
    }
}