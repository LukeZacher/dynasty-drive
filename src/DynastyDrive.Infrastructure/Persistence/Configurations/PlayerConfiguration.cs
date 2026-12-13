using DynastyDrive.Domain.Players;
using DynastyDrive.Domain.Teams;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DynastyDrive.Infrastructure.Persistence.Configurations;

public class PlayerConfiguration : IEntityTypeConfiguration<Player>
{
    public void Configure(EntityTypeBuilder<Player> builder)
    {
        builder.HasKey(p => p.Id);

        builder
            .HasOne<Team>()
            .WithMany()
            .HasForeignKey(p => p.TeamId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.FirstName).HasMaxLength(Player.MaxNameLength);
        builder.Property(p => p.LastName).HasMaxLength(Player.MaxNameLength);
    }
}
