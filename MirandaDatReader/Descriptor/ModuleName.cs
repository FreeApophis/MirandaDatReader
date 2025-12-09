namespace MirandaDatReader.Descriptor;

internal record ModuleName(
    uint Signature,
    uint Next,
    byte NameLength,
    string Name) : IListDescriptor
{
    public static uint ValidSignature => 0x4ddecadeu;
}