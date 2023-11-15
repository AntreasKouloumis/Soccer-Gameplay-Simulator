using System;
using TMPro;
using UnityEngine;
using Utilities;

namespace Simulation
{
    /// <summary>
    /// Object that is simulated out of a visualizable object.
    /// </summary>
    [Serializable]
    public class SimulatedObject
    {
        public GameObject GameObject { get; private set; }

        public Visualizable Visualizable { get; private set; }
        
        public TextMeshPro TextMeshPro { get; private set; }

        public int Id => Visualizable.Id;

        public Transform Transform => GameObject.transform;

        public SimulatedObject(Visualizable visualizable)
        {
            Visualizable = visualizable;
            GameObject = GameObject.CreatePrimitive(Visualizable.PrimitiveType);
            GameObject.name = Visualizable.Name;

            InitializeMaterial();
            InitializeTextMesh();
        }

        /// <summary>
        /// Initializes the material color of the gameObject.
        /// </summary>
        private void InitializeMaterial()
        {
            Renderer renderer = GameObject.GetComponent<Renderer>();
            renderer.material.color = Visualizable.Color;
        }

        /// <summary>
        /// Initializes the TextMeshPro text on a child gameObject.
        /// </summary>
        private void InitializeTextMesh()
        {
            if (Visualizable.Decal == string.Empty) return;
            
            GameObject decalObject = new GameObject($"Decal: {Visualizable.Decal}");
            TextMeshPro = decalObject.AddComponent<TextMeshPro>();
            TextMeshPro.transform.SetParent(GameObject.transform);
            TextMeshPro.text = Visualizable.Decal;
            
            TextMeshPro.transform.position = new Vector3(0, 1.5f, 0);
            TextMeshPro.alignment = TextAlignmentOptions.Center;
            TextMeshPro.fontSize = 10;
        }
    }
}