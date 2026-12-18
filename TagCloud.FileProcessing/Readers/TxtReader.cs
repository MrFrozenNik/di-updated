using TagCloud.FileProcessing.Interfaces;

namespace TagCloud.FileProcessing.Readers;

internal class TxtReader : IFileFormatReader
{
    public string Extension => ".txt";

    public Task<string> ReadAsync(string path) => File.ReadAllTextAsync(path);
}
