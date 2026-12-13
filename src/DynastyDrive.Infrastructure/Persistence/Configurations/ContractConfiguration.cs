using DynastyDrive.Domain.Players;
using DynastyDrive.Domain.Teams;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DynastyDrive.Infrastructure.Persistence.Configurations;

public class ContractConfiguration : IEntityTypeConfiguration<Contract>
{
    public void Configure(EntityTypeBuilder<Contract> builder)
    {
        builder.ToTable("Contracts");

        builder.HasKey(c => c.Id);

        builder
            .HasOne<Player>()
            .WithMany()
            .HasForeignKey(c => c.PlayerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.Years).WithOne().HasForeignKey("ContractId");

        builder.Navigation(c => c.Years).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
