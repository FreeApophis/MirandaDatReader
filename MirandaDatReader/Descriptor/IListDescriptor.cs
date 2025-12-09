namespace MirandaDatReader.Descriptor;

internal interface IListDescriptor
{
    protected static abstract uint ValidSignature { get; }

    uint Signature { get; }

    uint Next { get; }

    public static void VerifySignature<TDescriptor>(uint signature)
        where TDescriptor : IListDescriptor
    {
        if (signature != TDescriptor.ValidSignature)
        {
            throw new InvalidDataException($"Invalid signature for {typeof(TDescriptor).Name}: 0x{signature:X8}");
        }
    }
}
