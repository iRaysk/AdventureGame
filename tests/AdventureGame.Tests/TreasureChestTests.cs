
using Xunit;
using AdventureGame;
using static AdventureGame.Room;

namespace AdventureGame.Tests;

public class TreasureChestTests
{
    [Fact]
    public void Chest_StartsLockedWithTreasureInside()
    {
        Room hall = new Room("Inner Hall", "");
        Item key = new Item("Chest Key", "");
        Item treasure = new Item("Treasure", "");

        TreasureChest chest = new TreasureChest(
            "Treasure Chest", key, treasure);

        hall.PlaceChest(chest);

        Assert.True(chest.IsLocked);
        Assert.False(chest.IsOpen);
        Assert.Same(treasure, chest.ContainedTreasure);
        Assert.Null(hall.FindItem("Treasure"));
    }

    [Fact]
    public void Chest_CannotOpenWithoutCorrectKey()
    {
        Room hall = new Room("Inner Hall", "");
        Player player = new Player(hall);

        Item key = new Item("Chest Key", "");
        Item wrongKey = new Item("Iron Key", "");
        Item treasure = new Item("Treasure", "");

        TreasureChest chest = new TreasureChest(
            "Treasure Chest", key, treasure);

        hall.PlaceChest(chest);
        hall.PlaceItem(wrongKey);

        player.TryTake("Iron Key", out _);

        Assert.False(chest.TryOpen(player, out _));
        Assert.True(chest.IsLocked);
        Assert.Same(treasure, chest.ContainedTreasure);
    }

    [Fact]
    public void Chest_RequiresExactKeyReference()
    {
        Room hall = new Room("Inner Hall", "");
        Player player = new Player(hall);

        Item key = new Item("Chest Key", "");
        Item duplicateKey = new Item("Chest Key", "");
        Item treasure = new Item("Treasure", "");

        TreasureChest chest = new TreasureChest(
            "Treasure Chest", key, treasure);

        hall.PlaceItem(duplicateKey);
        player.TryTake("Chest Key", out _);

        Assert.False(chest.TryOpen(player, out _));
        Assert.False(chest.IsOpen);
    }

    [Fact]
    public void Chest_OpensWithCorrectKey()
    {
        Room hall = new Room("Inner Hall", "");
        Player player = new Player(hall);

        Item key = new Item("Chest Key", "");
        Item treasure = new Item("Treasure", "");

        TreasureChest chest = new TreasureChest(
            "Treasure Chest", key, treasure);

        hall.PlaceChest(chest);
        hall.PlaceItem(key);

        player.TryTake("Chest Key", out _);

        Assert.True(chest.TryOpen(player, out _));
        Assert.True(chest.IsOpen);
        Assert.False(chest.IsLocked);
        Assert.Same(treasure, hall.FindItem("Treasure"));
        Assert.True(player.Carries(key));
    }

    [Fact]
    public void Chest_CannotReleaseTreasureTwice()
    {
        Room hall = new Room("Inner Hall", "");
        Player player = new Player(hall);

        Item key = new Item("Chest Key", "");
        Item treasure = new Item("Treasure", "");

        TreasureChest chest = new TreasureChest(
            "Treasure Chest", key, treasure);

        hall.PlaceItem(key);
        player.TryTake("Chest Key", out _);

        Assert.True(chest.TryOpen(player, out _));
        Assert.False(chest.TryOpen(player, out _));

        Assert.Single(hall.Items);
        Assert.Same(treasure, hall.Items[0]);
        Assert.Null(chest.ContainedTreasure);
    }

    [Fact]
    public void Treasure_CanBeTakenAfterOpeningChest()
    {
        Room hall = new Room("Inner Hall", "");
        Player player = new Player(hall);

        Item key = new Item("Chest Key", "");
        Item treasure = new Item("Treasure", "");

        TreasureChest chest = new TreasureChest(
            "Treasure Chest", key, treasure);

        hall.PlaceItem(key);

        Assert.False(player.TryTake("Treasure", out _));

        player.TryTake("Chest Key", out _);
        chest.TryOpen(player, out _);

        Assert.True(player.TryTake("Treasure", out _));
        Assert.True(player.Carries(treasure));
        Assert.True(player.Carries(key));
        Assert.Null(hall.FindItem("Treasure"));
    }

    [Fact]
    public void Chest_CannotBeCollected()
    {
        Room hall = new Room("Inner Hall", "");
        Player player = new Player(hall);

        Item key = new Item("Chest Key", "");
        Item treasure = new Item("Treasure", "");

        TreasureChest chest = new TreasureChest(
            "Treasure Chest", key, treasure);

        hall.PlaceChest(chest);

        Assert.False(player.TryTake("Treasure Chest", out _));
        Assert.Empty(player.Inventory);
        Assert.Same(chest, hall.Chest);
    }

    [Fact]
    public void Room_CannotContainTwoChests()
    {
        Room hall = new Room("Inner Hall", "");

        Item key = new Item("Chest Key", "");
        Item treasure = new Item("Treasure", "");

        TreasureChest first = new TreasureChest(
            "Treasure Chest", key, treasure);

        TreasureChest second = new TreasureChest(
            "Second Chest", key, treasure);

        hall.PlaceChest(first);

        Assert.Throws<InvalidOperationException>(
            () => hall.PlaceChest(second));

        Assert.Same(first, hall.Chest);
    }

    [Fact]
    public void Openable_WorksWithDoorsAndChests()
    {
        Room gallery = new Room("Gallery", "");
        Room storage = new Room("Storage", "");

        gallery.Connect(EAST, storage);

        Door door = new Door("Iron Door");
        gallery.AttachDoor(EAST, door);

        Item key = new Item("Chest Key", "");
        Item treasure = new Item("Treasure", "");

        TreasureChest chest = new TreasureChest(
            "Treasure Chest", key, treasure);

        storage.PlaceChest(chest);

        IOpenable? foundDoor = gallery.FindOpenable("iron door");
        IOpenable? foundChest = storage.FindOpenable("treasure chest");

        Assert.Same(door, foundDoor);
        Assert.Same(chest, foundChest);
    }

    [Fact]
    public void Victory_RequiresOriginalTreasure()
    {
        Room hall = new Room("Inner Hall", "");
        Player player = new Player(hall);

        Item treasure = new Item("Treasure", "");
        Item duplicate = new Item("Treasure", "");

        hall.PlaceItem(duplicate);
        player.TryTake("Treasure", out _);

        Assert.True(player.Carries(duplicate));
        Assert.False(player.Carries(treasure));
    }
}
