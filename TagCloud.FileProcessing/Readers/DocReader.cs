using DocSharp.Binary.DocFileFormat;
using DocSharp.Binary.OpenXmlLib.WordprocessingML;
using DocSharp.Binary.StructuredStorage.Reader;
using DocSharp.Binary.WordprocessingMLMapping;
using TagCloud.FileProcessing.Interfaces;

namespace TagCloud.FileProcessing.Readers;

internal class DocReader : IFileFormatReader
{
    public string Extension => ".doc";

    public Task<string> ReadAsync(string path)
    {
        using var input = File.OpenRead(path);
        using var storage = new StructuredStorageReader(input);
        var document = new WordDocument(storage);

        using var stream = new MemoryStream();
        using (var output = WordprocessingDocument.Create(stream, Converter.DetectOutputType(document)))
        {
            Converter.Convert(document, output);
        }

        stream.Position = 0;
        return Task.FromResult(DocxReader.ExtractText(stream));
    }
}
