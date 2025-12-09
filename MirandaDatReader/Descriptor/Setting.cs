namespace MirandaDatReader.Descriptor;

internal record Setting(
    uint Signature,
    uint Next,
    uint ModuleName,
    uint BlobSize,
    byte[] Blob,
    ModuleName OfModuleName) : IListDescriptor
{
    public static uint ValidSignature => 0x53decadeu;
}