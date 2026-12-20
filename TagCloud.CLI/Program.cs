using System.Drawing;
using Autofac;
using ConsoleAppFramework;
using TagCloud.App.Interfaces;
using TagCloud.App.Model;
using TagCloud.Composition;

namespace TagCloud.CLI;

public static class Program
{
    public static async Task Main(string[] args)
    {
        await ConsoleApp.RunAsync(args, GenerateAsync);

        if (args.Length == 0 || args.Any(arg => arg is "-h" or "--help"))
        {
            PrintAvailableFilters();
        }
    }

    /// <summary>
    /// Генерация облаков тегов по исходному тексту
    /// </summary>
    /// <param name="input">Путь к текстовому файлу. Поддерживаемые расширения: .txt, .doc, .docx.</param>
    /// <param name="output">Путь к папке, в которую попадут изображения облаков тегов.</param>
    /// <param name="filters">Фильтры слов, которые нужно исключить (можно указать несколько).</param>
    /// <param name="algSettings">Настройки алгоритма раскладки облака (можно указать несколько).</param>
    /// <param name="font">Название шрифта. Необязательный параметр.</param>
    /// <param name="width">Ширина изображения в пикселях. Необязательный параметр.</param>
    /// <param name="height">Высота изображения в пикселях. Необязательный параметр.</param>
    /// <param name="colors">Цвета для слов в формате HEX(напр, #000000), можно указать несколько, разделив запятыми. Необязательный параметр.</param>
    /// <param name="baseFontSize">Базовый размер шрифта в пикселях. Необязательный параметр.</param>
    /// <param name="weightStep">На сколько пикселей увеличивать размер шрифта за каждое вхождение слова. Необязательный параметр.</param>
    /// <param name="wordPadding">Отступ с каждой стороны слова в пикселях. Необязательный параметр.</param>
    private static async Task GenerateAsync(
        string input,
        string output,
        string[] filters,
        LayouterSettings[] algSettings,
        string? font = null,
        int? width = null,
        int? height = null,
        string[]? colors = null,
        int baseFontSize = 14,
        int weightStep = 8,
        int wordPadding = 2)
    {
        if (colors is null or { Length: 0 })
        {
            colors = ["#000000"];
        }

        font ??= "Arial";

        var textSettings = new TextSettings(filters.ToHashSet());

        Size? imageSize = width.HasValue && height.HasValue ? new Size(width.Value, height.Value) : null;
        var renderSettings = new RenderSettings(font, colors, imageSize, baseFontSize, weightStep, wordPadding);

        await using var container = ContainerFactory.CreateBaseBuilder().Build();
        await using var stream = File.OpenRead(input);
        var text = await container.Resolve<IFileTextReader>().ReadAsync(stream, input);
        var generator = container.Resolve<TagCloudGenerator>();

        var results = await generator.GenerateAsync(text, textSettings, renderSettings, algSettings);
        await SaveResultsAsync(results, output);
    }

    private static async Task SaveResultsAsync(IReadOnlyList<byte[]> results, string output)
    {
        Directory.CreateDirectory(output);

        for (var i = 0; i < results.Count; i++)
        {
            var path = Path.Combine(output, $"cloud_{i + 1}.png");
            await File.WriteAllBytesAsync(path, results[i]);
        }
    }

    private static void PrintAvailableFilters()
    {
        using var container = ContainerFactory.CreateBaseBuilder().Build();

        var provider = container.Resolve<IFilterProvider>();

        Console.WriteLine("\nДоступные фильтры:");

        foreach (var filter in provider.GetAvailableFilters())
        {
            Console.WriteLine($"  {filter.Id,-25} {filter.Name}");
        }
    }
}