
using static AdventureGame.Room;
using static AdventureGame.ICommand;

namespace AdventureGame;

public class Program
{
    public const string QUIT = "QUIT";

    private static readonly IReadOnlyList<ICommand> commands = new ICommand[]
    {
        new GoCommand(),
        new LookCommand(),
        new TakeCommand(),
        new DropCommand(),
        new InventoryCommand(),
        new UseCommand(),
        new OpenCommand(),
        new InteractCommand()
    };

    private static void ShowDoor(Room room, string direction)
    {
        Door? door = room.GetDoor(direction);

        if (door == null)
        {
            return;
        }

        string state;

        if (door.IsOpen)
        {
            state = "open";
        }
        else if (door.IsLocked)
        {
            state = "locked";
        }
        else
        {
            state = "closed";
        }

        Console.WriteLine($"{direction} door: {door.Name} ({state})");
    }

    public static bool HasLight(Player player)
    {
        Room room = player.CurrentRoom;

        if (room.IsLit)
        {
            return true;
        }

        foreach (Item item in player.Inventory)
        {
            if (item is Lamp lamp && lamp.IsOn)
            {
                return true;
            }
        }

        foreach (Item item in room.Items)
        {
            if (item is Lamp lamp && lamp.IsOn)
            {
                return true;
            }
        }

        return false;
    }

    public static void Main()
    {
        Room entrance = new Room("Entrance",
            "A dry stone chamber with daylight spilling through the doorway.");

        Room gallery = new Room("Gallery",
            "A long gallery lined with faded banners.");

        Room archive = new Room("Archive",
            "An archive whose shelves hold dust-covered chronicles.", false);

        Room storage = new Room("Storage",
            "A small storage room filled with wooden crates.");

        Room workshop = new Room("Workshop",
            "A quiet workshop lined with tools and benches.");

        Room innerHall = new Room("Inner Hall",
            "A quiet hall beyond the workshop.");

        entrance.Connect(EAST, gallery);
        gallery.Connect(NORTH, archive);
        gallery.Connect(EAST, storage);
        workshop.Connect(EAST, innerHall);

        Door woodenDoor = new Door("Wooden Door");
        workshop.AttachDoor(EAST, woodenDoor);

        Item coin = new Item("Old Coin",
            "A tarnished coin stamped with a forgotten crest.");

        Item ring = new Item("Copper Ring",
            "A simple copper ring.");

        Item token = new Item("Brass Token",
            "A square brass token etched with a small tower.");

        Lamp lamp = new Lamp("Lamp",
            "A sturdy oil lamp with a metal switch.");

        Item ironKey = new Item("Iron Key",
            "An old iron key.");

        Weapon weapon = new Weapon("Weapon",
            "A balanced sword suited to fighting a Goblin.");

        Potion potion = new Potion("Potion",
            "A small vial of restorative medicine.");

        Door ironDoor = new Door("Iron Door", ironKey);

        gallery.AttachDoor(EAST, ironDoor);

        Lever lever = new Lever("Lever", storage, workshop, NORTH);

        storage.PlaceInteractable(lever);

        Goblin goblin = new Goblin("Goblin", EAST);

        workshop.PlaceGoblin(goblin);

        gallery.PlaceItem(coin);
        gallery.PlaceItem(ring);
        gallery.PlaceItem(lamp);

        archive.PlaceItem(token);
        archive.PlaceItem(ironKey);

        storage.PlaceItem(weapon);
        workshop.PlaceItem(potion);

        Item chestKey = new Item("Chest Key",
            "A small brass key with a carved handle.");

        Item treasure = new Item("Treasure",
            "An ornate golden relic worth the journey.");

        TreasureChest chest = new TreasureChest(
            "Treasure Chest", chestKey, treasure);

        innerHall.PlaceItem(chestKey);
        innerHall.PlaceChest(chest);

        Player player = new Player(entrance);

        Console.WriteLine("Adventure Game - Treasure and Victory");
        Console.WriteLine("Commands: GO <direction>, LOOK, TAKE <item name>, DROP <item name>, INVENTORY, USE <item name>, USE <weapon name> ON <target name>, OPEN <object name>, INTERACT <object name>, QUIT.");

        ShowRoom(player);

        while (true)
        {
            Console.Write("> ");

            string input = NormalizeInput(Console.ReadLine());

            if (input == "")
            {
                Console.WriteLine(
                    "Enter GO, LOOK, TAKE, DROP, INVENTORY, USE, OPEN, INTERACT, or QUIT.");
                continue;
            }

            string[] words = input.Split(
                (char[]?)null,
                StringSplitOptions.RemoveEmptyEntries);

            string verb = words[0];

            if (verb == QUIT)
            {
                if (words.Length != 1)
                {
                    Console.WriteLine("QUIT takes no arguments.");
                    continue;
                }

                Console.WriteLine("You leave the dungeon.");
                return;
            }

            ICommand? selected = FindCommand(verb);

            if (selected == null)
            {
                Console.WriteLine(
                    "Unknown command. Use GO, LOOK, TAKE, DROP, INVENTORY, USE, OPEN, INTERACT, or QUIT.");
                continue;
            }

            if (!selected.HasValidArguments(words, out string message))
            {
                Console.WriteLine(message);
                continue;
            }

            string target = words.Length > 1
                ? string.Join(" ", words, 1, words.Length - 1)
                : "";

            if (IsGrueAttack(player, words))
            {
                Console.WriteLine(selected.DescribeInterruptedAttempt());
                Console.WriteLine(
                    "A Grue devours you. You have been defeated.");

                player.Defeat();
                return;
            }

            selected.Execute(player, target);

            if (player.IsDefeated)
            {
                return;
            }

            if (player.Carries(treasure))
            {
                Console.WriteLine(
                    "You recovered the Treasure. Victory!");
                return;
            }
        }
    }

