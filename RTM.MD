# Adventure Game — Requirement Traceability Matrix (RTM)

**Source:** Lesson 00 Game Design Document (GDD) v1.7.0.  
**Scope:** Lessons 01–10, as implemented in the course Adventure Game project.  
**Evidence note:** The references below reflect the code and test files discussed during development. `IMPLEMENTED` indicates an identified implementation, not independent verification of the final GitHub branch. Confirm test output and manual demonstrations before changing entries to `VERIFIED`.

**Status legend:** `IMPLEMENTED` = present in the described code, final independent check pending; `PARTIAL` = a required demo or repository check remains, or a requested code change is not yet confirmed.

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | IMPLEMENTED | `Room.cs`, `Program.cs`, `RoomTests.cs` | Six rooms connected by reciprocal exits; lever can create another connection. |
| AGB-FR-002 | IMPLEMENTED | `Program.ShowRoom`, `GoCommand.cs`, `LookCommand.cs` | Shows visible room description, exits, items, doors, mechanisms, Goblins, and Chest. |
| AGB-FR-003 | IMPLEMENTED | `Player.TryMove`, `GoCommand.cs`, `Door.cs`, `PlayerTests.cs`, `DoorTests.cs` | Available exits traversable; closed doors prevent movement. |
| AGB-FR-004 | IMPLEMENTED | `Player.TryMove`, `PlayerTests.cs`, `DoorTests.cs`, `GoblinTests.cs` | Invalid, closed, and guarded movement preserve current room with feedback. |
| AGB-FR-005 | IMPLEMENTED | `Program.HasLight`, `Program.ShowRoom`, `Lamp.cs`, `DarknessTests.cs`, `LampTests.cs` | Darkness conceals room; carried or dropped active Lamp provides local light. |
| AGB-FR-006 | IMPLEMENTED | `Program.IsGrueAttack`, `Program.Main`, `DarknessTests.cs`, `LampTests.cs` | Hazard precedes valid attempts; safe retreat, Lamp activation, and QUIT exceptions. |
| AGB-FR-007 | IMPLEMENTED | `Lamp.cs`, `UseCommand.cs`, `Program.HasLight`, `LampTests.cs` | Lamp requires inventory possession to toggle; state persists across item transfers. |
| AGB-FR-008 | IMPLEMENTED | `Room.Items`, `Room.PlaceItem`, `RoomTests.cs`, `InventoryTests.cs` | Supports zero or multiple Room items. |
| AGB-FR-009 | IMPLEMENTED | `Player.TryTake`, `TakeCommand.cs`, `InventoryTests.cs` | Moves a collectible Item from Room into inventory. |
| AGB-FR-010 | IMPLEMENTED | `Player.Inventory`, `Program.ShowInventory`, `InventoryCommand.cs`, `InventoryTests.cs` | Supports and lists multiple carried items. |
| AGB-FR-011 | IMPLEMENTED | `Player.TryDrop`, `DropCommand.cs`, `InventoryTests.cs` | Moves a carried Item into the current Room. |
| AGB-FR-012 | IMPLEMENTED | `Item.TryUse`, `UseCommand.cs`, `Lamp.cs`, `Potion.cs`, `Weapon.cs`, `ItemUseTests.cs` | USE selects a carried Item and dispatches its behavior. |
| AGB-FR-013 | IMPLEMENTED | `Lamp.cs`, `Potion.cs`, `Weapon.cs`, `Player.cs`, `ItemUseTests.cs` | Different effects, required targets, Potion consumption, and Goblin removal. |
| AGB-FR-014 | IMPLEMENTED | `Door.cs`, `TreasureChest.cs`, `Program.cs`, `DoorTests.cs`, `TreasureChestTests.cs` | Locked Iron Door and Chest; initially unlocked, closed Wooden Door between Workshop and Inner Hall. User reports successful manual command checks; confirm final branch state. |
| AGB-FR-015 | IMPLEMENTED | `Door.TryOpen`, `TreasureChest.TryOpen`, `Player.Carries`, `DoorTests.cs`, `TreasureChestTests.cs` | Exact compatible Key reference required; key remains carried. |
| AGB-FR-016 | IMPLEMENTED | `IOpenable.cs`, `OpenCommand.cs`, `Door.cs`, `TreasureChest.cs`, `DoorTests.cs`, `TreasureChestTests.cs` | Shared OPEN capability; normal opening and repeat attempt handled. |
| AGB-FR-017 | IMPLEMENTED | `IInteractable.cs`, `Lever.cs`, `Room.cs`, `InteractCommand.cs`, `LeverTests.cs`, `InteractableTests.cs` | Lever activates previously missing connection; second attempt has no effect. |
| AGB-FR-018 | IMPLEMENTED | `Room.Goblins`, `Room.PlaceGoblin`, `Room.FindGoblin`, `GoblinTests.cs` | Room tracks creatures; Grue is handled as darkness hazard. |
| AGB-FR-019 | IMPLEMENTED | `Goblin.cs`, `Program.IsGrueAttack`, `Player.TryMove`, `GoblinTests.cs` | Goblin guards a named exit; Grue follows darkness-specific behavior. |
| AGB-FR-020 | IMPLEMENTED | `Goblin.TryBlockPassage`, `Player.ReceiveGoblinAttack`, `Weapon.TryUse`, `GoblinTests.cs`, `ItemUseTests.cs` | First blocked attempt wounds, second defeats; Weapon removes Goblin. |
| AGB-FR-021 | IMPLEMENTED | `TreasureChest.cs`, `Room.PlaceChest`, `Program.cs`, `TreasureChestTests.cs` | Locked Chest starts with contained Treasure reference. |
| AGB-FR-022 | IMPLEMENTED | `TreasureChest.TryOpen`, `Room.PlaceItem`, `Player.TryTake`, `TreasureChestTests.cs` | Treasure inaccessible before successful OPEN, then collectible with TAKE. |
| AGB-FR-023 | IMPLEMENTED | `Program.Main`, `Player.Carries(treasure)`, `TreasureChestTests.cs` | Victory occurs on possession of the designated Treasure instance, not chest opening. |
| AGB-FR-024 | IMPLEMENTED | `Player.Defeat`, `Player.IsDefeated`, `Program.Main`, `GoblinTests.cs`, `DarknessTests.cs` | Grue and second Goblin encounter end the session in defeat. |
| AGB-FR-025 | IMPLEMENTED | `Program.Main`, `Program.IsValidCommand`, `DarknessTests.cs` | QUIT terminates normally and is safe in darkness. |
| AGB-RULE-001 | IMPLEMENTED | `Room.Items`, `Player.Inventory`, `TreasureChest.ContainedTreasure`, `InventoryTests.cs`, `TreasureChestTests.cs` | Same object reference transfers between valid locations; unique initial placement is designer-enforced. |
| AGB-RULE-002 | IMPLEMENTED | `Player.TryTake`, `Player.TryDrop`, `InventoryTests.cs` | Transfer moves original Item between Room and inventory. |
| AGB-RULE-003 | IMPLEMENTED | `Room.cs`, `Door.cs`, `Lever.cs`, `Weapon.cs`, `InventoryTests.cs`, `DoorTests.cs`, `LeverTests.cs`, `GoblinTests.cs` | Door, lever, inventory, and Goblin changes persist. |
| AGB-RULE-004 | IMPLEMENTED | `Item.TryUse`, `Weapon.cs`, `Potion.cs`, `Lamp.cs`, `Room.FindOpenable`, `Player.TryTake`, `ItemUseTests.cs` | Invalid capabilities or targets are rejected through normal command processing. |
| AGB-RULE-005 | IMPLEMENTED | `IOpenable`, `IInteractable`, `Item.TryUse`, `Door.cs`, `TreasureChest.cs`, `Lamp.cs`, `Potion.cs`, `Weapon.cs` | Common actions allow different effects across object types. |
| AGB-NFR-001 | IMPLEMENTED | `Program.Main`, `ICommand.cs`, command classes | Text-based command interface. |
| AGB-NFR-002 | IMPLEMENTED | `Program.cs`, command classes, `Player.cs`, `Door.cs`, `TreasureChest.cs`, `Goblin.cs` | Responses describe normal results, rejections, Grue defeat, and victory. |
| AGB-NFR-003 | IMPLEMENTED | `Program.NormalizeInput`, `Program.IsValidCommand`, `ICommand.HasValidArguments`, `UseCommand.TryParseArguments`, `CommandTests.cs`, `ItemUseTests.cs` | Unknown and malformed input rejected; recognized dark-room attempts may intentionally cause defeat. |
| AGB-NFR-004 | PARTIAL | GDD §9; gameplay/demo recording; `Program.cs`; test project | The user reports successful command and victory/defeat walkthroughs; remaining full GDD §9 edge cases and filmed evidence are not independently verified. |
| AGB-NFR-005 | PARTIAL | `.slnx` solution, `.gitignore`, `src/AdventureGame`, `tests/AdventureGame.Tests`, `README.MD`, GitHub repository | Confirm final main branch is public and performs clean clone, restore, build, test, and run. |
| AGB-NFR-006 | IMPLEMENTED | `ICommand.DescribeInterruptedAttempt`, command classes, `Program.Main`, `DarknessTests.cs` | Context-sensitive Grue narration before terminal defeat. |

## Final verification checklist

- [x] Add the initially unlocked, closed Wooden Door in `Program.cs` (AGB-FR-014); user reports successful gameplay checks.
- [ ] Run `dotnet build` and `dotnet test` on the final branch; record the observed pass count.
- [ ] Manually exercise GDD §9 baseline paths, including separate terminal sessions.
- [ ] Confirm required OOP concepts can be demonstrated in the code walkthrough (including an actual abstract class if discussing abstract classes).
- [ ] Confirm `README.MD` documents a clean clone, restore, build, test, and run.
- [ ] Merge the complete verified lesson history into public default `main`.
- [ ] Record two videos, verify clear audio and camera for walkthrough, correct YouTube CC, and test public/unlisted links in an incognito window.
