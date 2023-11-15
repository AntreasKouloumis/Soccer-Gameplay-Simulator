using System;
using Simulation;
using UnityEngine;
using Utilities;

namespace Data
{
    /// <summary>
    /// Person whose data is tracked during soccer game.
    /// </summary>
    [Serializable]
    public class Person : Visualizable
    {
        public int Timestamp;
        public int Speed;
        public int TeamSide;
        public int JerseyNumber;
        public AnimationContext AnimationContext;
        public PersonContext PersonContext;
        public PersonRole PersonRole => TeamSide == 0 ? PersonRole.Referee : PersonRole.Player;
        
        public override string Name => $"{PersonRole}: {JerseyNumber}";
        
        public override PrimitiveType PrimitiveType => PrimitiveType.Capsule;
        
        public override Color Color { get => color; set => color = value; }
        
        public override string Decal => JerseyNumber.ToString();
    }
}