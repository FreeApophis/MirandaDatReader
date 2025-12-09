namespace MirandaDatReader.Descriptor;

internal record Event(
    uint Signature,
    uint Prev,
    uint Next,
    uint ModuleName,
    uint Timestamp,
    uint Flags,
    ushort Type,
    uint Blobsize,
    string Text,
    ModuleName OfModuleName) : IListDescriptor
{
    public static uint ValidSignature => 0x45decadeu;
}