using System.Data;
using System.Linq.Expressions;
using System.Reflection;

namespace NCounter
{
    internal record PropertyConstraint(
        int MinimumLength,
        int MaximumLength,
        PropertyInfo Property);

    public abstract class Generator
    {
        private readonly List<PropertyConstraint> _constraints = [];

        internal List<PropertyConstraint> Constraints { get { return _constraints; } }

    }


    public abstract class Generator<T> : Generator
    {
       
        public void Where<T>(
            Expression<Func<T, bool>> expression)
        {
           Constraints.Add(Visit(expression.Body));
        }

        private PropertyConstraint Visit(Expression expression)
        {
            if (expression is not BinaryExpression binary)
                throw new NotSupportedException(expression.ToString());

            if (binary.NodeType == ExpressionType.AndAlso)
            {
                var left = Visit(binary.Left);
                var right = Visit(binary.Right);

                if (left.Property != right.Property)
                    throw new NotSupportedException(
                        "Multiple properties are not yet supported.");

                return CreateConstraint(
                    Math.Max(left.MinimumLength, right.MinimumLength),
                    Math.Min(left.MaximumLength, right.MaximumLength),
                    left.Property);
            }

            if (binary.Left is not MemberExpression member ||
                member.Member.Name != nameof(string.Length) ||
                member.Expression is not MemberExpression property ||
                property.Member is not PropertyInfo propertyInfo ||
                propertyInfo.PropertyType != typeof(string) ||
                property.Expression is not ParameterExpression ||
                binary.Right is not ConstantExpression { Value: int value })
            {
                throw new NotSupportedException(expression.ToString());
            }

            return binary.NodeType switch
            {
                ExpressionType.GreaterThan =>
                    CreateConstraint((long)value + 1, 1000, propertyInfo),

                ExpressionType.GreaterThanOrEqual =>
                    CreateConstraint(value, 1000, propertyInfo),

                ExpressionType.LessThan =>
                    CreateConstraint(0, (long)value - 1, propertyInfo),

                ExpressionType.LessThanOrEqual =>
                    CreateConstraint(0, value, propertyInfo),

                ExpressionType.Equal =>
                    CreateConstraint(value, value, propertyInfo),

                _ => throw new NotSupportedException(expression.ToString())
            };
        }

        private static PropertyConstraint CreateConstraint(
            long minimum,
            long maximum,
            PropertyInfo property)
        {
            minimum = Math.Max(0, minimum);
            maximum = Math.Min(1000, maximum);

            if (minimum > maximum)
                throw new InvalidOperationException(
                    $"Unsatisfiable length constraints for {property.Name}.");

            return new PropertyConstraint(
                (int)minimum,
                (int)maximum,
                property);
        }
    }
}