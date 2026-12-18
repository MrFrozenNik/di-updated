using Autofac;
using TagCloud.Text.Interfaces;

namespace TagCloud.Text;

public class TextModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<StringLemmatizer>().AsImplementedInterfaces();
        builder.RegisterType<WordCounter>().AsImplementedInterfaces();

        builder.RegisterAssemblyTypes(typeof(TextModule).Assembly).AssignableTo<IWordFilter>()
            .AsImplementedInterfaces();
        builder.RegisterType<FilterProvider>().AsImplementedInterfaces();

        builder.RegisterType<TagWordParser>().AsImplementedInterfaces();
    }
}