using Autofac;

namespace TagCloud.Rendering;

public class RenderingModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<LinearFontSizeCalculator>().AsImplementedInterfaces();
        builder.RegisterType<RandomWordColorProvider>().AsImplementedInterfaces();
        builder.RegisterType<RandomWordColorProvider>().AsImplementedInterfaces();
        builder.RegisterType<SkiaTagWordMeasurer>().AsImplementedInterfaces();
        builder.RegisterType<SkiaCloudVisualizer>().AsImplementedInterfaces();
    }
}