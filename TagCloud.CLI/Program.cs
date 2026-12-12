// See https://aka.ms/new-console-template for more information

using Autofac;
using TagCloud.Algorithm;
using TagCloud.App.Interfaces;
using TagCloud.App.Model;
using TagCloud.Rendering;
using TagCloud.Text;

Console.WriteLine("TagCloud CLI!");

Console.Write("Введите текст, который станет облаком тегов: ");
var text = Console.ReadLine();

if (string.IsNullOrEmpty(text))
{
    Console.WriteLine("Вы не ввели текст!");
    return 0;
}

Console.Write("Введите путь, куда хотите сохранить облако тегов: ");
var path = Console.ReadLine();

if (string.IsNullOrEmpty(path))
{
    Console.WriteLine("Вы не ввели текст!");
    return 0;
}

var builder = new ContainerBuilder();
builder.RegisterType<HunspellParser>().AsImplementedInterfaces();
builder.RegisterType<SkiaCloudVisualizer>().AsImplementedInterfaces();
builder.RegisterType<CircularCloudLayouter>().AsImplementedInterfaces().InstancePerDependency();

var settings = new LayouterSettings()
{
    CellSize = 5,
    SearchStepPixels = 2.0,
    TurnSpacingDivisor = 8.0,
};

var font = "sans-serif";
var color = "#000000";

await using var container = builder.Build();
var parser = container.Resolve<ITagWordParser>();
var layouter = container.Resolve<ICloudLayouter>(TypedParameter.From(settings));
var visualizer = container.Resolve<ICloudVisualizer>();


var parsedWords = await parser.GetTagWordsAsync(text, font);

var words = parsedWords.Select(word =>
{
    var bounds = layouter.PutNextRectangle(word.PixelSize);
    return new PlacedWord(word.Value, bounds, word.FontSize);
}).ToArray();

var png = visualizer.DrawColoredRectangles(words, color, font);

File.WriteAllBytes(path, png);
Console.WriteLine($"Облако сохранено в  {Path.GetFullPath(path)}");

return 0;