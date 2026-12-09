namespace AdventureGame;

public class UseCommand : ICommand
{
    public string Verb => ICommand.USE;

    public static bool TryParseArguments(string arguments,
        out string itemName, out string? targetName)
    {
        itemName = "";
        targetName = null;

        string[] words = arguments.Split(
            (char[]?)null,
            StringSplitOptions.RemoveEmptyEntries);

        if (words.Length == 0)
        {
            return false;
        }

        int separator = -1;

        for (int i = 0; i < words.Length; i++)
        {
            if (string.Equals(words[i], "ON",
                StringComparison.OrdinalIgnoreCase))
            {
                if (separator != -1)
                {
                    return false;
                }

                separator = i;
            }
        }

        if (separator == -1)
        {
            itemName = string.Join(" ", words);
            return true;
        }

        if (separator == 0 || separator == words.Length - 1)
        {
            return false;
        }

        itemName = string.Join(" ", words, 0, separator);

        targetName = string.Join(" ", words,
            separator + 1, words.Length - separator - 1);

        return true;
    }

    public bool HasValidArguments(string[] words, out string message)
    {
        if (words.Length >= 2)
        {
            string arguments = string.Join(" ", words,
                1, words.Length - 1);

            if (TryParseArguments(arguments, out _, out _))
            {
                message = string.Empty;
                return true;
            }
        }

        message = "Use USE <item name> or USE <item name> ON <target name>.";
        return false;
    }

    public void Execute(Player player, string target)
    {
        if (!TryParseArguments(target, out string itemName,
            out string? targetName))
        {
            Console.WriteLine("Invalid USE arguments.");
            return;
        }

        Item? selectedItem = player.FindItem(itemName);

        if (selectedItem == null)
        {
            Console.WriteLine($"You are not carrying {itemName}.");
            return;
        }

        selectedItem.TryUse(player, targetName, out string message);

        Console.WriteLine(message);
    }

    public string DescribeInterruptedAttempt()
    {
        return "A heavy movement in the darkness interrupts your thoughts.";
    }
}