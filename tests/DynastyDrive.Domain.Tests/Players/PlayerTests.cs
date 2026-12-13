using DynastyDrive.Domain.Players;
using DynastyDrive.Domain.Teams;

namespace DynastyDrive.Domain.Tests.Players;

public class PlayerTests
{
    [Fact]
    public void JoinTeam_WithOwnContract_MakesPlayerActiveOnTeam()
    {
        var player = new Player("Joe", "Smith", new DateOnly(2003, 5, 1), Position.QB);
        var team = new Team();
        Contract contract = team.SignContract(
            player.Id,
            2027,
            [1_000_000m],
            salaryCap: 200_000_000m
        );

        player.JoinTeam(contract);

        Assert.Equal(PlayerStatus.Active, player.Status);
        Assert.Equal(team.Id, player.TeamId);
    }

    [Fact]
    public void Retire_MakesPlayerRetiredAndWithoutTeam()
    {
        var player = new Player("Joe", "Smith", new DateOnly(2003, 5, 1), Position.QB);
        var team = new Team();
        Contract contract = team.SignContract(
            player.Id,
            2027,
            [1_000_000m],
            salaryCap: 200_000_000m
        );

        player.JoinTeam(contract);
        player.Retire();

        Assert.Equal(PlayerStatus.Retired, player.Status);
        Assert.Null(player.TeamId);
    }

    [Fact]
    public void Constructor_FirstNameOverMaxLength_Throws()
    {
        string firstName = new string('a', Player.MaxNameLength + 1);
        string lastName = new string('a', Player.MaxNameLength);

        var ex = Assert.Throws<ArgumentException>(() =>
        {
            new Player(firstName, lastName, new DateOnly(2002, 4, 25), Position.RB);
        });

        Assert.Equal("firstName", ex.ParamName);
    }

    [Fact]
    public void Constructor_NamesWithSurroundingWhitespace_AreTrimmed()
    {
        var player = new Player("   John ", " Von Pork   ", new DateOnly(2004, 8, 3), Position.WR);

        Assert.Equal("John", player.FirstName);
        Assert.Equal("Von Pork", player.LastName);
    }
}
