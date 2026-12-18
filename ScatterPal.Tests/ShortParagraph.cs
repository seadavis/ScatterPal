using NCounter;
using ScatterPal.MarkdownParsing;

namespace ScatterPal.Markdown.Tests
{
    public class ShortParagraph : Generator<Paragraph>
    {
        public ShortParagraph()
        {
            Where<Paragraph>(p => p.Text.Length < 50);
        }
    }
}
