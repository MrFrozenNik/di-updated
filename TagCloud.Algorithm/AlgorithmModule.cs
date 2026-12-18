using Autofac;
using TagCloud.Algorithm.Interfaces;
using TagCloud.App.Model;

namespace TagCloud.Algorithm;

public class AlgorithmModule() : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<RectangleGrid>().AsImplementedInterfaces().InstancePerDependency();
        builder.RegisterType<ArchimedSpiralPositionFinder>().AsImplementedInterfaces().InstancePerDependency();
        builder.RegisterType<CircularCloudLayouter>().AsImplementedInterfaces().InstancePerDependency();
    }
}