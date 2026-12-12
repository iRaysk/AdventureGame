# Adventure Game — Requirements Traceability Matrix (RTM)

**Course:** COMP2400 — Object-Oriented Programming  
**Source:** Lesson 00 — Game Design Document (GDD), v1.7.0  
**Scope:** Adventure Game, Lessons 01–10  
**Repository:** https://github.com/iRaysk/AdventureGame  
**Branch:** `main`  
**Verification update:** December 11, 2026

## Verification summary

The repository includes the C# game, xUnit test project, solution, `.gitignore`, and `README.MD` with reproducibility instructions. The final public `main` branch was checked by cloning it into a fresh directory and running the solution commands. The observed result was **74 tests passed, 0 failed**, with successful restore and build. The gameplay was also exercised in separate recordings covering a successful treasure recovery, Grue defeat, Goblin defeat, inventory, doors, mechanisms, Lamp behavior, invalid commands, and voluntary termination.

**Status legend:**

- **VERIFIED:** The implementation is identified and supported by the successful test/build run, a reported manual gameplay demonstration, or direct repository inspection as appropriate. This does not imply every possible edge case was filmed.
- **IMPLEMENTED:** The required behavior and supporting code/tests are identified, but the full range of cases has not been separately confirmed by manual demonstration.
- **PARTIAL:** At least one part of the required evidence or demonstration coverage is still unconfirmed; this is not, by itself, evidence that the game is broken.

The test count documents one observed successful run; it is not a claim that tests were rerun when this RTM was edited. The status of video captions and public/unlisted links is tracked separately under **Submission checks**.

## Functional requirements

