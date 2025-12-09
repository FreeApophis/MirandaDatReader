using System.Collections.Immutable;

namespace MirandaDatReader.Model;

public record Database(
    DatabaseVersion Version,
    ImmutableList<Module> Modules,
    ImmutableList<Contact> Contacts);
