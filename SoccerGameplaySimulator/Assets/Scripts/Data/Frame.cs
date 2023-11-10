using System;
using System.Collections.Generic;

namespace Data
{
    [Serializable]
    public class Frame
    {
        public long FrameCount;
        public double TimestampUTC;
        public IList<Person> Persons;
        public Ball Ball;
        public GameClockContext GameClockContext;
        public MatchScoreContext MatchScoreContext;
        public PossessionCandidateContext PossessionCandidateContext;
    }
}