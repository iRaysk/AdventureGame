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

  public bool RemoveGoblin(Goblin goblin)
  {
    return _goblins.Remove(goblin);
  }

  public Room(string name, string description, bool isLit)
  {
    Name = name;
    Description = description;
    IsLit = isLit;
  }

  private readonly List<Item> _items = new List<Item>();
  private readonly Dictionary<string, Door> _doors = new Dictionary<string, Door>();
  private readonly List<Lever> _levers = new List<Lever>();
  public IReadOnlyList<Lever> Levers => _levers.AsReadOnly();
  public IReadOnlyList<Item> Items => _items.AsReadOnly();
  private readonly List<Goblin> _goblins = new List<Goblin>();
  public IReadOnlyList<Goblin> Goblins => _goblins.AsReadOnly();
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
  public void PlaceGoblin(Goblin goblin)
  {
    ArgumentNullException.ThrowIfNull(goblin);

    if (string.IsNullOrWhiteSpace(goblin.Name))
    {
      throw new ArgumentException("A Goblin must have a name.");
    }

    if (FindGoblin(goblin.Name) != null)
    {
      throw new InvalidOperationException(
          "A Goblin with that name already exists in this room.");
    }

    if (GetNeighbor(goblin.GuardedDirection) == null)
    {
      throw new InvalidOperationException(
          "A Goblin must guard an existing exit.");
    }

    foreach (Goblin existing in _goblins)
    {
      if (ReferenceEquals(existing, goblin) ||
          existing.GuardedDirection == goblin.GuardedDirection)
      {
        throw new InvalidOperationException(
            "This exit already has a Goblin guard.");
      }
    }

    _goblins.Add(goblin);
  }

  public Goblin? FindGoblin(string name)
  {
    foreach (Goblin goblin in _goblins)
    {
      if (string.Equals(goblin.Name, name,
          StringComparison.OrdinalIgnoreCase))
      {
        return goblin;
      }
    }

    return null;
  }

  public Goblin? FindGuard(string direction)
  {
    foreach (Goblin goblin in _goblins)
    {
      if (goblin.GuardedDirection == direction)
      {
        return goblin;
      }
    }

    return null;
  }
  public void PlaceLever(Lever lever)
  {
    ArgumentNullException.ThrowIfNull(lever);

    if (string.IsNullOrWhiteSpace(lever.Name))
    {
      throw new ArgumentException("A Lever must have a name.");
    }

    if (FindLever(lever.Name) != null)
    {
      throw new InvalidOperationException(
          "This room already contains a Lever with that name.");
    }

    _levers.Add(lever);
  }

  public Lever? FindLever(string name)
  {
    foreach (Lever lever in _levers)
    {
      if (string.Equals(lever.Name, name,
          StringComparison.OrdinalIgnoreCase))
      {
        return lever;
      }
    }

    return null;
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

  public Door? GetDoor(string direction)
  {
    return _doors.TryGetValue(direction, out Door? door)
        ? door : null;
  }

  public Door? FindDoor(string doorName)
  {
    foreach (Door door in _doors.Values)
    {
      if (string.Equals(door.Name, doorName,
          StringComparison.OrdinalIgnoreCase))
      {
        return door;
      }
    }

    return null;
  }

  public void AttachDoor(string direction, Door door)
  {
    ArgumentNullException.ThrowIfNull(door);

    string opposite = GetReciprocalDirection(direction);

    Room? neighbor = GetNeighbor(direction);

    if (neighbor == null ||
        !ReferenceEquals(neighbor.GetNeighbor(opposite), this))
    {
      throw new InvalidOperationException(
          "Attach a door to an existing reciprocal passage.");
    }

    if (GetDoor(direction) != null ||
        neighbor.GetDoor(opposite) != null)
    {
      throw new InvalidOperationException(
          "This passage already has a door.");
    }

    _doors.Add(direction, door);
    neighbor._doors.Add(opposite, door);
  }
}