namespace Utilities
{
    public class Identifiable
    {
        public int Id;
        
        public virtual string GetName() => $"Identifiable";
    }
}