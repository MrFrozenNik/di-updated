namespace TagCloud.FileProcessing.Interfaces;

internal interface IFileFormatReader
{
    string Extension { get; }

    Task<string> ReadAsync(Stream stream);
}
