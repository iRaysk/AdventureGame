using Xunit;
using AdventureGame;

namespace AdventureGame.Tests;

public class LampTests
{
    [Fact]
    public void Lamp_StartsOff()
    {
        Lamp lamp = new Lamp("Lamp", "");

        Assert.False(lamp.IsOn);
    }

    [Fact]
    public void Lamp_CanToggleOnAndOff()
    {
        Room room = new Room("Gallery", "");
        Lamp lamp = new Lamp("Lamp", "");

        room.PlaceItem(lamp);

        Player player = new Player(room);
        player.TryTake("Lamp", out _);

        lamp.Toggle(player);
        Assert.True(lamp.IsOn);

        lamp.Toggle(player);
        Assert.False(lamp.IsOn);
    }

    [Fact]
    public void ActiveLamp_IlluminatesDarkRoom()
    {
        Room room = new Room("Archive", "", false);
        Lamp lamp = new Lamp("Lamp", "");

        room.PlaceItem(lamp);

        Player player = new Player(room);
        player.TryTake("Lamp", out _);

        Assert.False(Program.HasLight(player));

        lamp.Toggle(player);

        Assert.True(Program.HasLight(player));
        Assert.False(room.IsLit);
    }

    [Fact]
    public void DroppedLamp_PreservesLightAndIdentity()
    {
        Room room = new Room("Archive", "", false);
        Lamp lamp = new Lamp("Lamp", "");

        room.PlaceItem(lamp);

        Player player = new Player(room);
        player.TryTake("Lamp", out _);

        lamp.Toggle(player);
        player.TryDrop("Lamp", out _);

        Assert.True(lamp.IsOn);
        Assert.True(Program.HasLight(player));
        Assert.Empty(player.Inventory);
        Assert.Same(lamp, room.FindItem("Lamp"));

        player.TryTake("Lamp", out _);

        Assert.Same(lamp, player.Inventory[0]);
        Assert.True(lamp.IsOn);
    }

    [Fact]
    public void Grue_AllowsLampReactivation()
    {
        Room room = new Room("Archive", "", false);
        Lamp lamp = new Lamp("Lamp", "");

        room.PlaceItem(lamp);

        Player player = new Player(room);
        player.TryTake("Lamp", out _);

        string[] command = { "USE", "LAMP" };

        Assert.False(Program.IsGrueAttack(player, command));
    }

    [Fact]
    public void Grue_AttacksWhenLampIsMissing()
    {
        Room room = new Room("Archive", "", false);
        Player player = new Player(room);

        string[] command = { "USE", "LAMP" };

        Assert.True(Program.IsGrueAttack(player, command));
    }

    [Fact]
    public void Grue_AttacksWhenLampIsOff()
    {
        Room room = new Room("Archive", "", false);
        Lamp lamp = new Lamp("Lamp", "");

        room.PlaceItem(lamp);

        Player player = new Player(room);
        player.TryTake("Lamp", out _);

        string[] command = { "LOOK" };

        Assert.True(Program.IsGrueAttack(player, command));
    }
}