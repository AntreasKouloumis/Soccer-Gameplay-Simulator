using System.Collections;
using Data;
using UnityEngine;

namespace Simulation
{
    /// <summary>
    /// Simulator of the soccer gameplay.
    /// </summary>
    public class GameplaySimulator : MonoBehaviour
    {
        [Header("Dependencies"), SerializeField, TextArea,
         Tooltip("Path of JSON file containing the gameplay sequence to simulate.")]
        private string sequenceJSONFilePath;

        [SerializeField, Tooltip("Container for all simulated objects.")]
        private Transform simulationContainer;

        [SerializeField, Tooltip("Team jersey and ball colors.")]
        private SimulationColorData simulationColorData;

        [Header("Properties"), SerializeField, Range(1, 4800), Tooltip("Speed at which to simulate the gameplay.")]
        private float simulationSpeed = 1200;

        private float minSpeed = 1;
        private float maxSpeed = 4800;

        [SerializeField, Tooltip("Whether to start the simulation on Awake.")]
        private bool playOnAwake;

        private Sequence sequence;
        private FrameSimulator frameSimulator;

        private int currentFrameCount;
        private float currentTime;
        private IEnumerator gameplaySimulation;

        private void Awake()
        {
            ReadGameplaySequence();
            InitializeDependencies();
            if (playOnAwake)
                PlaySimulation();
        }

        private void OnDestroy()
        {
            frameSimulator.OnFrameSimulated -= OnFrameSimulated;
        }

        private void ReadGameplaySequence()
        {
            sequence = JSONReader.ReadSequenceJSONFile(sequenceJSONFilePath);
            sequence.UpdateColors(simulationColorData);
        }

        private void InitializeDependencies()
        {
            if (!simulationContainer) simulationContainer = transform;
            frameSimulator = new FrameSimulator(new DefaultObjectSimulator(simulationContainer));
            frameSimulator.OnFrameSimulated += OnFrameSimulated;
        }
        
        private bool ValidateDependencies()
        {
            if (sequence == null)
                ReadGameplaySequence();
            if (frameSimulator == null)
                InitializeDependencies();
            return sequence != null && frameSimulator != null;
        }

        [ContextMenu("PlaySimulation")]
        public void PlaySimulation()
        {
            if (!ValidateDependencies())
                return;
            if (gameplaySimulation != null)
                StopCoroutine(gameplaySimulation);
            currentTime = sequence.InitialTimestampUTC;
            gameplaySimulation = SimulateGameplay();
            StartCoroutine(gameplaySimulation);
        }

        [ContextMenu("ResumeSimulation")]
        public void ResumeSimulation()
        {
            if (!ValidateDependencies())
                return;
            if (gameplaySimulation != null)
                StopCoroutine(gameplaySimulation);
            currentTime = Mathf.Clamp(
                currentTime, sequence.InitialTimestampUTC, sequence.FinalTimestampUTC);
            gameplaySimulation = SimulateGameplay();
            StartCoroutine(gameplaySimulation);
        }

        [ContextMenu("PauseSimulation")]
        public void PauseSimulation()
        {
            if (!ValidateDependencies())
                return;
            if (gameplaySimulation != null)
                StopCoroutine(gameplaySimulation);
        }

        [ContextMenu("StopSimulation")]
        public void StopSimulation()
        {
            if (!ValidateDependencies())
                return;
            if (gameplaySimulation != null)
                StopCoroutine(gameplaySimulation);
            currentTime = sequence.InitialTimestampUTC;
            ClearSimulation();
        }
        
        [ContextMenu("RewindSimulation")]
        public void RewindSimulation()
        {
            if (!ValidateDependencies())
                return;
            if (gameplaySimulation != null)
                StopCoroutine(gameplaySimulation);
            gameplaySimulation = SimulateGameplayInverse();
            StartCoroutine(gameplaySimulation);
        }

        /// <summary>
        /// Coroutine that simulates each frame of the sequence in chronological order.
        /// </summary>
        /// <returns></returns>
        private IEnumerator SimulateGameplay()
        {
            float intervalTime = 1f / sequence.FramesPerSecond;
            while (currentTime <= sequence.FinalTimestampUTC)
            {
                Frame currentFrame = sequence.GetFramePostTimestampUTC(currentTime);
                SimulateFrame(currentFrame);
                yield return new WaitForSeconds(intervalTime / simulationSpeed);
                currentTime += intervalTime;
            }

            ClearSimulation();
        }

        /// <summary>
        /// Coroutine that simulates each frame of the sequence in inverse chronological order.
        /// </summary>
        /// <returns></returns>
        private IEnumerator SimulateGameplayInverse()
        {
            float intervalTime = 1f / sequence.FramesPerSecond;
            while (currentTime >= sequence.InitialTimestampUTC)
            {
                Frame currentFrame = sequence.GetFramePreTimestampUTC(currentTime);
                Frame currentFrame1 = sequence.GetFramePostTimestampUTC(currentTime);
                SimulateFrame(currentFrame);
                yield return new WaitForSeconds(intervalTime / simulationSpeed);
                currentTime -= intervalTime;
            }

            ClearSimulation();
        }

        private void SimulateFrame(Frame frame)
        {
            frameSimulator.SimulateFrame(frame);
            currentFrameCount = frame.FrameCount;
        }

        private void OnFrameSimulated(object sender, FrameEventArgs e)
        {
            Debug.Log($"GameplaySimulator: Frame {e.Frame.FrameCount} was simulated successfully!");
        }

        [ContextMenu("Skip30SecondsForward")]
        public void Skip30SecondsForward() => SkipCurrentTime(30);

        [ContextMenu("Skip10SecondsForward")]
        public void Skip10SecondsForward() => SkipCurrentTime(10);

        [ContextMenu("Skip5SecondsForward")]
        public void Skip5SecondsForward() => SkipCurrentTime(5);

        [ContextMenu("Skip30SecondsBackward")]
        public void Skip30SecondsBackward() => SkipCurrentTime(-30);

        [ContextMenu("Skip10SecondsBackward")]
        public void Skip10SecondsBackward() => SkipCurrentTime(-10);

        [ContextMenu("Skip5SecondsBackward")]
        public void Skip5SecondsBackward() => SkipCurrentTime(-5);

        public void SkipCurrentTime(float skipAmount)
            => currentTime = Mathf.Clamp(
                currentTime + skipAmount * simulationSpeed, 
                sequence.InitialTimestampUTC,
                sequence.FinalTimestampUTC);

        [ContextMenu("DoubleSimulationSpeed")]
        public void DoubleSimulationSpeed() => MultiplySimulationSpeed(2);
        
        [ContextMenu("OneAndAHalfSimulationSpeed")]
        public void OneAndAHalfSimulationSpeed() => MultiplySimulationSpeed(1.5f);

        [ContextMenu("HalfSimulationSpeed")]
        public void HalfSimulationSpeed() => MultiplySimulationSpeed(0.5f);

        public void MultiplySimulationSpeed(float multipleAmount)
            => simulationSpeed = Mathf.Clamp(
                simulationSpeed * multipleAmount, 
                minSpeed, 
                maxSpeed);
        
        /// <summary>
        /// Clears simulated objects after the simulation has concluded.
        /// </summary>
        private void ClearSimulation()
        {
            frameSimulator.ClearSimulation();
        }
    }
}