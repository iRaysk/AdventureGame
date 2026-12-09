namespace AdventureGame;

public class Lamp : UsableItem
{
    public bool IsOn { get; private set; }

    public Lamp(string name, string description)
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

        if (target != null)
        {
            message = "The Lamp does not accept a target.";
            return false;
        }

        message = Toggle(player);
        return true;
    }

    public string Toggle(Player player)
    {
        IsOn = !IsOn;

        if (IsOn)
        {
            return "The Lamp is now on.";
        }

        if (Program.HasLight(player))
        {
            return "The Lamp is now off.";
        }

        return "The Lamp is now off." +
            Environment.NewLine + "The room falls dark.";
    }
}