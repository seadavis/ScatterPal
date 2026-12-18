namespace ScatterPal.MarkdownParsing
{
 
    public sealed record Document(
        IReadOnlyList<Block> Blocks
    );

    public union Block(Heading, Paragraph);

    public sealed record Heading(
        int Level,
        string Text
    );

    public sealed record Paragraph(
        string Text
    );
}
