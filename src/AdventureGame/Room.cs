namespace AdventureGame;

public class Room
{
    public const string NORTH = "NORTH";
    public const string SOUTH = "SOUTH";
    public const string EAST = "EAST";
    public const string WEST = "WEST";

    public string Name { get; }
    public string Description { get; set; }

    public Room? North { get; private set; }
    public Room? South { get; private set; }
    public Room? East { get; private set; }
    public Room? West { get; private set; }

    public Room(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public Room? GetNeighbor(string direction)
    {
        switch (direction)
        {
            case NORTH: return North;
            case SOUTH: return South;
            case EAST: return East;
            case WEST: return West;
            default: return null;
        }
    }

    public static string GetReciprocalDirection(string direction)
    {
        switch (direction)
        {
            case NORTH: return SOUTH;
            case SOUTH: return NORTH;
            case EAST: return WEST;
            case WEST: return EAST;
            default:
                throw new ArgumentException("Invalid direction.");
        }
    }

    public void Connect(string direction, Room room)
    {
        if (room == null)
            throw new ArgumentNullException(nameof(room));

        if (room == this)
            throw new InvalidOperationException("A room cannot connect to itself.");

        string opposite = GetReciprocalDirection(direction);

        if (GetNeighbor(direction) != null ||
            room.GetNeighbor(opposite) != null)
        {
            throw new InvalidOperationException("Connection already exists.");
        }

        SetNeighbor(direction, room);
        room.SetNeighbor(opposite, this);
    }

    private void SetNeighbor(string direction, Room room)
    {
        switch (direction)
        {
            case NORTH: North = room; break;
            case SOUTH: South = room; break;
            case EAST: East = room; break;
            case WEST: West = room; break;
        }
    }
}