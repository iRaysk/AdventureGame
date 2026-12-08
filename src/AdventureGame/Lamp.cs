namespace AdventureGame;

public class Lamp : Item
{
  public bool IsOn { get; private set; }

  public Lamp(string name, string description)
      : base(name, description)
  {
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