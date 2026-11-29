using DynastyDrive.Domain.Common;

namespace DynastyDrive.Domain.Players;

public readonly record struct PlayerId(Guid Value)
{
    public static PlayerId New() => new(SequentialGuid.New());
}