| Requirement ID | Status | Implementation and test evidence | Verification notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | `Room.cs`, `Program.cs`, `RoomTests.cs` | Multiple connected rooms are navigable; the Lever can enable an additional connection. |
| AGB-FR-002 | VERIFIED | `Program.ShowRoom`, `LookCommand.cs`, `GoCommand.cs` | LOOK and entering visible rooms display descriptions, exits, and relevant contents. |
| AGB-FR-003 | VERIFIED | `Player.TryMove`, `GoCommand.cs`, `Door.cs`, `PlayerTests.cs`, `DoorTests.cs` | GO traverses available exits; a closed door blocks movement until opened. |
| AGB-FR-004 | VERIFIED | `Player.TryMove`, `PlayerTests.cs`, `DoorTests.cs`, `GoblinTests.cs` | Unsupported, unavailable, locked, and guarded movement attempts receive appropriate outcomes without moving the player. |
| AGB-FR-005 | VERIFIED | `Program.HasLight`, `Program.ShowRoom`, `Lamp.cs`, `DarknessTests.cs`, `LampTests.cs` | Unlit Archive conceals its contents; an active Lamp enables inspection. Dropped active Lamp behavior is supported by the tests and Lamp demonstration. |
| AGB-FR-006 | VERIFIED | `Program.IsGrueAttack`, `Program.Main`, `DarknessTests.cs`, `LampTests.cs` | Grue defeat was demonstrated; safe Lamp activation, return by the entry exit, and QUIT are documented exceptions. Not every darkness edge case was filmed. |
| AGB-FR-007 | VERIFIED | `Lamp.cs`, `UseCommand.cs`, `Program.HasLight`, `LampTests.cs` | USE toggles a carried Lamp; the active Lamp illuminates its current room, with switch state preserved by item transfers. |
| AGB-FR-008 | VERIFIED | `Room.Items`, `Room.PlaceItem`, `RoomTests.cs`, `InventoryTests.cs` | Rooms can contain multiple collectible items, as demonstrated in Gallery. |
| AGB-FR-009 | VERIFIED | `Player.TryTake`, `TakeCommand.cs`, `InventoryTests.cs` | TAKE transfers a collectible item from its room into the player's inventory. |
| AGB-FR-010 | VERIFIED | `Player.Inventory`, `Program.ShowInventory`, `InventoryCommand.cs`, `InventoryTests.cs` | INVENTORY displays multiple carried items. |
| AGB-FR-011 | VERIFIED | `Player.TryDrop`, `DropCommand.cs`, `InventoryTests.cs` | DROP transfers an item back to the current room; a dropped item can be collected again. |
| AGB-FR-012 | VERIFIED | `Item.TryUse`, `UseCommand.cs`, `Lamp.cs`, `Potion.cs`, `Weapon.cs`, `ItemUseTests.cs` | USE dispatches to the behavior of a carried item; use of Lamp, Potion, and Weapon was demonstrated. |
| AGB-FR-013 | VERIFIED | `Lamp.cs`, `Potion.cs`, `Weapon.cs`, `Player.cs`, `ItemUseTests.cs` | Lamp toggles illumination; Potion heals only when needed; targeted Weapon use removes the named Goblin. Invalid-target cases are represented in command/item-use handling. |
| AGB-FR-014 | VERIFIED | `Program.cs`, `Door.cs`, `TreasureChest.cs`, `DoorTests.cs`, `TreasureChestTests.cs` | Initial objects include locked Iron Door, locked Treasure Chest, and an **unlocked but closed Wooden Door** from Workshop to Inner Hall. The Wooden Door is present in the final published code. |
| AGB-FR-015 | VERIFIED | `Door.TryOpen`, `TreasureChest.TryOpen`, `Player.Carries`, `DoorTests.cs`, `TreasureChestTests.cs` | Iron Key and Chest Key are distinct compatible keys; correct keys permit opening and are not consumed. |
| AGB-FR-016 | VERIFIED | `IOpenable.cs`, `OpenCommand.cs`, `Door.cs`, `TreasureChest.cs`, `DoorTests.cs`, `TreasureChestTests.cs` | Doors and the Treasure Chest implement OPEN behavior; unlocked and repeat-open scenarios are handled. |
| AGB-FR-017 | VERIFIED | `IInteractable.cs`, `InteractCommand.cs`, `Lever.cs`, `Room.cs`, `LeverTests.cs`, `InteractableTests.cs` | INTERACT LEVER enables a passage; repeating the interaction leaves it enabled. |
| AGB-FR-018 | IMPLEMENTED | `Room.Goblins`, `Room.PlaceGoblin`, `Room.FindGoblin`, `GoblinTests.cs` | Rooms support creature collections; Grue is modeled as a darkness hazard rather than an ordinary room entity. |
| AGB-FR-019 | VERIFIED | `Goblin.cs`, `Program.IsGrueAttack`, `Player.TryMove`, `GoblinTests.cs`, `DarknessTests.cs` | Goblin blocks a designated exit; Grue attacks under the separately defined darkness rules. |
| AGB-FR-020 | VERIFIED | `Goblin.TryBlockPassage`, `Player.ReceiveGoblinAttack`, `Weapon.TryUse`, `GoblinTests.cs`, `ItemUseTests.cs` | The first blocked crossing wounds, the second defeats, and a Weapon can remove the Goblin; both success and defeat paths were demonstrated. |
| AGB-FR-021 | VERIFIED | `TreasureChest.cs`, `Room.PlaceChest`, `Program.cs`, `TreasureChestTests.cs` | A locked Treasure Chest initially contains the designated Treasure. |
| AGB-FR-022 | VERIFIED | `TreasureChest.TryOpen`, `Room.PlaceItem`, `Player.TryTake`, `TreasureChestTests.cs` | Treasure is inaccessible while the Chest is locked; opening it makes Treasure available for TAKE. |
| AGB-FR-023 | VERIFIED | `Program.Main`, `Player.Carries(treasure)`, `TreasureChestTests.cs` | The game ends in victory only when the player obtains the designated Treasure, not merely when the Chest opens. Victory was demonstrated. |
| AGB-FR-024 | VERIFIED | `Player.Defeat`, `Player.IsDefeated`, `Program.Main`, `GoblinTests.cs`, `DarknessTests.cs` | Grue defeat and a second Goblin attack cause terminal defeat; separate defeat runs were recorded. |
| AGB-FR-025 | VERIFIED | `Program.Main`, `Program.IsValidCommand`, `DarknessTests.cs` | QUIT ends the game voluntarily and remains safe in darkness. |

## Game rules

| Requirement ID | Status | Implementation and test evidence | Verification notes |
|---|---|---|---|
| AGB-RULE-001 | IMPLEMENTED | `Room.Items`, `Player.Inventory`, `TreasureChest.ContainedTreasure`, `InventoryTests.cs`, `TreasureChestTests.cs` | The same item instance is transferred between valid locations. Initial unique placement is established by the dungeon setup, not a global registry. |
| AGB-RULE-002 | VERIFIED | `Player.TryTake`, `Player.TryDrop`, `InventoryTests.cs` | TAKE/DROP move items between room and inventory; the transfer was manually demonstrated. |
| AGB-RULE-003 | VERIFIED | `Room.cs`, `Door.cs`, `Lever.cs`, `Weapon.cs`, `InventoryTests.cs`, `DoorTests.cs`, `LeverTests.cs`, `GoblinTests.cs` | Collected/dropped items, unlocked doors, activated passages, and defeated Goblins have persistent states in their respective game session. |
| AGB-RULE-004 | IMPLEMENTED | `Item.TryUse`, `Weapon.cs`, `Potion.cs`, `Lamp.cs`, `Room.FindOpenable`, `Player.TryTake`, `ItemUseTests.cs` | Unsupported actions and targets are rejected during normal processing; well-formed unsafe actions in darkness may instead be intercepted by the Grue. |
| AGB-RULE-005 | VERIFIED | `IOpenable.cs`, `IInteractable.cs`, `Item.TryUse`, `Door.cs`, `TreasureChest.cs`, `Lamp.cs`, `Potion.cs`, `Weapon.cs` | Shared interfaces and use methods produce object-specific effects. |

