using TagCloud.App.Interfaces;
using TagCloud.FileProcessing.Interfaces;

namespace TagCloud.FileProcessing;

internal class FileTextReader(IEnumerable<IFileFormatReader> readers) : IFileTextReader
{
    private readonly Dictionary<string, IFileFormatReader> byExtension =
        readers.ToDictionary(reader => reader.Extension, StringComparer.OrdinalIgnoreCase);

    public Task<string> ReadAsync(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var extension = Path.GetExtension(path);
        return !byExtension.TryGetValue(extension, out var reader) ? throw new NotSupportedException($"Неподдерживаемый формат файла \"{path}\". Поддерживаемые: {string.Join(", ", byExtension.Keys)}.") : reader.ReadAsync(path);
    }
}
