namespace AdventureGame;

public class Weapon : UsableItem
{
    public Weapon(string name, string description)
        : base(name, description)
    {
    }

    public override bool TryUse(Player player, string? target,
        out string message)
    {
        ArgumentNullException.ThrowIfNull(player);

        if (!player.Carries(this))
        {
            message = $"You must carry the {Name} to use it.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(target))
        {
            message = "Specify a Goblin: USE <weapon name> ON <goblin name>.";
            return false;
        }

        Goblin? goblin = player.CurrentRoom.FindGoblin(target);

        if (goblin != null && player.CurrentRoom.RemoveGoblin(goblin))
        {
            message = $"You strike the {goblin.Name} with the {Name}. The {goblin.Name} is defeated.";
            return true;
        }

        message = "There is no matching Goblin here. Nothing happens.";
        return false;
    }
}