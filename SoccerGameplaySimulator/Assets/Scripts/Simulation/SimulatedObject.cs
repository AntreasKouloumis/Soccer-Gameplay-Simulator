using System;
using TMPro;
using UnityEngine;
using Utilities;

namespace Simulation
{
    [Serializable]
    public class SimulatedObject
    {
        public GameObject GameObject { get; private set; }

        public Visualizable Visualizable { get; private set; }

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

        private void InitializeMaterial()
        {
            Renderer renderer = GameObject.GetComponent<Renderer>();
            renderer.material.color = Visualizable.Color;
        }

        private void InitializeTextMesh()
        {
            if (Visualizable.Decal == string.Empty) return;
            
            GameObject decalObject = new GameObject($"Decal: {Visualizable.Decal}");
            TextMeshPro textMeshPro = decalObject.AddComponent<TextMeshPro>();
            textMeshPro.transform.SetParent(GameObject.transform);
            textMeshPro.text = Visualizable.Decal;
            
            textMeshPro.transform.position = new Vector3(0, 1.5f, 0);
            textMeshPro.alignment = TextAlignmentOptions.Center;
            textMeshPro.fontSize = 10;
        }
    }
}