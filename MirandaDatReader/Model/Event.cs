using Funcky.Monads;
namespace MirandaDatReader.Model;

public record Event(
    DateTime EventAt,
    string Text,
    Direction Direction,
    EventType EventType,
    bool IsRead,
    Option<Module> Module);
