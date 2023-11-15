using System;
using System.Collections.Generic;
using System.Linq;
using Simulation;

namespace Data
{
    /// <summary>
    /// Sequence of frames of soccer data.
    /// </summary>
    [Serializable]
    public class Sequence
    {
        public List<Frame> frames = new List<Frame>();

        public float FramesPerSecond { get; private set; }

        public int Count => frames.Count;

        public float InitialTimestampUTC => frames[0].TimestampUTC;
        public float FinalTimestampUTC => frames[^1].TimestampUTC;

        public Sequence(IEnumerable<Frame> frames)
        {
            this.frames = frames.ToList();
            CalculateFramesPerSecond();
        }

        public Sequence(IEnumerable<Frame> frames, SimulationColorData simulationColorData)
        {
            this.frames = frames.ToList();
            UpdateColors(simulationColorData);
            CalculateFramesPerSecond();
        }

        private float CalculateFramesPerSecond()
        {
            List<float> frameDurations = new List<float>();
            for (int i = 1; i < frames.Count; i++)
            {
                float duration = frames[i].TimestampUTC - frames[i - 1].TimestampUTC;
                frameDurations.Add(duration);
            }

            float averageFrameDuration = frameDurations.Average();
            return FramesPerSecond = 1f / averageFrameDuration;
        }

        public void UpdateColors(SimulationColorData simulationColorData)
        {
            if (simulationColorData == null)
                return;
            for (int i = 0; i < frames.Count; i++)
            {
                frames[i].Ball.Color = simulationColorData.ballColor;
                for (int j = 0; j < frames[i].Persons.Length; j++)
                {
                    int teamID = frames[i].Persons[j].TeamSide;
                    frames[i].Persons[j].Color = simulationColorData.GetTeamColorByID(teamID);
                }
            }
        }

        public Frame GetFrameByIndex(int frameCount)
            => frameCount >= 0 || frameCount < Count ? frames[frameCount] : null;

        public Frame GetFrameByCount(int frameCount)
            => frames.FirstOrDefault(frame => frame.FrameCount == frameCount);
        
        public Frame GetFramePreTimestampUTC(float timestampUTC)
            => frames.LastOrDefault(frame => frame.TimestampUTC <= timestampUTC);
        
        public Frame GetFramePostTimestampUTC(float timestampUTC)
            => frames.FirstOrDefault(frame => frame.TimestampUTC >= timestampUTC);
    }
}