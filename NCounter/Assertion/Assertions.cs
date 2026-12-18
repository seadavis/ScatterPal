using System.Runtime.CompilerServices;

namespace NCounter.Assertion
{
    public sealed class AssertionException(string message)
        : Exception(message);

    public static class Assert
    {
        public static void True(
            bool condition,
            [CallerArgumentExpression(nameof(condition))]
        string? expression = null)
        {
            if (!condition)
                throw new AssertionException(
                    $"Expected '{expression}' to be true.");
        }

        public static void False(
            bool condition,
            [CallerArgumentExpression(nameof(condition))]
        string? expression = null)
        {
            if (condition)
                throw new AssertionException(
                    $"Expected '{expression}' to be false.");
        }

        public static void Equal<T>(T expected, T actual)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
                throw new AssertionException(
                    $"""
                Expected: {expected}
                Actual:   {actual}
                """);
        }

        public static void NotNull<T>(T? value,
            [CallerArgumentExpression(nameof(value))]
        string? expression = null)
        {
            if (value is null)
                throw new AssertionException(
                    $"Expected '{expression}' to be non-null.");
        }

        public static void Fail(string message)
        {
            throw new AssertionException(message);
        }
    }
}
