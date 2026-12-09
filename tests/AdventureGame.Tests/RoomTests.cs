using Xunit;
using AdventureGame;

namespace AdventureGame.Tests;

public class RoomTests
{
    [Fact]
    public void Connect_CreatesBothDirections()
    {
        Room entrance = new Room("Entrance", "Entrance room");
        Room gallery = new Room("Gallery", "Gallery room");

        entrance.Connect(Room.EAST, gallery);

        Assert.Same(gallery, entrance.East);
        Assert.Same(entrance, gallery.West);
    }

    [Fact]
    public void GetNeighbor_MissingExitReturnsNull()
    {
        Room room = new Room("Entrance", "Entrance room");

        Assert.Null(room.GetNeighbor(Room.NORTH));
    }

    [Fact]
    public void Connect_RejectsSelfConnection()
    {
        Room room = new Room("Entrance", "Entrance room");

        Assert.Throws<InvalidOperationException>(
            () => room.Connect(Room.EAST, room));
    }

    [Fact]
    public void Connect_RejectsOccupiedExit()
    {
        Room entrance = new Room("Entrance", "");
        Room gallery = new Room("Gallery", "");
        Room archive = new Room("Archive", "");

        entrance.Connect(Room.EAST, gallery);

        Assert.Throws<InvalidOperationException>(
            () => entrance.Connect(Room.EAST, archive));

        Assert.Same(gallery, entrance.East);
    }
}