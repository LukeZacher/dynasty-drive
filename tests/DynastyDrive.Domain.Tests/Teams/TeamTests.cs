using DynastyDrive.Domain.Teams;

namespace DynastyDrive.Domain.Tests.Teams;

public class TeamTests
{
    [Fact]
    public void SignContract_ThatGoesOverCap_Throws()
    {
        decimal salaryCap = 55_000_000m;

        var team = new Team();

        team.SignContract(
            playerId: 1,
            firstSeasonYear: 2027,
            [50_000_000m, 45_000_000m, 45_000_000m],
            salaryCap
        );

        var ex = Assert.Throws<InvalidOperationException>(() =>
            team.SignContract(
                playerId: 2,
                firstSeasonYear: 2027,
                [10_000_000m, 12_000_000m],
                salaryCap
            )
        );

        Assert.Contains("cap", ex.Message);
    }

    [Fact]
    public void SignContract_ExactlyAtCap_Succeeds()
    {
        decimal salaryCap = 60_000_000m;

        var team = new Team();

        team.SignContract(playerId: 1, firstSeasonYear: 2027, [10_000_000m], salaryCap);
        team.SignContract(
            playerId: 2,
            firstSeasonYear: 2027,
            [20_000_000m, 22_000_000m],
            salaryCap
        );
        team.SignContract(
            playerId: 3,
            firstSeasonYear: 2027,
            [30_000_000m, 35_000_000m, 35_000_000m],
            salaryCap
        );
    }

    [Fact]
    public void SignContract_WithSamePlayerAndOverlappingSeasons_Throws()
    {
        decimal salaryCap = 150_000_000m;

        var team = new Team();

        team.SignContract(
            playerId: 1,
            firstSeasonYear: 2027,
            [50_000_000m, 45_000_000m, 45_000_000m],
            salaryCap
        );

        var ex = Assert.Throws<InvalidOperationException>(() =>
            team.SignContract(
                playerId: 1,
                firstSeasonYear: 2028,
                [30_000_000m, 30_000_000m],
                salaryCap
            )
        );

        Assert.Contains("overlap", ex.Message);
    }

    [Fact]
    public void ReleasePlayer_RemovesCapHitForReleaseSeasonAndAfter_KeepsContractHistory()
    {
        var team = new Team();
        team.SignContract(
            playerId: 1,
            firstSeasonYear: 2027,
            [10_000_000m, 10_000_000m, 10_000_000m],
            salaryCap: 100_000_000m
        );

        team.ReleasePlayer(playerId: 1, seasonYear: 2027);

        Assert.Equal(0m, team.CapHitFor(2027));
        Assert.Equal(0m, team.CapHitFor(2029));
        Assert.Single(team.Contracts);
    }

    [Fact]
    public void ReleasePlayer_WithNoContractForPlayer_Throws()
    {
        var team = new Team();

        team.SignContract(
            playerId: 1,
            firstSeasonYear: 2027,
            [5_500_000m],
            salaryCap: 150_000_000m
        );

        Assert.Throws<InvalidOperationException>(() =>
            team.ReleasePlayer(playerId: 2, seasonYear: 2027)
        );
    }

    [Fact]
    public void ReleasePlayer_WhenAlreadyReleased_Throws()
    {
        var team = new Team();

        team.SignContract(
            playerId: 1,
            firstSeasonYear: 2027,
            [8_000_000m, 8_000_000m, 8_000_000m],
            salaryCap: 150_000_000m
        );

        team.ReleasePlayer(playerId: 1, seasonYear: 2027);

        Assert.Throws<InvalidOperationException>(() =>
            team.ReleasePlayer(playerId: 1, seasonYear: 2027)
        );
    }

    [Fact]
    public void ReleasePlayer_InLaterSeason_KeepsEarlierSeasonCapHit()
    {
        var team = new Team();

        team.SignContract(
            playerId: 1,
            firstSeasonYear: 2027,
            [10_000_000m, 10_000_000m, 10_000_000m],
            salaryCap: 150_000_000m
        );

        team.ReleasePlayer(playerId: 1, seasonYear: 2028);

        Assert.Equal(10_000_000m, team.CapHitFor(2027));
        Assert.Equal(0m, team.CapHitFor(2028));
    }

    [Fact]
    public void SignContract_AfterPlayerReleased_AllowsResigningInLaterSeason()
    {
        decimal salaryCap = 150_000_000m;
        var team = new Team();

        team.SignContract(
            playerId: 1,
            firstSeasonYear: 2027,
            [10_000_000m, 10_000_000m, 10_000_000m],
            salaryCap
        );

        team.ReleasePlayer(playerId: 1, seasonYear: 2027);
        team.SignContract(playerId: 1, firstSeasonYear: 2028, [6_000_000m, 6_000_000m], salaryCap);
    }

    [Fact]
    public void SignContract_OverlappingExistingFutureContract_Throws()
    {
        decimal salaryCap = 150_000_000m;
        var team = new Team();

        team.SignContract(
            playerId: 1,
            firstSeasonYear: 2028,
            [10_000_000m, 10_000_000m, 10_000_000m],
            salaryCap
        );

        var ex = Assert.Throws<InvalidOperationException>(() =>
            team.SignContract(
                playerId: 1,
                firstSeasonYear: 2027,
                [10_000_000m, 10_000_000m],
                salaryCap
            )
        );

        Assert.Contains("overlap", ex.Message);
    }
}
