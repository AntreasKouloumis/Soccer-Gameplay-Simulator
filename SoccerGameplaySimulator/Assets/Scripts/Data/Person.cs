using System;
using UnityEngine;
using Utilities;

namespace Data
{
    [Serializable]
    public class Person : Visualizable
    {
        public int Timestamp;
        public int Speed;
        public int TeamSide;
        public int JerseyNumber;
        public AnimationContext AnimationContext;
        public PersonContext PersonContext;
        
        public override PrimitiveType GetVisual() => PrimitiveType.Capsule;
    }
}