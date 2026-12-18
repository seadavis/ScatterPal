using System.Reflection;
using NCounter;
using ScatterPal.Markdown.Tests;
using ScatterPal.MarkdownParsing;


GeneratorCollection generatorCollection = new GeneratorCollection();
generatorCollection.Register<ShortParagraph, Paragraph>();

return await NCounterRunner.RunAsync(args, Assembly.GetExecutingAssembly(), generatorCollection);
