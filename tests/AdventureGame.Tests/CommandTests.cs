using Xunit;
using AdventureGame;

namespace AdventureGame.Tests;

public class CommandTests
{
    [Fact]
    public void GoCommand_ExecutesThroughInterface()
    {
        Room entrance = new Room("Entrance", "");
        Room gallery = new Room("Gallery", "");

        entrance.Connect(Room.EAST, gallery);

        Player player = new Player(entrance);
        ICommand command = new GoCommand();

        Assert.Equal("GO", command.Verb);

        command.Execute(player, "EAST");

        Assert.Same(gallery, player.CurrentRoom);
        Assert.Equal(Room.WEST, player.ReturnDirection);
    }

    [Fact]
    public void InterfaceDispatch_UsesDifferentOperations()
    {
        Room entrance = new Room("Entrance", "");
        Room gallery = new Room("Gallery", "");

        entrance.Connect(Room.EAST, gallery);

        Item coin = new Item("Old Coin", "");
        gallery.PlaceItem(coin);

        Player player = new Player(entrance);

        ICommand go = new GoCommand();
        ICommand take = new TakeCommand();

        go.Execute(player, "EAST");
        take.Execute(player, "OLD COIN");

        Assert.Same(gallery, player.CurrentRoom);
        Assert.Same(coin, Assert.Single(player.Inventory));
        Assert.Empty(gallery.Items);
    }

    [Fact]
    public void Commands_RejectInvalidArguments()
    {
        ICommand go = new GoCommand();
        ICommand look = new LookCommand();
        ICommand take = new TakeCommand();
        ICommand drop = new DropCommand();
        ICommand inventory = new InventoryCommand();

        Assert.False(go.HasValidArguments(new[] { "GO" }, out _));

        Assert.False(look.HasValidArguments(
            new[] { "LOOK", "EXTRA" }, out _));

        Assert.False(take.HasValidArguments(
            new[] { "TAKE" }, out _));

        Assert.False(drop.HasValidArguments(
            new[] { "DROP" }, out _));

        Assert.False(inventory.HasValidArguments(
            new[] { "INVENTORY", "EXTRA" }, out _));
    }
}