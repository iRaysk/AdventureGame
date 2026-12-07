using Xunit;
using AdventureGame;

namespace AdventureGame.Tests;

public class DarknessTests
{
    [Fact]
    public void Room_IsLitByDefault()
    {
        Room room = new Room("Entrance", "");

        Assert.True(room.IsLit);
    }

    [Fact]
    public void Room_CanBeDark()
    {
        Room room = new Room("Archive", "", false);

        Assert.False(room.IsLit);
    }

    [Fact]
    public void Move_RecordsReturnDirection()
    {
        Room gallery = new Room("Gallery", "");
        Room archive = new Room("Archive", "", false);

        gallery.Connect(Room.NORTH, archive);

        Player player = new Player(gallery);

        Assert.True(player.TryMove(Room.NORTH, out _));
        Assert.Equal(Room.SOUTH, player.ReturnDirection);
    }

    [Fact]
    public void Grue_AllowsSafeRetreat()
    {
        Room gallery = new Room("Gallery", "");
        Room archive = new Room("Archive", "", false);

        gallery.Connect(Room.NORTH, archive);

        Player player = new Player(gallery);
        player.TryMove(Room.NORTH, out _);

        string[] command = { "GO", "SOUTH" };

        Assert.False(Program.IsGrueAttack(player, command));
    }

    [Fact]
    public void Grue_AttacksUnsafeMovement()
    {
        Room archive = new Room("Archive", "", false);
        Player player = new Player(archive);

        string[] command = { "GO", "UP" };

        Assert.True(Program.IsValidCommand(command));
        Assert.True(Program.IsGrueAttack(player, command));
    }

    [Fact]
    public void Grue_AttacksWhenLooking()
    {
        Room archive = new Room("Archive", "", false);
        Player player = new Player(archive);

        string[] command = { "LOOK" };

        Assert.True(Program.IsGrueAttack(player, command));
    }

    [Fact]
    public void Grue_AllowsQuit()
    {
        Room archive = new Room("Archive", "", false);
        Player player = new Player(archive);

        string[] command = { "QUIT" };

        Assert.False(Program.IsGrueAttack(player, command));
    }

    [Fact]
    public void InvalidCommand_IsRejected()
    {
        string[] command = { "LOOK", "EXTRA" };

        Assert.False(Program.IsValidCommand(command));
    }
}