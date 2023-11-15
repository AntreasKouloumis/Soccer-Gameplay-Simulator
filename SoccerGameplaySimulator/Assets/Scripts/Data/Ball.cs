using System;
using UnityEngine;
using Utilities;

namespace Data
{
    /// <summary>
    /// Ball data during a soccer game.
    /// </summary>
    [Serializable]
    public class Ball : Visualizable
    {
        public int Timestamp;
        public int Speed;
        public int TeamSide;
        public int JerseyNumber;
        public TrackableBallContext TrackableBallContext;
        
        public override string Name => $"Ball";
        
        public override PrimitiveType PrimitiveType => PrimitiveType.Sphere;
        
        public override Color Color { get => color; set => color = value; }
    }
}