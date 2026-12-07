using Xunit;
using AdventureGame;

namespace AdventureGame.Tests;

public class PlayerTests
{
    [Fact]
    public void Constructor_SetsStartingRoom()
    {
        Room entrance = new Room("Entrance", "");
        Player player = new Player(entrance);

        Assert.Same(entrance, player.CurrentRoom);
    }

    [Fact]
    public void TryMove_ValidExit()
    {
        Room entrance = new Room("Entrance", "");
        Room gallery = new Room("Gallery", "");

        entrance.Connect(Room.EAST, gallery);

        Player player = new Player(entrance);

        Assert.True(player.TryMove(Room.EAST, out _));
        Assert.Same(gallery, player.CurrentRoom);
    }

    [Fact]
    public void TryMove_MissingExit()
    {
        Room entrance = new Room("Entrance", "");
        Player player = new Player(entrance);

        Assert.False(player.TryMove(Room.NORTH, out _));
        Assert.Same(entrance, player.CurrentRoom);
    }

    [Fact]
    public void TryMove_InvalidDirection()
    {
        Room entrance = new Room("Entrance", "");
        Player player = new Player(entrance);

        Assert.False(player.TryMove("UP", out _));
        Assert.Same(entrance, player.CurrentRoom);
    }

    [Fact]
    public void TryMove_ReturnToStartingRoom()
    {
        Room entrance = new Room("Entrance", "");
        Room gallery = new Room("Gallery", "");

        entrance.Connect(Room.EAST, gallery);

        Player player = new Player(entrance);

        player.TryMove(Room.EAST, out _);
        player.TryMove(Room.WEST, out _);

        Assert.Same(entrance, player.CurrentRoom);
    }
}