using DynastyDrive.Domain.Common;

namespace DynastyDrive.Domain.Teams;

public readonly record struct TeamId(Guid Value)
{
    public static TeamId New() => new(SequentialGuid.New());
}
