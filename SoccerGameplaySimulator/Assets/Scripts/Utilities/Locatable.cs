using System;
using UnityEngine;

namespace Utilities
{
    /// <summary>
    /// Object that can be located with a physical point in the world.
    /// </summary>
    [Serializable]
    public class Locatable : Identifiable
    {
        public float[] Position;
        
        public virtual Vector3 PositionVector3 => new Vector3(
            Position.Length > 0 ? Position[0] : 0, 
            Position.Length > 1 ? Position[1] : 0, 
            Position.Length > 2 ? Position[2] : 0);
    }
}