using Xunit;
using AdventureGame;
using static AdventureGame.Room;

namespace AdventureGame.Tests;

public class DoorTests
{
    [Fact]
    public void LockedDoor_StartsClosed()
    {
        Item key = new Item("Iron Key", "");
        Door door = new Door("Iron Door", key);

        Assert.True(door.IsLocked);
        Assert.False(door.IsOpen);
    }

    [Fact]
    public void LockedDoor_CannotOpenWithoutKey()
    {
        Room room = new Room("Gallery", "");
        Player player = new Player(room);
        Item key = new Item("Iron Key", "");
        Door door = new Door("Iron Door", key);

        Assert.False(door.TryOpen(player, out _));
        Assert.True(door.IsLocked);
        Assert.False(door.IsOpen);
    }

    [Fact]
    public void LockedDoor_RequiresExactKey()
    {
        Room room = new Room("Gallery", "");
        Player player = new Player(room);

        Item key = new Item("Iron Key", "");
        Item wrongKey = new Item("Iron Key", "");

        Door door = new Door("Iron Door", key);

        room.PlaceItem(wrongKey);
        player.TryTake("Iron Key", out _);

        Assert.False(door.TryOpen(player, out _));

        room.PlaceItem(key);
        player.TryTake("Iron Key", out _);

        Assert.True(door.TryOpen(player, out _));
        Assert.False(door.IsLocked);
        Assert.True(door.IsOpen);
        Assert.Contains(key, player.Inventory);
        Assert.Contains(wrongKey, player.Inventory);
    }

    [Fact]
    public void UnlockedDoor_OpensWithoutKey()
    {
        Room room = new Room("Gallery", "");
        Player player = new Player(room);
        Door door = new Door("Wooden Door");

        Assert.False(door.IsLocked);
        Assert.False(door.IsOpen);

        Assert.True(door.TryOpen(player, out _));
        Assert.True(door.IsOpen);

        Assert.False(door.TryOpen(player, out _));
        Assert.True(door.IsOpen);
    }

    [Fact]
    public void ConnectedRooms_ShareSameDoor()
    {
        Room gallery = new Room("Gallery", "");
        Room storage = new Room("Storage", "");

        gallery.Connect(EAST, storage);

        Door door = new Door("Iron Door");
        gallery.AttachDoor(EAST, door);

        Assert.Same(door, gallery.GetDoor(EAST));
        Assert.Same(door, storage.GetDoor(WEST));

        Player player = new Player(gallery);

        door.TryOpen(player, out _);

        Assert.True(storage.GetDoor(WEST)!.IsOpen);
    }

    [Fact]
    public void ClosedDoor_BlocksMovement()
    {
        Room gallery = new Room("Gallery", "");
        Room storage = new Room("Storage", "");

        gallery.Connect(EAST, storage);

        Door door = new Door("Iron Door");
        gallery.AttachDoor(EAST, door);

        Player player = new Player(gallery);

        Assert.False(player.TryMove(EAST, out _));
        Assert.Same(gallery, player.CurrentRoom);
        Assert.Null(player.ReturnDirection);
    }

    [Fact]
    public void OpenDoor_AllowsMovementBothWays()
    {
        Room gallery = new Room("Gallery", "");
        Room storage = new Room("Storage", "");

        gallery.Connect(EAST, storage);

        Door door = new Door("Iron Door");
        gallery.AttachDoor(EAST, door);

        Player player = new Player(gallery);

        door.TryOpen(player, out _);

        Assert.True(player.TryMove(EAST, out _));
        Assert.Same(storage, player.CurrentRoom);

        Assert.True(player.TryMove(WEST, out _));
        Assert.Same(gallery, player.CurrentRoom);
        Assert.True(door.IsOpen);
    }

    [Fact]
    public void Grue_InterruptsOpenInDarkness()
    {
        Room archive = new Room("Archive", "", false);
        Player player = new Player(archive);

        string[] command = { "OPEN", "IRON", "DOOR" };

        Assert.True(Program.IsValidCommand(command));
        Assert.True(Program.IsGrueAttack(player, command));
    }
}