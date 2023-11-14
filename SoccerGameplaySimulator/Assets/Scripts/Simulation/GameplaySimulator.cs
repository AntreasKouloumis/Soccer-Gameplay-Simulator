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
        
        // TODO: Scriptable object these properties.
        [Header("Properties"), SerializeField, Range(0, 2400), Tooltip("Speed at which to simulate the gameplay.")]
        private float simulationSpeed = 1200;
        
        [SerializeField, Tooltip("Team jersey and ball colors.")]
        private SimulationColorData simulationColorData;
        
        [SerializeField, Tooltip("Team jersey material path.")]
        private string materialPath;

        [SerializeField, Tooltip("Whether to start the simulation on Awake.")]
        private bool playOnAwake;

        private Sequence sequence;

        private FrameSimulator frameSimulator;

        private int currentFrameIndex;
        private IEnumerator gameplaySimulation;

        private void Start()
        {
            GetGameplaySequence();
            InitializeDependencies();
            if (playOnAwake)
                InitializeSimulation();
        }

        private void OnDestroy()
        {
            frameSimulator.OnFrameSimulated -= OnFrameSimulated;
        }

        [ContextMenu("GetGameplaySequence")]
        private void GetGameplaySequence()
        {
            sequence = JSONReader.ReadSequenceJSONFile(sequenceJSONFilePath);
            sequence.UpdateColors(simulationColorData);
        }

        [ContextMenu("InitializeDependencies")]
        private void InitializeDependencies()
        {
            if (!simulationContainer) simulationContainer = transform;
            frameSimulator = new FrameSimulator(new DefaultObjectSimulator(simulationContainer, materialPath));
            frameSimulator.OnFrameSimulated += OnFrameSimulated;
        }

        [ContextMenu("InitializeSimulation")]
        public void InitializeSimulation()
        {
            if (sequence == null)
                GetGameplaySequence();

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