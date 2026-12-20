namespace TagCloud.App.Interfaces;

public interface IFileTextReader
{
    Task<string> ReadAsync(Stream stream, string fileName);
}
