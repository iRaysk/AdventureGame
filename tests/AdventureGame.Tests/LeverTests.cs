
using Xunit;
using AdventureGame;
using static AdventureGame.Room;

namespace AdventureGame.Tests;

public class LeverTests
{
    [Fact]
    public void Lever_StartsInactive()
    {
        Room storage = new Room("Storage", "");
        Room workshop = new Room("Workshop", "");

        Lever lever = new Lever("Lever", storage, workshop, NORTH);

        Assert.False(lever.IsActivated);
        Assert.Null(storage.North);
        Assert.Null(workshop.South);
        Assert.Equal("inactive", lever.Status);
    }

    [Fact]
    public void Lever_CreatesReciprocalConnection()
    {
        Room storage = new Room("Storage", "");
        Room workshop = new Room("Workshop", "");

        Lever lever = new Lever("Lever", storage, workshop, NORTH);

        Assert.True(lever.TryInteract(out _));
        Assert.True(lever.IsActivated);
        Assert.Equal("activated", lever.Status);

        Assert.Same(workshop, storage.North);
        Assert.Same(storage, workshop.South);
    }

    [Fact]
    public void Lever_CannotActivateTwice()
    {
        Room storage = new Room("Storage", "");
        Room workshop = new Room("Workshop", "");

        Lever lever = new Lever("Lever", storage, workshop, NORTH);

        Assert.True(lever.TryActivate(out _));
        Assert.False(lever.TryActivate(out _));
        Assert.True(lever.IsActivated);
    }

    [Fact]
    public void Lever_CannotBeCollected()
    {
        Room storage = new Room("Storage", "");
        Room workshop = new Room("Workshop", "");

        Lever lever = new Lever("Lever", storage, workshop, NORTH);

        storage.PlaceInteractable(lever);

        Player player = new Player(storage);

        Assert.False(player.TryTake("Lever", out _));
        Assert.Empty(player.Inventory);
        Assert.Same(lever, storage.FindInteractable("Lever"));
    }

    [Fact]
    public void Lever_AllowsMovementAfterActivation()
    {
        Room storage = new Room("Storage", "");
        Room workshop = new Room("Workshop", "");

        Lever lever = new Lever("Lever", storage, workshop, NORTH);

        Player player = new Player(storage);

        Assert.False(player.TryMove(NORTH, out _));

        lever.TryActivate(out _);

        Assert.True(player.TryMove(NORTH, out _));
        Assert.Same(workshop, player.CurrentRoom);

        Assert.True(player.TryMove(SOUTH, out _));
        Assert.Same(storage, player.CurrentRoom);

        Assert.True(lever.IsActivated);
    }

    [Fact]
    public void Lever_CanBeFoundIgnoringCase()
    {
        Room storage = new Room("Storage", "");
        Room workshop = new Room("Workshop", "");

        Lever lever = new Lever("Lever", storage, workshop, NORTH);

        storage.PlaceInteractable(lever);

        Assert.Same(lever, storage.FindInteractable("LEVER"));
        Assert.Same(lever, storage.FindInteractable("lever"));
    }

    [Fact]
    public void Grue_InterruptsInteractionInDarkness()
    {
        Room archive = new Room("Archive", "", false);
        Player player = new Player(archive);

        string[] command = { "INTERACT", "LEVER" };

        Assert.True(Program.IsValidCommand(command));
        Assert.True(Program.IsGrueAttack(player, command));
    }
}
