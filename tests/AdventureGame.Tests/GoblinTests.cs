using Xunit;
using AdventureGame;
using static AdventureGame.Room;

namespace AdventureGame.Tests;

public class GoblinTests
{
    [Fact]
    public void Player_StartsHealthy()
    {
        Room room = new Room("Workshop", "");
        Player player = new Player(room);

        Assert.Equal(PlayerHealth.Healthy, player.Health);
        Assert.False(player.IsDefeated);
    }

    [Fact]
    public void Goblin_BlocksMovementAndWoundsPlayer()
    {
        Room workshop = new Room("Workshop", "");
        Room innerHall = new Room("Inner Hall", "");

        workshop.Connect(EAST, innerHall);
        workshop.PlaceGoblin(new Goblin("Goblin", EAST));

        Player player = new Player(workshop);

        Assert.False(player.TryMove(EAST, out _));
        Assert.Equal(PlayerHealth.Wounded, player.Health);
        Assert.Same(workshop, player.CurrentRoom);
        Assert.False(player.IsDefeated);
    }

    [Fact]
    public void Goblin_SecondAttackDefeatsPlayer()
    {
        Room workshop = new Room("Workshop", "");
        Room innerHall = new Room("Inner Hall", "");

        workshop.Connect(EAST, innerHall);
        workshop.PlaceGoblin(new Goblin("Goblin", EAST));

        Player player = new Player(workshop);

        player.TryMove(EAST, out _);

        Assert.False(player.TryMove(EAST, out _, out bool fatal));
        Assert.True(fatal);
        Assert.True(player.IsDefeated);
        Assert.Equal(PlayerHealth.Defeated, player.Health);
        Assert.Same(workshop, player.CurrentRoom);
    }

    [Fact]
    public void WoundedPlayer_CanLeaveThroughUnguardedExit()
    {
        Room storage = new Room("Storage", "");
        Room workshop = new Room("Workshop", "");
        Room innerHall = new Room("Inner Hall", "");

        storage.Connect(NORTH, workshop);
        workshop.Connect(EAST, innerHall);
        workshop.PlaceGoblin(new Goblin("Goblin", EAST));

        Player player = new Player(storage);

        Assert.True(player.TryMove(NORTH, out _));
        Assert.Equal(PlayerHealth.Healthy, player.Health);

        Assert.False(player.TryMove(EAST, out _));
        Assert.Equal(SOUTH, player.ReturnDirection);

        Assert.True(player.TryMove(SOUTH, out _));
        Assert.Same(storage, player.CurrentRoom);
        Assert.Equal(NORTH, player.ReturnDirection);
        Assert.Equal(PlayerHealth.Wounded, player.Health);
    }

    [Fact]
    public void Goblin_CanBeFoundIgnoringCase()
    {
        Room workshop = new Room("Workshop", "");
        Room innerHall = new Room("Inner Hall", "");

        workshop.Connect(EAST, innerHall);

        Goblin goblin = new Goblin("Goblin", EAST);
        workshop.PlaceGoblin(goblin);

        Assert.Same(goblin, workshop.FindGoblin("goblin"));
        Assert.Same(goblin, workshop.FindGuard(EAST));
        Assert.Null(workshop.FindGuard(WEST));
    }

    [Fact]
    public void UnplacedGoblin_CannotAttackPlayer()
    {
        Room workshop = new Room("Workshop", "");
        Room innerHall = new Room("Inner Hall", "");

        workshop.Connect(EAST, innerHall);

        Goblin goblin = new Goblin("Goblin", EAST);
        Player player = new Player(workshop);

        Assert.False(goblin.TryBlockPassage(player, EAST, out _));
        Assert.Equal(PlayerHealth.Healthy, player.Health);
    }

    [Fact]
    public void Goblin_CannotAttackFromAnotherRoom()
    {
        Room workshop = new Room("Workshop", "");
        Room innerHall = new Room("Inner Hall", "");
        Room storage = new Room("Storage", "");

        workshop.Connect(EAST, innerHall);

        Goblin goblin = new Goblin("Goblin", EAST);
        workshop.PlaceGoblin(goblin);

        Player player = new Player(storage);

        Assert.False(goblin.TryBlockPassage(player, EAST, out _));
        Assert.Equal(PlayerHealth.Healthy, player.Health);
    }

    [Fact]
    public void Player_CanBeDefeatedDirectly()
    {
        Room archive = new Room("Archive", "", false);
        Player player = new Player(archive);

        player.Defeat();

        Assert.True(player.IsDefeated);
        Assert.Equal(PlayerHealth.Defeated, player.Health);
    }
}