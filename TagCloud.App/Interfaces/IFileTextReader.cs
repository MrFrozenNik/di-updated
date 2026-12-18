namespace TagCloud.App.Interfaces;

public interface IFileTextReader
{
    Task<string> ReadAsync(string path);
}
