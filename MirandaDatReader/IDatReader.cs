using MirandaDatReader.Model;

namespace MirandaDatReader
{
    public interface IDatReader
    {
        public static IDatReader Create() => new DatReader();
        
        Database Read(FileInfo file);
    }
}