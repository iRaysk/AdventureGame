namespace AdventureGame;

public abstract class UsableItem : Item
{
    protected UsableItem(string name, string description)
        : base(name, description)
    {
    }

    public abstract override bool TryUse(
        Player player, string? target, out string message);
}