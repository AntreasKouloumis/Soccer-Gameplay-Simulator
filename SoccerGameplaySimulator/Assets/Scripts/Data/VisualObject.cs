using System;
using UnityEngine;

namespace Data
{
    [Serializable]
    public class VisualObject : SpatialObject
    {
        public virtual PrimitiveType GetVisual() => PrimitiveType.Cube;
    }
}