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




return 0;