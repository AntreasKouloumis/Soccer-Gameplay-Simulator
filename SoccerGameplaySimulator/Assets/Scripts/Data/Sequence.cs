using System;
using System.Collections.Generic;
using System.Linq;

namespace Data
{
    [Serializable]
    public class Sequence
    {
        public List<Frame> Frames { get; private set; } = new List<Frame>();

        public int Count => Frames.Count;

        public int FirstFrameCount => Frames[0].FrameCount;

        public int LastFrameCount => Frames[^1].FrameCount;
        
        public Sequence(IEnumerable<Frame> frames)
        {
            Frames = frames.ToList();
        }

        public Frame GetFrameByCount(int frameCount)
            => Frames.FirstOrDefault(frame => frame.FrameCount == frameCount);
    }
}