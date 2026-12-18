
namespace NCounter
{
    [AttributeUsage(AttributeTargets.Parameter)]
    public sealed class FromAttribute<T> : Attribute
    {
        public Type Type => typeof(T);
    }
}
