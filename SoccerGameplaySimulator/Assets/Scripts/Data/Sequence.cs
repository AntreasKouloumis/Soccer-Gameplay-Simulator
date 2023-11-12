using System;
using System.Collections.Generic;
using System.Linq;

namespace Data
{
    [Serializable]
    public class Sequence
    {
        private List<Frame> frames = new List<Frame>();

        public int Count => frames.Count;
        
        public float InitialTimestampUTC => frames[0].TimestampUTC;
        public float FinalTimestampUTC => frames[^1].TimestampUTC;

        public Sequence(IEnumerable<Frame> frames)
        {
            this.frames = frames.ToList();
        }

        public Frame GetFrameByIndex(int frameCount)
            => frameCount >= 0 || frameCount < Count ? frames[frameCount] : null;

        public Frame GetFrameByCount(int frameCount)
            => frames.FirstOrDefault(frame => frame.FrameCount == frameCount);
    }
}