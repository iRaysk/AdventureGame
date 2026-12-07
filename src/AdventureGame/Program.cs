using static AdventureGame.Room;

namespace AdventureGame;

public class Program
{
    public const string QUIT = "QUIT";
    public const string LOOK = "LOOK";
    public const string GO = "GO";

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

        Player player = new Player(entrance);

        Console.WriteLine("Adventure Game");
        Console.WriteLine("Commands: GO <direction>, LOOK, QUIT.");

        ShowRoom(player.CurrentRoom);

        while (true)
        {
            Console.Write("> ");

            string input = NormalizeInput(Console.ReadLine());

            if (input.Length == 0)
            {
                Console.WriteLine("Enter GO, LOOK, or QUIT.");
                continue;
            }

            string[] words = input.Split(
                (char[]?)null, StringSplitOptions.RemoveEmptyEntries);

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

                    bool moved = player.TryMove(words[1], out string message);
                    Console.WriteLine(message);

                    if (moved)
                        ShowRoom(player.CurrentRoom);
                    else
                        Console.WriteLine($"You remain in {player.CurrentRoom.Name}.");

                    break;

                default:
                    Console.WriteLine("Unknown command. Use GO, LOOK, or QUIT.");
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
    }
}