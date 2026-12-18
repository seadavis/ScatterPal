namespace NCounter.Generators
{
    internal sealed class StringGenerator : ValueGenerator<string>
    {
        public const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
        public const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        public const string Digits = "0123456789";

        public const string Whitespace = " \t";
        public const string LineEndings = "\r\n";

        public const string Emphasis = "*_~";
        public const string Headings = "#";
        public const string Lists = "-+.";
        public const string Blockquotes = ">";
        public const string Code = "`";
        public const string Links = "[]()!";
        public const string Escapes = "\\";
        public const string Tables = "|:";
        public const string Html = "<&;";
        public const string Punctuation = "\"'?,";
        public const string OtherSymbols = "$%/^@={}";

        public const string Letters = Lowercase + Uppercase;
        public const string Alphanumeric = Letters + Digits;

        public const string Markdown =
            Emphasis + Headings + Lists + Blockquotes +
            Code + Links + Escapes + Tables + Html;

        public const string Alphabet =
            Alphanumeric + Whitespace + LineEndings +
            Markdown + Punctuation + OtherSymbols;

        public override string Generate(
            IReadOnlyList<PropertyConstraint> constraints)
        {
            var minimum = constraints
                .Select(c => c.MinimumLength)
                .DefaultIfEmpty(0)
                .Max();

            var maximum = constraints
                .Select(c => c.MaximumLength)
                .DefaultIfEmpty(1000)
                .Min();

            if (minimum > maximum)
                throw new InvalidOperationException(
                    "Unsatisfiable string constraints.");

            var length = Random.Shared.Next(minimum, maximum + 1);

            var characters = new char[length];

            for (var i = 0; i < length; i++)
            {
                characters[i] =
                    Alphabet[Random.Shared.Next(Alphabet.Length)];
            }

            return new string(characters);
        }
    }
}
