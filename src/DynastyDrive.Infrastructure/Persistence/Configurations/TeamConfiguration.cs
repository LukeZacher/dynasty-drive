using DynastyDrive.Domain.Teams;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DynastyDrive.Infrastructure.Persistence.Configurations;

public class TeamConfiguration : IEntityTypeConfiguration<Team>
{
    public void Configure(EntityTypeBuilder<Team> builder)
    {
        builder.HasKey(t => t.Id);

        builder.HasMany(t => t.Contracts).WithOne().HasForeignKey(c => c.TeamId);

        builder.Navigation(t => t.Contracts).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
