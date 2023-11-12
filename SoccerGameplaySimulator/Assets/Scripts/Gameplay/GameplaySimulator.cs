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

        private int currentFrameCount;
        private int lastFrameCount;

        private void Start()
        {
            GetSequence();
            InitializeSimulation();
        }

        [ContextMenu("GetSequence")]
        private void GetSequence()
        {
            sequence = JSONReader.ReadSequenceJSONFile(sequenceJSONFilePath);

            frameSimulator = new FrameSimulator(new DefaultObjectSimulator());
        }

        private void InitializeSimulation()
        {
            currentFrameCount = sequence.FirstFrameCount;
            lastFrameCount = sequence.LastFrameCount;
        }

        private void SimulateGameplay()
        {
        }

        private void SimulateFrame()
        {
            // subscribe to on frame simulated event
            
            frameSimulator.SimulateFrame(sequence.GetFrameByCount(currentFrameCount));
        }

        private void OnFrameSimulated()
        {
            // unsubscribe from on frame simulated event
            
            // update currentFrameCount
        }
    }
}