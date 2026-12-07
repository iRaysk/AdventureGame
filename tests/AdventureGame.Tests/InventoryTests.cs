using Xunit;
using AdventureGame;

namespace AdventureGame.Tests;

public class InventoryTests
{
    [Fact]
    public void Inventory_StartsEmpty()
    {
        Room room = new Room("Entrance", "");
        Player player = new Player(room);

        Assert.Empty(player.Inventory);
    }

    [Fact]
    public void Room_StoresMultipleItems()
    {
        Room room = new Room("Gallery", "");

        Item coin = new Item("Old Coin", "");
        Item ring = new Item("Copper Ring", "");

        room.PlaceItem(coin);
        room.PlaceItem(ring);

        Assert.Equal(2, room.Items.Count);
        Assert.Same(coin, room.FindItem("OLD COIN"));
        Assert.Same(ring, room.FindItem("copper ring"));
    }

    [Fact]
    public void Take_TransfersItemToInventory()
    {
        Room room = new Room("Gallery", "");
        Item coin = new Item("Old Coin", "");

        room.PlaceItem(coin);

        Player player = new Player(room);

        Assert.True(player.TryTake("Old Coin", out _));
        Assert.Empty(room.Items);
        Assert.Same(coin, player.Inventory[0]);
    }

    [Fact]
    public void Drop_TransfersItemToRoom()
    {
        Room room = new Room("Gallery", "");
        Item coin = new Item("Old Coin", "");

        room.PlaceItem(coin);

        Player player = new Player(room);

        player.TryTake("Old Coin", out _);

        Assert.True(player.TryDrop("Old Coin", out _));
        Assert.Empty(player.Inventory);
        Assert.Same(coin, room.Items[0]);
    }

    [Fact]
    public void TakeAndDrop_RejectMissingItems()
    {
        Room room = new Room("Entrance", "");
        Player player = new Player(room);

        Assert.False(player.TryTake("Old Coin", out _));
        Assert.False(player.TryDrop("Old Coin", out _));

        Assert.Empty(player.Inventory);
        Assert.Empty(room.Items);
        Assert.Same(room, player.CurrentRoom);
    }

    [Fact]
    public void Items_PersistAfterMovement()
    {
        Room gallery = new Room("Gallery", "");
        Room archive = new Room("Archive", "");

        gallery.Connect(Room.NORTH, archive);

        Item coin = new Item("Old Coin", "");
        Item token = new Item("Brass Token", "");

        gallery.PlaceItem(coin);
        archive.PlaceItem(token);

        Player player = new Player(gallery);

        Assert.True(player.TryTake("Old Coin", out _));
        Assert.True(player.TryMove(Room.NORTH, out _));
        Assert.True(player.TryTake("Brass Token", out _));

        Assert.Equal(2, player.Inventory.Count);

        Assert.True(player.TryDrop("Old Coin", out _));
        Assert.True(player.TryMove(Room.SOUTH, out _));
        Assert.True(player.TryMove(Room.NORTH, out _));

        Assert.Same(coin, archive.FindItem("Old Coin"));
        Assert.True(player.TryTake("Old Coin", out _));
        Assert.Equal(2, player.Inventory.Count);
        Assert.Same(coin, player.Inventory[1]);
        Assert.Empty(archive.Items);
    }

    [Fact]
    public void Room_RejectsDuplicateReference()
    {
        Room room = new Room("Gallery", "");
        Item coin = new Item("Old Coin", "");

        room.PlaceItem(coin);

        Assert.Throws<InvalidOperationException>(
            () => room.PlaceItem(coin));
    }
}