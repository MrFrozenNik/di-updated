using Autofac;
using TagCloud.App.Interfaces;
using TagCloud.FileProcessing.Interfaces;

namespace TagCloud.FileProcessing;

public class FileProcessingModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterAssemblyTypes(typeof(FileProcessingModule).Assembly).AssignableTo<IFileFormatReader>().As<IFileFormatReader>();
        builder.RegisterType<FileTextReader>().As<IFileTextReader>();
    }
}