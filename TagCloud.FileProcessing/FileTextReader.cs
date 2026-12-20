using TagCloud.App.Interfaces;
using TagCloud.FileProcessing.Interfaces;

namespace TagCloud.FileProcessing;

internal class FileTextReader(IEnumerable<IFileFormatReader> readers) : IFileTextReader
{
    private readonly Dictionary<string, IFileFormatReader> byExtension =
        readers.ToDictionary(reader => reader.Extension, StringComparer.OrdinalIgnoreCase);

    public Task<string> ReadAsync(Stream stream, string fileName)
    {
        ArgumentNullException.ThrowIfNull(stream);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        var extension = Path.GetExtension(fileName);
        return !byExtension.TryGetValue(extension, out var reader)
            ? throw new NotSupportedException(
                $"Неподдерживаемый формат файла \"{fileName}\". Поддерживаемые: {string.Join(", ", byExtension.Keys)}.")
            : reader.ReadAsync(stream);
    }
}