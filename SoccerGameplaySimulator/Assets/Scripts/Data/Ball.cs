using System;
using UnityEngine;
using Utilities;

namespace Data
{
    [Serializable]
    public class Ball : Visualizable
    {
        public int Timestamp;
        public int Speed;
        public int TeamSide;
        public int JerseyNumber;
        public TrackableBallContext TrackableBallContext;
        public Color BallColor = Color.red;
        
        public override string GetName() => $"Ball";
        
        public override PrimitiveType GetVisual() => PrimitiveType.Sphere;
        
        public override Color GetColor() => BallColor;
    }
}