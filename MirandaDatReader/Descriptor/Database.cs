namespace MirandaDatReader.Descriptor;

internal record Database(
    byte[] Signature,
    uint Version,
    uint FileEnd,
    uint SlackSpace,
    uint ContactCount,
    uint FirstContact,
    uint User,
    uint FirstModuleName,
    IEnumerable<Contact> Contacts,
    IEnumerable<ModuleName> ModuleNames)
{
    // The signature is "Miranda ICQ DB" and 0 and 26.
    public static readonly byte[] ValidSignature = [77, 105, 114, 97, 110, 100, 97, 32, 73, 67, 81, 32, 68, 66, 0, 26];
}
