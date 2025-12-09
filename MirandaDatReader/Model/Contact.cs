using Funcky.Extensions;
using Funcky.Monads;
using System.Collections.Immutable;

namespace MirandaDatReader.Model;

public record Contact(ImmutableList<Event> Events, ImmutableDictionary<string, Setting> Settings)
{
    public bool IsICQ
        => Settings
                .GetValueOrNone("UIN")
                .SelectMany(setting => setting.Module)
                .Select(module => module.Name == "ICQ")
                .GetOrElse(false);

    public Option<string> UIN
    => Settings.GetValueOrNone("UIN")
            .Select(setting => setting.ExpectString);

    public Option<string> Nick
        => Settings.GetValueOrNone("MyHandle")
            .Select(setting => setting.ExpectString);
}