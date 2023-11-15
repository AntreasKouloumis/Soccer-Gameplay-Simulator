using System;
using UnityEngine;
using Random = System.Random;

namespace Utilities
{
    [Serializable]
    public class Visualizable : Locatable
    {
        public virtual PrimitiveType PrimitiveType => PrimitiveType.Cube;

        protected Random random = new Random();

        protected Color color = Color.white;

        public virtual Color Color { get => GenerateRandomColor(); set => color = value; }

        public virtual string Decal => string.Empty;

        private Color GenerateRandomColor() => new Color(
            random.Next(256),
            random.Next(256),
            random.Next(256));
    }
}