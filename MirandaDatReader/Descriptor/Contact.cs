using Funcky.Monads;

namespace MirandaDatReader.Descriptor;

internal record Contact(
    uint Signature,
    uint Next,
    uint FirstSetting,
    uint EventCount,
    uint FirstEvent,
    uint LastEvent,
    uint FirstUnreadEvent,
    uint FirstUnreadTimestamp,
    // introduced in DB_095_VERSION
    Option<uint> ContactId, 
    IEnumerable<Setting> Settings,
    IEnumerable<Event> Events) : IListDescriptor
{
    public static uint ValidSignature => 0x43decadeu;
}