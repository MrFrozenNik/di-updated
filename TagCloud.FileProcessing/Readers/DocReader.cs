using DocSharp.Binary.DocFileFormat;
using DocSharp.Binary.OpenXmlLib.WordprocessingML;
using DocSharp.Binary.StructuredStorage.Reader;
using DocSharp.Binary.WordprocessingMLMapping;
using TagCloud.FileProcessing.Interfaces;

namespace TagCloud.FileProcessing.Readers;

internal class DocReader : IFileFormatReader
{
    public string Extension => ".doc";

    public Task<string> ReadAsync(Stream stream)
    {
        using var storage = new StructuredStorageReader(stream);
        var document = new WordDocument(storage);

        using var memoryStream = new MemoryStream();
        using (var output = WordprocessingDocument.Create(memoryStream, Converter.DetectOutputType(document)))
        {
            Converter.Convert(document, output);
        }

        memoryStream.Position = 0;
        return Task.FromResult(DocxReader.ExtractText(memoryStream));
    }
}
