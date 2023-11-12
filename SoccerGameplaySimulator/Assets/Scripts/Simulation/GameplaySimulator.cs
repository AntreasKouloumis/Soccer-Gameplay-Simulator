using System.Collections;
using Data;
using UnityEngine;

namespace Simulation
{
    public class GameplaySimulator : MonoBehaviour
    {
        [SerializeField, TextArea, Tooltip("Path of JSON file containing the gameplay sequence to simulate.")]
        private string sequenceJSONFilePath;

        private Sequence sequence;

        private FrameSimulator frameSimulator;
        
        private int currentFrameIndex;
        private IEnumerator gameplaySimulation;

        private void Start()
        {
            GetSequence();
            InitializeDependencies();
            InitializeSimulation();
        }

        private void OnDestroy()
        {
            frameSimulator.OnFrameSimulated -= OnFrameSimulated;
        }

        [ContextMenu("GetSequence")]
        private void GetSequence()
        {
            sequence = JSONReader.ReadSequenceJSONFile(sequenceJSONFilePath);
        }

        private void InitializeDependencies()
        {
            frameSimulator = new FrameSimulator(new DefaultObjectSimulator());
            frameSimulator.OnFrameSimulated += OnFrameSimulated;
        }

        private void InitializeSimulation()
        {
            currentFrameIndex = 0;
            if (gameplaySimulation != null)
                StopCoroutine(gameplaySimulation);
            gameplaySimulation = SimulateGameplay();
            StartCoroutine(gameplaySimulation);
        }

        private IEnumerator SimulateGameplay()
        {
            float startingTime = sequence.InitialTimestampUTC;
            float endingTime = sequence.FinalTimestampUTC;
            float elapsedTime = startingTime;
            while (elapsedTime <= endingTime)
            {
                Frame currentFrame = sequence.GetFrameByIndex(currentFrameIndex);
                if (elapsedTime >= currentFrame.TimestampUTC)
                {
                    SimulateFrame(currentFrame);
                    currentFrameIndex++;
                }
                elapsedTime += Time.deltaTime;
                yield return null;
            }
        }
        
        private void SimulateFrame(Frame frame)
        {
            frameSimulator.SimulateFrame(frame);
        }

        private void SimulateFrame(int frameIndex)
        {
            frameSimulator.SimulateFrame(sequence.GetFrameByIndex(frameIndex));
        }

        private void OnFrameSimulated(object sender, FrameEventArgs e)
        {
            Debug.Log($"GameplaySimulator: Frame {e.Frame.FrameCount} was simulated.");
        }
    }
}