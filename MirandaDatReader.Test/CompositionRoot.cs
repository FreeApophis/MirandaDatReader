using Autofac;
using MirandaDatReader.Autofac;

namespace MirandaDatReader.Test
{
    internal class CompositionRoot
    {
        public static IContainer Create()
        {
            var builder = new ContainerBuilder();

            builder.RegisterModule<MirandaDatReaderModule>();

            return builder.Build();
        }
    }
}
