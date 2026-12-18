using NCounter.Assertion;
using NCounter.Attributes;
using ScatterPal.MarkdownParsing;

namespace ScatterPal.Tests;

public class MarkdownTests
{
    [Test]
    public void ParagraphRoundTrip(Paragraph paragraph)
    {
        var markdown = paragraph.Text;
        var parser = new Parser();
        var document = parser.Parse(markdown);

        var actual = document.Blocks.Single();

        Assert.True(actual is Paragraph p && p == paragraph);
    }
}