    private static ICommand? FindCommand(string verb)
    {
        foreach (ICommand candidate in commands)
        {
            if (candidate.Verb == verb)
            {
                return candidate;
            }
        }

        return null;
    }

    public static bool IsValidCommand(string[] words)
    {
        if (words.Length == 0)
        {
            return false;
        }

        if (words[0] == QUIT)
        {
            return words.Length == 1;
        }

        ICommand? selected = FindCommand(words[0]);

        if (selected == null)
        {
            return false;
        }

        return selected.HasValidArguments(words, out _);
    }

    public static bool IsGrueAttack(Player player, string[] words)
    {
        if (HasLight(player))
        {
            return false;
        }

        if (words[0] == QUIT)
        {
            return false;
        }

        if (words[0] == GO && words.Length == 2 &&
            words[1] == player.ReturnDirection &&
            player.CurrentRoom.GetNeighbor(words[1]) != null)
        {
            return false;
        }

        if (words[0] == USE && words.Length >= 2)
        {
            string target = string.Join(" ", words,
                1, words.Length - 1);

            if (UseCommand.TryParseArguments(target,
                out string itemName, out string? targetName) &&
                targetName == null &&
                player.FindItem(itemName) is Lamp lamp &&
                !lamp.IsOn)
            {
                return false;
            }
        }

        return true;
    }

    public static string NormalizeInput(string? input)
    {
        return input?.Trim().ToUpperInvariant() ?? QUIT;
    }

    public static void ShowRoom(Player player)
    {
        if (!HasLight(player))
        {
            Console.WriteLine(
                "It is dark. You cannot see the room or its contents.");
            return;
        }

        Room room = player.CurrentRoom;

        Console.WriteLine($"{room.Name}: {room.Description}");

        Console.WriteLine($"NORTH: {room.North?.Name ?? "(none)"}");
        Console.WriteLine($"SOUTH: {room.South?.Name ?? "(none)"}");
        Console.WriteLine($"EAST: {room.East?.Name ?? "(none)"}");
        Console.WriteLine($"WEST: {room.West?.Name ?? "(none)"}");

        if (room.Items.Count == 0)
        {
            Console.WriteLine("Items: (none)");
        }
        else
        {
            Console.Write("Items: ");

            for (int i = 0; i < room.Items.Count; i++)
            {
                Console.Write(room.Items[i].Name);

                if (i < room.Items.Count - 1)
                {
                    Console.Write(", ");
                }
            }

            Console.WriteLine();
        }

        ShowDoor(room, NORTH);
        ShowDoor(room, SOUTH);
        ShowDoor(room, EAST);
        ShowDoor(room, WEST);

        foreach (IInteractable interactable in room.Interactables)
        {
            Console.WriteLine(
                $"Mechanism: {interactable.Name} ({interactable.Status})");
        }

        foreach (Goblin goblin in room.Goblins)
        {
            Console.WriteLine(
                $"Creature: {goblin.Name} (guarding {goblin.GuardedDirection})");
        }

        if (room.Chest != null)
        {
            TreasureChest chest = room.Chest;

            string state;

            if (chest.IsOpen)
            {
                state = "open";
            }
            else if (chest.IsLocked)
            {
                state = "locked";
            }
            else
            {
                state = "closed";
            }

            Console.WriteLine(
                $"Container: {chest.Name} ({state})");
        }
    }

    public static void ShowInventory(Player player)
    {
        if (player.Inventory.Count == 0)
        {
            Console.WriteLine("Inventory: (empty)");
            return;
        }

        Console.WriteLine("Inventory:");

        foreach (Item item in player.Inventory)
        {
            Console.WriteLine(
                $"  - {item.Name}: {item.Description}");
        }
    }
}