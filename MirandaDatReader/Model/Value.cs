using Funcky;

namespace MirandaDatReader.Model;

[DiscriminatedUnion]
public abstract partial record Value
{
    public sealed partial record Deleted : Value;
    public sealed partial record Byte(byte Value) : Value;
    public sealed partial record Word(ushort Value) : Value;
    public sealed partial record DoubleWord(uint Value) : Value;
    public sealed partial record String(string Value) : Value;
    public sealed partial record Blob(byte[] Value) : Value;
}