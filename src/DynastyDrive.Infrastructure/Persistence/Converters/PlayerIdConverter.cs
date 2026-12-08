using DynastyDrive.Domain.Players;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DynastyDrive.Infrastructure.Persistence.Converters;

public class PlayerIdConverter : ValueConverter<PlayerId, Guid>
{
    public PlayerIdConverter()
        : base(id => id.Value, value => new PlayerId(value)) { }
}
