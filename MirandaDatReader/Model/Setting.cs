using Funcky.Monads;
using System.Diagnostics;

namespace MirandaDatReader.Model;

public record Setting(
    string Name,
    Value Value,
    Option<Module> Module)
{
    public string ExpectString
        => Value.Match(
            _ => throw new UnreachableException(),
            _ => throw new UnreachableException(),
            _ => throw new UnreachableException(),
            _ => throw new UnreachableException(),
            s => s.Value,
            _ => throw new UnreachableException());
};