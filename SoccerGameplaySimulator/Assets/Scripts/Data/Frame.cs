using System;

namespace Data
{
    [Serializable]
    public class Frame
    {
        public int FrameCount;
        public float TimestampUTC;
        public Person[] Persons;
        public Ball Ball;
        public GameClockContext GameClockContext;
        public MatchScoreContext MatchScoreContext;
        public PossessionCandidateContext PossessionCandidateContext;
    }
}