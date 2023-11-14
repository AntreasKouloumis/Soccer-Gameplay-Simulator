using System;
using UnityEngine;
using Random = System.Random;

namespace Utilities
{
    [Serializable]
    public class Visualizable : Locatable
    {
        private Random random = new Random();
            
        public virtual PrimitiveType GetVisual() => PrimitiveType.Cube;

        public virtual Color GetColor() => 
            new Color(random.Next(256), random.Next(256), random.Next(256));
        
        public virtual string GetDecal() => string.Empty;
    }
}