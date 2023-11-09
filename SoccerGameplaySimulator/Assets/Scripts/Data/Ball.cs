using System.Collections.Generic;
using UnityEngine;

namespace Data
{
    [System.Serializable]
    public class Ball : SpatialObject
    {
        public int Id;
        public int Timestamp;
        public int Speed;
        public int TeamSide;
        public int JerseyNumber;
        public TrackableBallContext TrackableBallContext;
    }
}