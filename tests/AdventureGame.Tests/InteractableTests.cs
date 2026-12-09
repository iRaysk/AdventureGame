
using Xunit;
using AdventureGame;

namespace AdventureGame.Tests;

public class InteractableTests
{
    private sealed class TestMechanism : IInteractable
    {
        public string Name => "Test Mechanism";

        public bool Used { get; private set; }

        public string Status => Used ? "used" : "unused";

        public bool TryInteract(out string message)
        {
            Used = true;
            message = "Mechanism used.";
            return true;
        }
    }

    [Fact]
    public void Room_HandlesDifferentInteractiveObjects()
    {
        Room storage = new Room("Storage", "");
        Room workshop = new Room("Workshop", "");

        Lever lever = new Lever(
            "Lever", storage, workshop, Room.NORTH);

        TestMechanism mechanism = new TestMechanism();

        storage.PlaceInteractable(lever);
        storage.PlaceInteractable(mechanism);

        Assert.Equal(2, storage.Interactables.Count);

        Assert.Same(lever, storage.FindInteractable("LEVER"));
        Assert.Same(mechanism,
            storage.FindInteractable("test mechanism"));

        IInteractable? selected = storage.FindInteractable("Lever");

        Assert.NotNull(selected);
        Assert.True(selected.TryInteract(out _));
        Assert.Equal("activated", selected.Status);

        Assert.Same(workshop, storage.North);

        IInteractable? second =
            storage.FindInteractable("Test Mechanism");

        Assert.NotNull(second);
        Assert.True(second.TryInteract(out _));
        Assert.True(mechanism.Used);
        Assert.Equal("used", second.Status);
    }
}
