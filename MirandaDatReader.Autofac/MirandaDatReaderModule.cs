using Autofac;

namespace MirandaDatReader.Autofac
{
    public class MirandaDatReaderModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<DatReader>().As<IDatReader>().SingleInstance();
        }
    }
}
