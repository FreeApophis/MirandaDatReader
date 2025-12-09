using Funcky.Monads;
using MirandaDatReader.Descriptor;
using System.Text;

namespace MirandaDatReader;

public static class ReaderExtensions
{

    extension(BinaryReader reader)
    {
        internal void MoveTo(uint offset)
            => reader.BaseStream.Position = offset;

        internal IEnumerable<TDescriptor> ReadList<TDescriptor>(
            uint offset,
            Func<BinaryReader, uint, TDescriptor> readDescriptor)
            where TDescriptor : IListDescriptor
        {
            while (offset is not 0)
            {
                var item = readDescriptor(reader, offset);
                IListDescriptor.VerifySignature<TDescriptor>(item.Signature);

                yield return item;
                offset = item.Next;
            }
        }

        internal Database ReadDatabaseDescriptor()
        {
            var signature = reader.ReadBytes(16);
            var version = reader.ReadUInt32();
            var fileEnd = reader.ReadUInt32();
            var slackSpace = reader.ReadUInt32();
            var contactCount = reader.ReadUInt32();
            var firstContact = reader.ReadUInt32();
            var user = reader.ReadUInt32();
            var firstModuleName = reader.ReadUInt32();

            return new(
                        Signature: signature,
                        Version: version,
                        FileEnd: fileEnd,
                        SlackSpace: slackSpace,
                        ContactCount: contactCount,
                        FirstContact: firstContact,
                        User: user,
                        FirstModuleName: firstModuleName,
                        Contacts: reader.ReadList(firstContact, ReadContactDescriptor((DatabaseVersionConstants)version)),
                        ModuleNames: reader.ReadList(firstModuleName, ReadModuleDescriptor));
        }


        private Option<uint> ReadContactId(DatabaseVersionConstants currentVersion)
            => currentVersion is DatabaseVersionConstants.Version95 or DatabaseVersionConstants.Version95R
                ? reader.ReadUInt32()
                : Option<uint>.None;

        private ModuleName ReadModuleDescriptor(uint offset)
        {
            if (offset is 0)
            {
                throw new NotImplementedException("Optional Module?");
            }

            reader.MoveTo(offset);

            var signature = reader.ReadUInt32();
            var next = reader.ReadUInt32();
            var nameLength = reader.ReadByte();
            var name = reader.ReadBytes(nameLength);

            return new ModuleName(
                Signature: signature,
                Next: next,
                NameLength: nameLength,
                Name: Encoding.ASCII.GetString(name));
        }

        private Setting ReadSettingDescriptor(uint offset)
        {
            reader.MoveTo(offset);

            var signature = reader.ReadUInt32();
            var next = reader.ReadUInt32();
            var moduleName = reader.ReadUInt32();
            var blobSize = reader.ReadUInt32();
            var blob = reader.ReadBytes((int)blobSize);

            return new Setting(
                Signature: signature,
                Next: next,
                ModuleName: moduleName,
                BlobSize: blobSize,
                Blob: blob,
                OfModuleName: reader.ReadModuleDescriptor(moduleName));
        }

        private Event ReadEventDescriptor(uint offset)
        {
            reader.MoveTo(offset);

            var signature = reader.ReadUInt32();
            var prev = reader.ReadUInt32();
            var next = reader.ReadUInt32();
            var moduleName = reader.ReadUInt32();
            var timestamp = reader.ReadUInt32();
            var flags = reader.ReadUInt32();
            var isUtf8 = (flags & 0x10) != 0;
            var type = reader.ReadUInt16();
            var blobsize = reader.ReadUInt32();
            var blob = reader.ReadBytes((int)blobsize);
            var decodeText = DecodeText(isUtf8);

            return new Event(
                Signature: signature,
                Prev: prev,
                Next: next,
                ModuleName: moduleName,
                Timestamp: timestamp,
                Flags: flags,
                Type: type,
                Blobsize: blobsize,
                Text: decodeText(blob),
                OfModuleName: reader.ReadModuleDescriptor(moduleName));
        }
    }

    private static Func<BinaryReader, uint, Contact> ReadContactDescriptor(DatabaseVersionConstants dbVersion)
    {
        return (reader, offset) =>
        {
            reader.MoveTo(offset);
            var signature = reader.ReadUInt32();
            var next = reader.ReadUInt32();
            var firstSetting = reader.ReadUInt32();
            var eventCount = reader.ReadUInt32();
            var firstEvent = reader.ReadUInt32();
            var lastEvent = reader.ReadUInt32();
            var firstUnreadEvent = reader.ReadUInt32();
            var firstUnreadTimestamp = reader.ReadUInt32();
            var contactId = reader.ReadContactId(dbVersion);

            return new Contact(
                Signature: signature,
                Next: next,
                FirstSetting: firstSetting,
                EventCount: reader.ReadUInt32(),
                FirstEvent: reader.ReadUInt32(),
                LastEvent: reader.ReadUInt32(),
                FirstUnreadEvent: reader.ReadUInt32(),
                FirstUnreadTimestamp: reader.ReadUInt32(),
                ContactId: contactId,
                Settings: reader.ReadList(firstSetting, ReadSettingDescriptor),
                Events: reader.ReadList(firstEvent, ReadEventDescriptor));
        };
    }

    private static Func<byte[], string> DecodeText(bool isUtf8)
    => isUtf8
        ? Encoding.UTF8.GetString
        : Encoding.Latin1.GetString;
}
