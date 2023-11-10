using System;
using UnityEngine;

namespace Data
{
    [Serializable]
    public class Ball : VisualObject
    {
        public int Id;
        public int Timestamp;
        public int Speed;
        public int TeamSide;
        public int JerseyNumber;
        public TrackableBallContext TrackableBallContext;
        
        public override PrimitiveType GetVisual() => PrimitiveType.Sphere;
    }
}