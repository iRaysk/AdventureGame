using Xunit;
using AdventureGame;
using static AdventureGame.Room;

namespace AdventureGame.Tests;

public class ItemUseTests
{
    [Fact]
    public void OrdinaryItem_CannotBeUsed()
    {
        Room room = new Room("Gallery", "");
        Player player = new Player(room);

        Item coin = new Item("Old Coin", "");

        room.PlaceItem(coin);
        player.TryTake("Old Coin", out _);

        Assert.False(coin.TryUse(player, null, out _));
        Assert.True(player.Carries(coin));
    }

    [Fact]
    public void Lamp_CanBeUsedThroughItemReference()
    {
        Room room = new Room("Archive", "", false);
        Player player = new Player(room);

        Lamp lamp = new Lamp("Lamp", "");

        room.PlaceItem(lamp);
        player.TryTake("Lamp", out _);

        Item item = lamp;

        Assert.True(item.TryUse(player, null, out _));
        Assert.True(lamp.IsOn);
        Assert.True(Program.HasLight(player));
    }

    [Fact]
    public void Potion_IsNotConsumedWhenHealthy()
    {
        Room room = new Room("Workshop", "");
        Player player = new Player(room);

        Potion potion = new Potion("Potion", "");

        room.PlaceItem(potion);
        player.TryTake("Potion", out _);

        Assert.False(potion.TryUse(player, null, out _));
        Assert.True(player.Carries(potion));
        Assert.Equal(PlayerHealth.Healthy, player.Health);
    }

    [Fact]
    public void Potion_HealsWoundedPlayerAndIsConsumed()
    {
        Room room = new Room("Workshop", "");
        Player player = new Player(room);

        Potion potion = new Potion("Potion", "");

        room.PlaceItem(potion);
        player.TryTake("Potion", out _);

        player.ReceiveGoblinAttack();

        Assert.True(potion.TryUse(player, null, out _));
        Assert.Equal(PlayerHealth.Healthy, player.Health);
        Assert.False(player.Carries(potion));
        Assert.Null(room.FindItem("Potion"));
    }

    [Fact]
    public void Potion_CannotBeUsedWithoutCarryingIt()
    {
        Room room = new Room("Workshop", "");
        Player player = new Player(room);

        Potion potion = new Potion("Potion", "");

        room.PlaceItem(potion);
        player.ReceiveGoblinAttack();

        Assert.False(potion.TryUse(player, null, out _));
        Assert.Equal(PlayerHealth.Wounded, player.Health);
        Assert.Same(potion, room.FindItem("Potion"));
    }

    [Fact]
    public void Weapon_DefeatsGoblinAndUnlocksMovement()
    {
        Room workshop = new Room("Workshop", "");
        Room innerHall = new Room("Inner Hall", "");

        workshop.Connect(EAST, innerHall);

        Goblin goblin = new Goblin("Goblin", EAST);
        workshop.PlaceGoblin(goblin);

        Player player = new Player(workshop);
        Weapon weapon = new Weapon("Weapon", "");

        workshop.PlaceItem(weapon);
        player.TryTake("Weapon", out _);

        Assert.True(weapon.TryUse(player, "Goblin", out _));
        Assert.Null(workshop.FindGoblin("Goblin"));
        Assert.True(player.Carries(weapon));

        Assert.True(player.TryMove(EAST, out _));
        Assert.Same(innerHall, player.CurrentRoom);
    }

    [Fact]
    public void Weapon_DoesNotHealWoundedPlayer()
    {
        Room workshop = new Room("Workshop", "");
        Room innerHall = new Room("Inner Hall", "");

        workshop.Connect(EAST, innerHall);
        workshop.PlaceGoblin(new Goblin("Goblin", EAST));

        Player player = new Player(workshop);
        Weapon weapon = new Weapon("Weapon", "");

        workshop.PlaceItem(weapon);
        player.TryTake("Weapon", out _);

        player.TryMove(EAST, out _);

        Assert.True(weapon.TryUse(player, "Goblin", out _));
        Assert.Equal(PlayerHealth.Wounded, player.Health);
        Assert.True(player.Carries(weapon));
    }

    [Fact]
    public void Weapon_RejectsInvalidTarget()
    {
        Room workshop = new Room("Workshop", "");
        Player player = new Player(workshop);

        Weapon weapon = new Weapon("Weapon", "");

        workshop.PlaceItem(weapon);
        player.TryTake("Weapon", out _);

        Assert.False(weapon.TryUse(player, "Unknown", out _));
        Assert.False(weapon.TryUse(player, null, out _));
        Assert.True(player.Carries(weapon));
    }

    [Fact]
    public void UseCommand_ValidatesArguments()
    {
        UseCommand command = new UseCommand();

        Assert.True(command.HasValidArguments(
            new[] { "USE", "POTION" }, out _));

        Assert.True(command.HasValidArguments(
            new[] { "USE", "WEAPON", "ON", "GOBLIN" }, out _));

        Assert.False(command.HasValidArguments(
            new[] { "USE" }, out _));

        Assert.False(command.HasValidArguments(
            new[] { "USE", "WEAPON", "ON" }, out _));
    }

    [Fact]
    public void Grue_InterruptsWeaponUseInDarkness()
    {
        Room archive = new Room("Archive", "", false);
        Player player = new Player(archive);

        string[] command = { "USE", "WEAPON", "ON", "GOBLIN" };

        Assert.True(Program.IsValidCommand(command));
        Assert.True(Program.IsGrueAttack(player, command));
    }
}