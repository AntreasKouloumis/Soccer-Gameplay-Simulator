using System;

namespace Utilities
{
    /// <summary>
    /// Unique object that can be identified.
    /// </summary>
    [Serializable]
    public class Identifiable
    {
        public int Id;

        public virtual string Name => $"Identifiable";
    }
}