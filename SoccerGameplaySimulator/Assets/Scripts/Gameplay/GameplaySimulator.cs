using System;
using System.Collections.Generic;
using Data;
using UnityEngine;

namespace Gameplay
{
    public class GameplaySimulator : MonoBehaviour
    {
        [SerializeField, TextArea, Tooltip("Path of JSON file containing the gameplay sequence to simulate.")]
        private string sequenceJSONFilePath;
        
        private Sequence sequence;

        public FrameSimulator frameSimulator;

        
        private void Start()
        {
            GetSequence();
        }

        private void GetSequence()
        {
            sequence = JSONReader.ReadSequenceJSONFile(sequenceJSONFilePath);

            frameSimulator = new FrameSimulator(new DefaultObjectSimulator());
        }
    }
}