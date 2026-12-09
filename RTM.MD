# Requirement Traceability Matrix

| Requirement ID | Status | Evidence | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | Room.cs, RoomTests.cs | Three connected rooms |
| AGB-FR-002 | PARTIAL | Program.ShowRoom | Room descriptions |
| AGB-FR-003 | PARTIAL | Player.TryMove, PlayerTests.cs | Basic movement |
| AGB-FR-004 | PARTIAL | PlayerTests.cs | Invalid movement |
| AGB-NFR-001 | PARTIAL | Program.NormalizeInput | Case-insensitive input |
| AGB-NFR-002 | PARTIAL | Program.cs | Command feedback |
| AGB-NFR-003 | PARTIAL | Program.cs | Input validation |
| AGB-RULE-003 | PARTIAL | PlayerTests.cs | Persistent player location |
| AGB-FR-008 | VERIFIED | Room.cs, InventoryTests.cs | Multiple room items |
| AGB-FR-009 | VERIFIED | Player.TryTake, InventoryTests.cs | Take items |
| AGB-FR-010 | VERIFIED | Player.Inventory, Program.ShowInventory | Multiple item inventory |
| AGB-FR-011 | VERIFIED | Player.TryDrop, InventoryTests.cs | Drop items |
| AGB-RULE-001 | PARTIAL | Room.cs, Player.cs | Item location |
| AGB-RULE-002 | VERIFIED | InventoryTests.cs | Reference identity during transfers |
| AGB-FR-005 | VERIFIED | Program.HasLight, Program.ShowRoom, LampTests.cs | Dynamic room illumination |
| AGB-FR-006 | VERIFIED | Program.IsGrueAttack, DarknessTests.cs, LampTests.cs | Darkness hazard and safe exceptions |
| AGB-FR-007 | VERIFIED | Lamp.cs, UseCommand.cs, LampTests.cs | Lamp activation and persistent state |
| AGB-FR-024 | VERIFIED | Program.cs, Player.cs, GoblinTests.cs | Grue and Goblin defeat terminate gameplay |
| AGB-NFR-006 | PARTIAL | ICommand.cs, Command classes | Context-sensitive Grue narration |
| AGB-FR-014 | PARTIAL | Door.cs, DoorTests.cs | Locked door implemented; chest pending |
| AGB-FR-015 | PARTIAL | Door.TryOpen, DoorTests.cs | Exact key identity and non-consumption |
| AGB-FR-016 | PARTIAL | OpenCommand.cs, DoorTests.cs | Door opening implemented; chest pending |
| AGB-FR-018 | PARTIAL | Room.cs, GoblinTests.cs | Creature placement and lookup |
| AGB-FR-019 | PARTIAL | Goblin.cs, GoblinTests.cs | Goblin guards a designated exit |
| AGB-FR-020 | PARTIAL | Player.cs, GoblinTests.cs | Wounding and fatal encounters |