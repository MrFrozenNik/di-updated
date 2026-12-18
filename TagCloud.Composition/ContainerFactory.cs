using Autofac;
using TagCloud.Algorithm;
using TagCloud.Rendering;
using TagCloud.Text;

namespace TagCloud.Composition;

public class ContainerFactory
{
    public static ContainerBuilder CreateBaseBuilder()
    {
        var builder = new ContainerBuilder();

        builder.RegisterModule<TextModule>();
        builder.RegisterModule<RenderingModule>();
        builder.RegisterModule<AlgorithmModule>();

        builder.RegisterType<TagCloudGenerator>();
        return builder;
    }
}