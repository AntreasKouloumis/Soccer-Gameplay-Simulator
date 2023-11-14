using System;
using System.Collections.Generic;
using System.Linq;

namespace Data
{
    [Serializable]
    public class Sequence
    {
        private List<Frame> frames = new List<Frame>();
        
        public float FramesPerSecond { get; private set; }
        
        public int Count => frames.Count;
        
        public float InitialTimestampUTC => frames[0].TimestampUTC;
        public float FinalTimestampUTC => frames[^1].TimestampUTC;

        public Sequence(IEnumerable<Frame> frames)
        {
            this.frames = frames.ToList();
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

        public Frame GetFrameByIndex(int frameCount)
            => frameCount >= 0 || frameCount < Count ? frames[frameCount] : null;

        public Frame GetFrameByCount(int frameCount)
            => frames.FirstOrDefault(frame => frame.FrameCount == frameCount);
    }
}