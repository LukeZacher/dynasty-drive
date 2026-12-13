using DynastyDrive.Domain.Players;
using DynastyDrive.Domain.Teams;
using DynastyDrive.Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;

namespace DynastyDrive.Infrastructure.Persistence;

public class DynastyDriveDbContext : DbContext
{
    public DynastyDriveDbContext(DbContextOptions<DynastyDriveDbContext> options)
        : base(options) { }

    public DbSet<Player> Players => Set<Player>();
    public DbSet<Team> Teams => Set<Team>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<PlayerId>().HaveConversion<PlayerIdConverter>();
        configurationBuilder.Properties<TeamId>().HaveConversion<TeamIdConverter>();
        configurationBuilder.Properties<ContractId>().HaveConversion<ContractIdConverter>();
        configurationBuilder.Properties<decimal>().HavePrecision(14, 2);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DynastyDriveDbContext).Assembly);
    }
}
