using DynastyDrive.Domain.Teams;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DynastyDrive.Infrastructure.Persistence.Configurations;

public class ContractYearConfiguration : IEntityTypeConfiguration<ContractYear>
{
    public void Configure(EntityTypeBuilder<ContractYear> builder)
    {
        builder.ToTable("ContractYears");

        builder.HasKey("ContractId", nameof(ContractYear.SeasonYear));
    }
}
