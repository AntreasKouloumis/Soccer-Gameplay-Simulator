namespace Data
{
    [System.Serializable]
    public class Person : SpatialObject
    {
        public int Id;
        public int Timestamp;
        public int Speed;
        public int TeamSide;
        public int JerseyNumber;
        public AnimationContext AnimationContext;
        public PersonContext PersonContext;
    }
}