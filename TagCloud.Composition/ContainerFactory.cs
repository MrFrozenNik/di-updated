using Autofac;
using TagCloud.Text;

namespace TagCloud.Composition;

public class ContainerFactory
{
    public static ContainerBuilder CreateBaseBuilder()
    {
        var builder = new ContainerBuilder();

        builder.RegisterModule<TextModule>();

        return builder;
    }
}