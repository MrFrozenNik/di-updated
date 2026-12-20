using TagCloud.FileProcessing.Interfaces;

namespace TagCloud.FileProcessing.Readers;

internal class TxtReader : IFileFormatReader
{
    public string Extension => ".txt";

    public async Task<string> ReadAsync(Stream stream)
    {
        using var reader = new StreamReader(stream, leaveOpen: true);
        return await reader.ReadToEndAsync();
    }
}
