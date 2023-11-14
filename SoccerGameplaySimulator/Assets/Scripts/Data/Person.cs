using System;
using Simulation;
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
        public PersonRole PersonRole => TeamSide == 0 ? PersonRole.Referee : PersonRole.Player;
        public Color TeamColor = Color.white;
        
        public override string GetName() => $"{PersonRole}: {JerseyNumber}";
        
        public override PrimitiveType GetVisual() => PrimitiveType.Capsule;
        
        public override Color GetColor() => TeamColor;
        
        public override string GetDecal() => JerseyNumber.ToString();
    }
}