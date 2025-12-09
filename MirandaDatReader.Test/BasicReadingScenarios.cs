using Autofac;
using MirandaDatReader.Model;

namespace MirandaDatReader.Test
{
    public class BasicReadingScenarios
    {
        [Fact]
        public void ReadFromMirandaDat()
        {
            var container = CompositionRoot.Create();
            var datReader = container.Resolve<IDatReader>();

            var result = datReader.Read(new FileInfo("<local>"));

            Assert.Equal(DatabaseVersion.OldVersion, result.Version);
        }

    }
}
