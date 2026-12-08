using DynastyDrive.Domain.Teams;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DynastyDrive.Infrastructure.Persistence.Converters;

public class TeamIdConverter : ValueConverter<TeamId, Guid>
{
    public TeamIdConverter()
        : base(id => id.Value, value => new TeamId(value)) { }
}
