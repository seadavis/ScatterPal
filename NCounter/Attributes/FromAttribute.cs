namespace NCounter.Attributes
{
    [AttributeUsage(AttributeTargets.Parameter)]
    public sealed class FromAttribute<T> : Attribute
    {
        public Type Type => typeof(T);
    }
}
