using System;
using TMPro;
using UnityEngine;
using Utilities;

namespace Simulation
{
    public class SimulatedObject
    {
        public GameObject GameObject { get; private set; }

        public Visualizable Visualizable { get; private set; }

        public int Id => Visualizable.Id;

        public Transform transform => GameObject.transform;

        public SimulatedObject(Visualizable visualizable, string materialPath)
        {
            GameObject = GameObject.CreatePrimitive(visualizable.GetVisual());
            Visualizable = visualizable;
            GameObject.name = Visualizable.GetName();

            InitializeMaterial(materialPath);
            InitializeTextMesh();
        }

        private void InitializeMaterial(string materialPath)
        {
            Renderer renderer = GameObject.GetComponent<Renderer>();
            renderer.material = Resources.Load<Material>(materialPath);
            renderer.material.color = Visualizable.GetColor();
        }

        private void InitializeTextMesh()
        {
            if (Visualizable.GetDecal() == string.Empty) return;
            
            GameObject decalObject = new GameObject($"Decal: {Visualizable.GetDecal()}");
            TextMeshPro textMeshPro = decalObject.AddComponent<TextMeshPro>();
            textMeshPro.transform.parent = GameObject.transform;
            textMeshPro.text = Visualizable.GetDecal();
            
            // TODO: Struct these properties.
            textMeshPro.transform.position = GameObject.transform.position + new Vector3(0, 1.5f, 0);
            textMeshPro.fontSize = 10;
            textMeshPro.alignment = TextAlignmentOptions.Center;
        }
    }
}