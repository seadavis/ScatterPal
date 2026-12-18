namespace NCounter
{
    internal interface IValueGenerator
    {
        Type TargetType { get; }

        object Generate(IReadOnlyList<PropertyConstraint> constraints);
    }

    internal abstract class ValueGenerator<T> : IValueGenerator
    where T : notnull
    {
        public Type TargetType => typeof(T);

        public abstract T Generate(
            IReadOnlyList<PropertyConstraint> constraints);

        object IValueGenerator.Generate(
            IReadOnlyList<PropertyConstraint> constraints)
            => Generate(constraints);
    }
}
