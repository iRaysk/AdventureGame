namespace AdventureGame;

public class Room
{
  public const string NORTH = "NORTH";
  public const string SOUTH = "SOUTH";
  public const string EAST = "EAST";
  public const string WEST = "WEST";

  public string Name { get; }
  public string Description { get; set; }
  public bool IsLit { get; }
  public Room? North { get; private set; }
  public Room? South { get; private set; }
  public Room? East { get; private set; }
  public Room? West { get; private set; }

  public Room(string name, string description)
      : this(name, description, true)
  {
  }

  public Room(string name, string description, bool isLit)
  {
    Name = name;
    Description = description;
    IsLit = isLit;
  }

  private readonly List<Item> _items = new List<Item>();
  public IReadOnlyList<Item> Items => _items.AsReadOnly();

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
  public void PlaceItem(Item item)
  {
    ArgumentNullException.ThrowIfNull(item);

    if (_items.Exists(current => ReferenceEquals(current, item)))
    {
      throw new InvalidOperationException("This room already contains the item.");
    }

    _items.Add(item);
  }

  public void RemoveItem(Item item)
  {
    ArgumentNullException.ThrowIfNull(item);

    int index = _items.FindIndex(current => ReferenceEquals(current, item));

    if (index < 0)
    {
      throw new InvalidOperationException("This room does not contain the item.");
    }

    _items.RemoveAt(index);
  }

  public Item? FindItem(string itemName)
  {
    return _items.Find(item =>
        string.Equals(item.Name, itemName, StringComparison.OrdinalIgnoreCase));
  }
}