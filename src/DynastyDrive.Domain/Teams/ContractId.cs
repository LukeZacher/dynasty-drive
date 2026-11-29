using DynastyDrive.Domain.Common;

namespace DynastyDrive.Domain.Teams;

public readonly record struct ContractId(Guid Value)
{
    public static ContractId New() => new(SequentialGuid.New());
}
