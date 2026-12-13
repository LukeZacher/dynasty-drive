using DynastyDrive.Domain.Players;

namespace DynastyDrive.Domain.Teams;

public class Contract
{
    public const int MaxYears = 10;

    private readonly List<ContractYear> _years = new();

    public ContractId Id { get; private set; }
    public TeamId TeamId { get; private set; }
    public PlayerId PlayerId { get; private set; }
    public int FirstSeasonYear => _years[0].SeasonYear;
    public int LastSeasonYear => _years[^1].SeasonYear;
    public int? TerminatedSeason { get; private set; }
    public IReadOnlyCollection<ContractYear> Years => _years.AsReadOnly();

    internal Contract(
        TeamId teamId,
        PlayerId playerId,
        int firstSeasonYear,
        IReadOnlyList<decimal> yearlySalaries
    )
    {
        if (teamId == default)
            throw new ArgumentException("Team ID is required.", nameof(teamId));
        if (playerId == default)
            throw new ArgumentException("Player ID is required.", nameof(playerId));

        if (yearlySalaries.Count < 1 || yearlySalaries.Count > MaxYears)
            throw new ArgumentException(
                $"Invalid contract length ({yearlySalaries.Count} years). Must be between 1 and {MaxYears} years.",
                nameof(yearlySalaries)
            );

        for (int i = 0; i < yearlySalaries.Count; i++)
        {
            _years.Add(new ContractYear(firstSeasonYear + i, yearlySalaries[i]));
        }

        Id = ContractId.New();
        TeamId = teamId;
        PlayerId = playerId;
    }

    private Contract() { } // Used by EF Core when loading from the database.

    public decimal SalaryFor(int seasonYear)
    {
        if (seasonYear >= TerminatedSeason)
        {
            return 0;
        }

        return _years.FirstOrDefault(y => y.SeasonYear == seasonYear)?.Salary ?? 0;
    }

    // True if this contract is in effect during any season the other contract covers.
    public bool OverlapsWith(Contract other) => other.Years.Any(y => IsActiveIn(y.SeasonYear));

    public bool IsActiveIn(int seasonYear) =>
        seasonYear >= FirstSeasonYear
        && seasonYear <= LastSeasonYear
        && (TerminatedSeason is null || seasonYear < TerminatedSeason);

    internal void Terminate(int seasonYear)
    {
        if (!_years.Any(y => y.SeasonYear == seasonYear))
            throw new ArgumentOutOfRangeException(
                nameof(seasonYear),
                seasonYear,
                $"Cannot terminate contract: Season {seasonYear} is outside contract's years ({FirstSeasonYear}–{LastSeasonYear})."
            );

        if (TerminatedSeason is not null)
            throw new InvalidOperationException(
                $"Contract was already terminated in {TerminatedSeason}."
            );

        TerminatedSeason = seasonYear;
    }
}
