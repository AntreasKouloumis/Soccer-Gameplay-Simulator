using System;

namespace Utilities
{
    [Serializable]
    public class Identifiable
    {
        public int Id;
        
        public virtual string Name => $"Identifiable";
    }
}