
namespace ScatterPal.MarkdownParsing
{
    public class Parser
    {
        public Document Parse(string text)
        {
            return new Document(new List<Block>() { new Paragraph(text) });
        }
    }
}
