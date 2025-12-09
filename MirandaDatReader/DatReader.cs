using Funcky.Monads;
using MirandaDatReader.Model;
using System.Collections.Immutable;
using System.Text;
using static Funcky.Functional;

namespace MirandaDatReader;


internal class DatReader : IDatReader
{
    private const uint IsSentFlag = 0x2;
    private const uint IsReadFlag = 0x4;

    public Database Read(FileInfo file)
    {
        using var stream = file.Open(FileMode.Open);
        using var reader = new BinaryReader(stream);

        var databaseDescriptor = reader.ReadDatabaseDescriptor();

        if (!databaseDescriptor.Signature.SequenceEqual(Descriptor.Database.ValidSignature))
        {
            throw new InvalidDataException($"Invalid signature for Miranda.dat: 0x{databaseDescriptor.Signature:X8}");
        }

        return ToDatabase(databaseDescriptor);
    }

    private Database ToDatabase(Descriptor.Database databaseDescriptor)
        => new Database(
            Version: ToVersion(databaseDescriptor.Version),
            Contacts: [.. databaseDescriptor.Contacts.Select(ToContact)],
            Modules: [.. databaseDescriptor.ModuleNames.Select(ToModule)]);

    private Module ToModule(Descriptor.ModuleName moduleName)
    {
        return new Module(moduleName.Name);
    }

    private Contact ToContact(Descriptor.Contact contactDescriptor)
    {
        return new Contact([.. contactDescriptor.Events.Select(ToEvent)], contactDescriptor.Settings.Select(ToSetting).ToImmutableDictionary(setting => setting.Name, Identity));
    }

    private Setting ToSetting(Descriptor.Setting settingDescriptor)
    {
        return new Setting(
            ParseSettingName(settingDescriptor.Blob),
            ParseSettingValue(SkipName(settingDescriptor.Blob)),
            new Module(settingDescriptor.OfModuleName.Name));
    }

    private static string ParseSettingName(byte[] blob)
        => blob is [var nameLength, ..]
            ? Encoding.ASCII.GetString(blob[1..(nameLength + 1)])
            : throw new NotImplementedException("Probably unreachable empty blob");

    private static byte[] SkipName(byte[] blob)
        => blob is [var nameLength, ..]
            ? blob[(nameLength + 1)..]
            : throw new NotImplementedException("Probably unreachable empty blob");

    private static Value ParseSettingValue(byte[] blob)
        => blob switch
        {
            [0, ..] => new Value.Deleted(),
            [1, var value, ..] => new Value.Byte(value),
            [2, _, _, ..] => new Value.Word(BitConverter.ToUInt16(blob, 1)),
            [4, _, _, ..] => new Value.DoubleWord(BitConverter.ToUInt32(blob, 1)),
            [253, var upper, var lower, ..] => new Value.String(Encoding.UTF8.GetString(GetBlob(blob, upper, lower))),
            [254, var upper, var lower, ..] => new Value.Blob(GetBlob(blob, upper, lower)),
            [255, var upper, var lower, ..] => new Value.String(Encoding.ASCII.GetString(GetBlob(blob, upper, lower))),
            _ => throw new NotImplementedException("unsupported type"),
        };
    private static byte[] GetBlob(byte[] blob, byte upper, byte lower)
        => blob[3..(ToLength(upper, lower) + 3)];

    private static int ToLength(byte upper, byte lower)
        => BitConverter.ToUInt16([upper, lower]);
    private Event ToEvent(Descriptor.Event eventDescriptor)
        => new Event(
            EventAt: DateTime.UnixEpoch.AddSeconds(eventDescriptor.Timestamp),
            Text: eventDescriptor.Text,
            Direction: ToDirection(eventDescriptor.Flags),
            EventType: ToEventType(eventDescriptor.Type),
            IsRead: ToReadStatus(eventDescriptor.Flags),
            Module: Option<Module>.None);

    private static EventType ToEventType(ushort type)
        => type switch
        {
            (ushort)Descriptor.EventTypeConstans.Message => EventType.Message,
            (ushort)Descriptor.EventTypeConstans.Contact => EventType.Contact,
            (ushort)Descriptor.EventTypeConstans.Added => EventType.Added,
            (ushort)Descriptor.EventTypeConstans.AuthRequest => EventType.AuthRequest,
            (ushort)Descriptor.EventTypeConstans.File => EventType.File,
            _ => EventType.Unknown, // TODO: log unknown event type
        };

    private static DatabaseVersion ToVersion(uint version)
        => version switch
        {
            (uint)Descriptor.DatabaseVersionConstants.OldVersion => DatabaseVersion.OldVersion,
            (uint)Descriptor.DatabaseVersionConstants.Version94 => DatabaseVersion.Version94,
            (uint)Descriptor.DatabaseVersionConstants.Version95 => DatabaseVersion.Version95,
            (uint)Descriptor.DatabaseVersionConstants.Version95R => DatabaseVersion.Version95R1,
            _ => throw new InvalidDataException($"Unknown database version: 0x{version:X8}."),
        };

    public static Direction ToDirection(uint flags)
        => (flags & IsSentFlag) > 0
            ? Direction.Sent
            : Direction.Received;

    private static bool ToReadStatus(uint flags)
        => (flags & IsReadFlag) > 0;
}
