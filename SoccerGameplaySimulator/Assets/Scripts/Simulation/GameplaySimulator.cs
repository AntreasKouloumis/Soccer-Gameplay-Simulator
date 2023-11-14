using System.Collections;
using Data;
using UnityEngine;

namespace Simulation
{
    public class GameplaySimulator : MonoBehaviour
    {
        [Header("Dependencies"), SerializeField, TextArea, Tooltip("Path of JSON file containing the gameplay sequence to simulate.")]
        private string sequenceJSONFilePath;

        [SerializeField, Tooltip("Container for all simulated objects.")]
        private Transform simulationContainer;
        
        [Header("Properties"), SerializeField, Range(0, 2400), Tooltip("Speed at which to simulate the gameplay.")]
        private float simulationSpeed = 1200;

        [SerializeField, Tooltip("Whether to start the simulation on Awake.")]
        private bool playOnAwake;

        private Sequence sequence;

        private FrameSimulator frameSimulator;

        private int currentFrameIndex;
        private IEnumerator gameplaySimulation;

        private void Start()
        {
            GetSequence();
            InitializeDependencies();
            if (playOnAwake)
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

        [ContextMenu("InitializeDependencies")]
        private void InitializeDependencies()
        {
            if (!simulationContainer) simulationContainer = transform;
            frameSimulator = new FrameSimulator(new DefaultObjectSimulator(simulationContainer));
            frameSimulator.OnFrameSimulated += OnFrameSimulated;
        }

        [ContextMenu("InitializeSimulation")]
        public void InitializeSimulation()
        {
            if (sequence == null)
                GetSequence();

            if (!simulationContainer || frameSimulator == null)
                InitializeDependencies();
            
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
            float intervalTime = 1f / sequence.FramesPerSecond;
            while (elapsedTime <= endingTime)
            {
                Frame currentFrame = sequence.GetFrameByIndex(currentFrameIndex);
                if (elapsedTime >= currentFrame.TimestampUTC)
                {
                    SimulateFrame(currentFrame);
                    currentFrameIndex++;
                }

                yield return new WaitForSeconds(intervalTime / simulationSpeed);
                elapsedTime += intervalTime;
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