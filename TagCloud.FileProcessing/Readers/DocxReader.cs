using DocSharp.Docx;
using DocumentFormat.OpenXml.Packaging;
using TagCloud.FileProcessing.Interfaces;

namespace TagCloud.FileProcessing.Readers;

internal class DocxReader : IFileFormatReader
{
    public string Extension => ".docx";

    public Task<string> ReadAsync(string path)
    {
        using var stream = File.OpenRead(path);
        return Task.FromResult(ExtractText(stream));
    }

    internal static string ExtractText(Stream stream)
    {
        using var document = WordprocessingDocument.Open(stream, false);
        using var text = new StringWriter();
        var converter = new DocxToTxtConverter { EmptyLineBetweenParagraphs = false };
        converter.Convert(document, text);
        return text.ToString();
    }
}
