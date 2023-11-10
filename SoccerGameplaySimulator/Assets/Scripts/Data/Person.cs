using System;
using UnityEngine;

namespace Data
{
    [Serializable]
    public class Person : VisualObject
    {
        public int Id;
        public int Timestamp;
        public int Speed;
        public int TeamSide;
        public int JerseyNumber;
        public AnimationContext AnimationContext;
        public PersonContext PersonContext;
        
        public override PrimitiveType GetVisual() => PrimitiveType.Capsule;
    }
}