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
        public int TeamSide; // TODO: different materials based on team controlled by gameplay simulator preferably.
        public int JerseyNumber; // TODO: add jersey numbers
        public AnimationContext AnimationContext;
        public PersonContext PersonContext;
        
        public override PrimitiveType GetVisual() => PrimitiveType.Capsule;
    }
}