## Non-functional requirements

| Requirement ID | Status | Implementation and test evidence | Verification notes |
|---|---|---|---|
| AGB-NFR-001 | VERIFIED | `Program.Main`, `ICommand.cs`, command classes | The game is playable using a text console. |
| AGB-NFR-002 | VERIFIED | `Program.cs`, command classes, `Player.cs`, `Door.cs`, `TreasureChest.cs`, `Goblin.cs` | Successes, failures, inventory actions, combat, victory, and defeat produce readable feedback. |
| AGB-NFR-003 | VERIFIED | `Program.NormalizeInput`, `Program.IsValidCommand`, `ICommand.HasValidArguments`, `UseCommand.TryParseArguments`, `CommandTests.cs`, `ItemUseTests.cs` | Unknown/malformed input does not unexpectedly crash the game; Grue interruption of well-formed attempts is intentional. |
| AGB-NFR-004 | PARTIAL | GDD §9, `Program.cs`, test project, recorded gameplay demo | Repeatable paths exist for victory, Grue defeat, Goblin defeat, inventory, Lamp, doors, and QUIT. The completed edited video has not been checked against **every** GDD §9 edge-case checklist item, so complete audiovisual coverage is not claimed. |
| AGB-NFR-005 | VERIFIED | `AdventureGame.slnx`, `.gitignore`, `src/AdventureGame`, `tests/AdventureGame.Tests`, `README.MD`, public `main` | A fresh public GitHub clone successfully restored and built the solution, then passed **74/74 xUnit tests (0 failed)**. README includes clone, restore, build, test, run, and publish instructions; the publish command was not separately verified. |
| AGB-NFR-006 | IMPLEMENTED | `ICommand.DescribeInterruptedAttempt`, command classes, `Program.Main`, `DarknessTests.cs` | Grue interruption can give action-sensitive narrative feedback; the exact number of contextual messages is not mandated by the GDD. |

## Final verification checklist

### Repository and build

- [x] Public repository available at https://github.com/iRaysk/AdventureGame.
- [x] Final version available on default `main` branch.
- [x] Solution, game source, test project, `.gitignore`, `README.MD`, and `RTM.MD` included.
- [x] Required initially unlocked, closed Wooden Door included in `Program.cs` (AGB-FR-014).
- [x] An abstract usable-item class exists (`UsableItem.cs`, extending `Item.cs`), alongside interfaces, inheritance, and polymorphism.
- [x] Successful clean clone, `dotnet restore`, and `dotnet build` of the public repository.
- [x] Successful `dotnet test`: **74 passed, 0 failed**.
- [x] `README.MD` contains reproducibility and publish instructions.
- [x] Incremental development history is present in Git on `main`.
- [ ] Optional: independently verify `dotnet publish` output on the final branch.

### Game demonstration

- [x] Successful playthrough ending in Treasure victory recorded.
- [x] Separate Grue defeat and Goblin defeat runs recorded.
- [x] Inventory, Lamp, doors/keys, Lever, Potion, Weapon, Chest, invalid commands, and QUIT exercised while recording.
- [ ] Confirm that the **edited final demo** visibly covers all GDD §9 acceptance cases required for full demonstration credit; some edge cases were not retained due to the video time limit.

### Submission (separate from implementation verification)

- [x] Gameplay Demo recorded and edited.
- [x] Code Walkthrough recorded and edited, including OOP topics and two non-QUIT command lifecycles (`LOOK`, `INVENTORY`).
- [ ] Confirm final Code Walkthrough duration is **10–15 minutes**, webcam is visible, audio is clear, and explanations are not read verbatim.
- [ ] Upload the final Code Walkthrough and confirm both YouTube videos are **Public or Unlisted**, not Private.
- [ ] Add and review **selectable YouTube closed captions (CC)** on **both** videos.
- [ ] Test repository and both video links in an incognito/private browser window.
- [ ] Submit all three links before the course deadline.

---

**Note:** This RTM maps every GDD v1.7.0 functional requirement (AGB-FR-001–025), game rule (AGB-RULE-001–005), and non-functional requirement (AGB-NFR-001–006). A `PARTIAL` verification entry refers to unconfirmed demonstration coverage, not a claim that the underlying implementation is missing. Optional bonus `MAP` functionality is not required by the base GDD or standard capstone rubric.
