using static AdventureGame.Room;

namespace AdventureGame;

public class Program
{
    public const string QUIT = "QUIT";
    public const string LOOK = "LOOK";
    public const string GO = "GO";
    public const string TAKE = "TAKE";
    public const string DROP = "DROP";
    public const string INVENTORY = "INVENTORY";

    public static void Main()
    {
        Room entrance = new Room("Entrance",
            "A dry stone chamber with daylight spilling through the doorway.");

        Room gallery = new Room("Gallery",
            "A long gallery lined with faded banners.");

        Room archive = new Room("Archive",
            "An archive whose shelves hold dust-covered chronicles.");

        entrance.Connect(EAST, gallery);
        gallery.Connect(NORTH, archive);

        Item coin = new Item("Old Coin",
            "A tarnished coin stamped with a forgotten crest.");

        Item ring = new Item("Copper Ring",
            "A simple copper ring.");

        Item token = new Item("Brass Token",
            "A square brass token etched with a small tower.");

        gallery.PlaceItem(coin);
        gallery.PlaceItem(ring);
        archive.PlaceItem(token);

        Player player = new Player(entrance);

        Console.WriteLine("Adventure Game - Inventory Lab");
        Console.WriteLine("Commands: GO <direction>, LOOK, TAKE <item name>, DROP <item name>, INVENTORY, QUIT.");

        ShowRoom(player.CurrentRoom);

        while (true)
        {
            Console.Write("> ");

            string input = NormalizeInput(Console.ReadLine());

            if (input == "")
            {
                Console.WriteLine("Enter GO, LOOK, TAKE, DROP, INVENTORY, or QUIT.");
                continue;
            }

            string[] words = input.Split(
                (char[]?)null,
                StringSplitOptions.RemoveEmptyEntries);

            string command = words[0];

            switch (command)
            {
                case QUIT:
                    if (words.Length != 1)
                    {
                        Console.WriteLine("QUIT takes no arguments.");
                        break;
                    }

                    Console.WriteLine("You leave the dungeon.");
                    return;

                case LOOK:
                    if (words.Length != 1)
                    {
                        Console.WriteLine("LOOK takes no arguments.");
                        break;
                    }

                    ShowRoom(player.CurrentRoom);
                    break;

                case GO:
                    if (words.Length != 2)
                    {
                        Console.WriteLine("Use GO followed by a direction.");
                        break;
                    }

                    bool moved = player.TryMove(words[1], out string moveMessage);

                    Console.WriteLine(moveMessage);

                    if (moved)
                    {
                        ShowRoom(player.CurrentRoom);
                    }
                    else
                    {
                        Console.WriteLine($"You remain in {player.CurrentRoom.Name}.");
                    }

                    break;

                case TAKE:
                    if (words.Length < 2)
                    {
                        Console.WriteLine("Use TAKE followed by an item name.");
                        break;
                    }

                    string takeName = string.Join(" ", words, 1, words.Length - 1);

                    player.TryTake(takeName, out string takeMessage);
                    Console.WriteLine(takeMessage);
                    break;

                case DROP:
                    if (words.Length < 2)
                    {
                        Console.WriteLine("Use DROP followed by an item name.");
                        break;
                    }

                    string dropName = string.Join(" ", words, 1, words.Length - 1);

                    player.TryDrop(dropName, out string dropMessage);
                    Console.WriteLine(dropMessage);
                    break;

                case INVENTORY:
                    if (words.Length != 1)
                    {
                        Console.WriteLine("INVENTORY takes no arguments.");
                        break;
                    }

                    ShowInventory(player);
                    break;

                default:
                    Console.WriteLine("Unknown command. Use GO, LOOK, TAKE, DROP, INVENTORY, or QUIT.");
                    break;
            }
        }
    }

    public static string NormalizeInput(string? input)
    {
        return input?.Trim().ToUpperInvariant() ?? QUIT;
    }

    public static void ShowRoom(Room room)
    {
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
            Console.WriteLine($"  - {item.Name}: {item.Description}");
        }
    }
}