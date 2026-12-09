# Adventure Game

A text-based dungeon adventure written in C# for **COMP2400 — Object-Oriented Programming**. This project was built incrementally across Lessons 01–10. The player explores interconnected rooms, collects items, solves obstacles, survives darkness and a Goblin, and wins by collecting the Treasure.

## Requirements

- **.NET SDK 10.0** (the projects target `net10.0`). Check your installation with `dotnet --version`.
- **Git** to clone the repository.
- A terminal such as PowerShell, Command Prompt, or a terminal in VS Code.

## Clone, restore, build, test, and run

Open a terminal in a directory where you want to download the project:

```powershell
git clone https://github.com/iRaysk/AdventureGame.git
cd AdventureGame
dotnet restore AdventureGame.slnx
dotnet build AdventureGame.slnx --no-restore
dotnet test AdventureGame.slnx --no-build
dotnet run --project src/AdventureGame
```

All commands should be run from the repository root, where `AdventureGame.slnx` is located. `dotnet test` runs the xUnit tests. The game accepts text commands at the `>` prompt.

To produce a release build of the executable project:

```powershell
dotnet publish src/AdventureGame/AdventureGame.csproj -c Release -o publish
dotnet publish/AdventureGame.dll
```

The second command runs the published game using the .NET runtime; no separate hosting service is needed for this console application.

## Gameplay commands

| Command | Description |
| --- | --- |
| `GO NORTH`, `GO SOUTH`, `GO EAST`, `GO WEST` | Attempt to move through a room exit. |
| `LOOK` | Examine the current room when there is enough light. |
| `TAKE <item name>` | Collect an item from the current room. |
| `DROP <item name>` | Leave a carried item in the current room. |
| `INVENTORY` | List carried items. |
| `USE <item name>` | Use a carried item, such as `LAMP` or `POTION`. |
| `USE <weapon name> ON <target name>` | Use a weapon against a target, such as `USE WEAPON ON GOBLIN`. |
| `OPEN <object name>` | Attempt to open a door or chest. |
| `INTERACT <object name>` | Interact with a mechanism, such as `INTERACT LEVER`. |
| `QUIT` | End the game voluntarily. |

Commands are case-insensitive. Item and object names may contain spaces (for example, `OPEN TREASURE CHEST`). Invalid commands give feedback rather than unexpectedly terminating the game.

## Main gameplay features

- **Exploration:** reciprocal room connections, including a passage that becomes available after activating a Lever.
- **Inventory:** items can be taken, dropped, and carried without duplicating the original object.
- **Darkness and Grue:** the Lamp illuminates dark rooms. Unsupported or unsafe attempted actions in unlit darkness can result in defeat; safe return, turning on a carried Lamp, and QUIT are exceptions.
- **Doors and keys:** the Iron Door is locked and requires the Iron Key; the Wooden Door starts closed but unlocked.
- **Goblin:** guards a passage, wounds the player on the first blocked passage attempt, and defeats an already-wounded player on the second. A Weapon can defeat it.
- **Potion:** heals a wounded player and is consumed on successful use.
- **Treasure Chest:** requires its own Chest Key, releases one Treasure into the room, and does not grant victory until the player takes that Treasure.

## Example successful playthrough

Run the game and enter these lines individually. The first attempted movement through the Goblin's guarded exit wounds the player; the Potion then restores health.

```text
GO EAST
TAKE LAMP
USE LAMP
GO NORTH
TAKE IRON KEY
GO SOUTH
OPEN IRON DOOR
GO EAST
TAKE WEAPON
INTERACT LEVER
GO NORTH
TAKE POTION
USE POTION
OPEN WOODEN DOOR
GO EAST
USE POTION
USE WEAPON ON GOBLIN
GO EAST
OPEN TREASURE CHEST
TAKE CHEST KEY
OPEN TREASURE CHEST
TAKE TREASURE
```

The expected final message is: `You recovered the Treasure. Victory!` Separate playthroughs can demonstrate Grue defeat, Goblin defeat, invalid commands, and voluntary QUIT. For full acceptance scenarios, consult Section 9 of the course's Game Design Document.

## Project structure

```text
AdventureGame/
├── AdventureGame.slnx            # .NET solution
├── src/
│   └── AdventureGame/            # Console game and domain classes
├── tests/
│   └── AdventureGame.Tests/      # xUnit automated tests
├── RTM.MD                        # Requirement Traceability Matrix
├── README.MD                     # Project and reproduction instructions
└── .gitignore                    # Excludes build and local artifacts
```

### Object-oriented design

- **Encapsulation:** `Player` owns inventory and health changes; `Room` manages its items, exits, and objects; doors and chests control their own open/locked states.
- **Inheritance:** `Lamp`, `Potion`, and `Weapon` specialize the base `Item` behavior.
- **Interfaces and polymorphism:** `ICommand` defines the command contract; `IOpenable` is implemented by `Door` and `TreasureChest`; `IInteractable` is implemented by `Lever`. `Item.TryUse` is overridden for different item effects.
- **Reference identity:** the designated Treasure object is transferred from Chest to Room to Player, and victory checks that same object reference.

## Development history

The source was implemented incrementally, with lesson checkpoints recorded in Git:

1. Lesson 01 — Dungeon and Player
2. Lesson 02 — Items, Take, Drop, and Inventory
3. Lesson 03 — Darkness and Grue
4. Lesson 04 — Command Refactoring
5. Lesson 05 — Lamp
6. Lesson 06 — Doors, Keys, and Locks
7. Lesson 07 — Levers and World-State
8. Lesson 08 — Goblins
9. Lesson 09 — Potions and Weapons
10. Lesson 10 — Treasure Chests and Victory

See `RTM.MD` for the mapping between the GDD requirements, implementing classes, tests, and verification status. `bin/`, `obj/`, local editor files, and secrets should not be committed.
