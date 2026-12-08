using DynastyDrive.Domain.Teams;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DynastyDrive.Infrastructure.Persistence.Converters;

public class ContractIdConverter : ValueConverter<ContractId, Guid>
{
    public ContractIdConverter()
        : base(id => id.Value, value => new ContractId(value)) { }
}
