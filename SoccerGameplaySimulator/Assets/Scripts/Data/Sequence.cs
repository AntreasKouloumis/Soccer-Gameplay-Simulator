using System;
using System.Collections.Generic;
using System.Linq;

namespace Data
{
    [Serializable]
    public class Sequence
    {
        public IList<Frame> Frames { get; private set; }

        public long FrameCount => Frames.Count;
        
        public Sequence(IEnumerable<Frame> frames)
        {
            Frames = frames.ToList();
        }

        public Sequence(IList<Frame> frames)
        {
            Frames = frames;
        }
    }
}