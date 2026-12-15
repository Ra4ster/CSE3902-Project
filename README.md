# CSE3902 Project: Interactive Systems

Designed around Agile principles and hierarchical interfaces.

<div align="center">
<img alt="Screenshot of room with Stalfos" src="Documentation/Screenshot.png" width="750" />
</div>

> Group 5, AU2026 @ OSU

### Authors:

- Ayush Saggar (saggar.9@osu.edu) - [Podzied](https://github.com/Podzied)
- Baowen Liu (liu.11884@osu.edu) - [PowerSixxx](https://github.com/PowerSixxx)
- Ethan Singh (singh.2164@osu.edu) - [ethansingh123](https://github.com/ethansingh123)
- Jack Rose (rose.1775@osu.edu) - [Ra4ster](https://github.com/ra4ster)
- Tyler Brown (brown.9452@osu.edu) - [Brownt13487](https://github.com/Brownt13487)

---

## Project Description

This project is a 2D dungeon exploration game framework built in C# using MonoGame. Designed around Agile software development principles, it mimics the mechanics of the original NES Legend of Zelda. The current iteration features a modular entity-component design, a state-machine-driven player character (Link), and extensible interfaces for blocks, enemies, items, and projectiles.

The dungeon is loaded from JSON room files in `Byte/Content/Rooms` (nothing about the layout is hard coded), Link collides with walls, enemies, items and doors, and walking into a door takes you to the next room. The room file format is written up in [DESIGN.md](DESIGN.md#1-core-loop-and-level-loading-bytecore).

## Running it

You need the .NET 10 SDK. From the repo root:

```
dotnet run --project Byte
```

The headless collision checks run the same way:

```
dotnet run --project Tests/CollisionChecks
```

## Controls

### Gameplay

| Action                      | Key                                  |
| --------------------------- | ------------------------------------ |
| Move                        | `W` `A` `S` `D` or arrow keys        |
| Sword attack                | `Z` or `N`                           |
| Use equipped item           | `B`                                  |
| Open inventory              | `I`                                  |
| Open sealed or locked door  | `Enter` (while standing at the door) |
| Cast spells (once unlocked) | `1` - `4`                            |
| Change room                 | Walk into a door                     |

### System

| Action                                       | Key |
| -------------------------------------------- | --- |
| Pause / resume                               | `P` |
| Toggle music                                 | `M` |
| Reset game (full reload from the room files) | `R` |
| Quit                                         | `Q` |

### Debug

| Action                | Key       | Notes                                |
| --------------------- | --------- | ------------------------------------ |
| Take damage           | `E`       |                                      |
| Toggle hitbox overlay | `H`       | See colors below                     |
| Previous / next room  | `[` / `]` | Skips doors, so use for testing only |

Hitbox colors: red is Link, yellow is the sword, green is a wall, light green is floor, orange is an enemy, magenta is an item, blue is a door.

## Features

<div align="center">
<img alt="Screenshot of inventory with maps" src="Documentation/Inventory.png" width="750" />
</div>

### Dungeon

- A Level 1 dungeon of about 20 rooms, loaded from JSON files, with nothing hard-coded
- Scrolling room-to-room transitions, plus fades for stairs and teleports
- Several door types: open, locked (needs a key), sealed (opened by hand), and hidden walls that bombs can blow open
- Secret rooms and a basement reached by stairs
- Block tiles for walls, statues and water, plus walkable floor tiles

### Combat

- Sword attack with a hitbox, hit flashes and knockback
- Equippable secondary items: boomerang, bombs and bow (arrows cost rupees)
- Brief invincibility after taking damage, and a low-health warning beep
- Enemy spawn and death animations

### Enemies

- Stalfos, Keese, Gel, Goriya (throws boomerangs), Wallmaster and Blade Trap
- Aquamentus boss that fires spreads of fireballs
- Each enemy type has its own movement: patrols, waiting patrols, random wandering, or trap charges

### Items and Inventory

- Pickups: rupees, hearts, keys, bombs, bow, boomerang, map, compass and the Triforce
- HUD with hearts, rupee, key and bomb counters, equipped item slots and a minimap
- Inventory screen that slides down to show your items and a map of explored rooms
- The map item reveals the dungeon layout on the minimap, and the compass marks the Triforce room

### Secret Spells

- Four spells, unlocked by entering secret arrow-key codes
- Red fires a ring of fireballs, blue grants temporary invulnerability, green sets a teleport marker you can return to, and yellow raises a temporary wall

### Game Flow

- Pause menu, game over screen with retry or quit, and a win screen when you reach the Triforce
- Full reset at any time

### Audio

- Dungeon theme music and sound effects for combat, pickups, doors and spells
- Music mute toggle

### Developer Tools

- Hitbox overlay
- Previous/next room hotkeys for quick testing

**Spells**
Unlock Spells:
<details>
  <summary>Spoilers!</summary>
  Red = Up, Left, Down, Right, Left
Green = Down, Down, Up, Up, Right,
Yellow = Left, Right, Left, Right, Up,
Blue = Right, Up, Right, Down, Down
</details>

Use Spells:
Once spells are unlocked, you can use the number keys to utilize them.
Red: 1
Blue: 2
Green: 3
Yellow: 4

## Documents

- [Requirements](REQUIREMENTS.md)
- [Design document](DESIGN.md): how each component works and which design patterns it uses
- [Sprint 2 reflection](SPRINT2REFLECTION.md)
- [Sprint 3 reflection](SPRINT3REFLECTION.md)
- [Sprint 4 reflection](SPRINT4REFLECTION.md)
- [Sprint 5 reflection](SPRINT5REFLECTION.md)
- [Link collision behavior and checks](Documentation/LinkCollisions.md)
- [Code review transcript](Documentation/ClaudeAnalysis.md): the Sprint 2 code analysis deliverable

## Tools & Processes Used

1. **Performance Profiling (dotnet-trace & Speedscope):** We recorded traces of the game loop with `dotnet-trace` and opened them in Speedscope to see where `Update()` and `Draw()` spend their time. The trace is `Documentation/Byte.speedscope.json`.
2. **Visual Studio Diagnostic Tools:** Heap, memory and CPU/GPU usage from the built-in diagnostics in Visual Studio Community.
3. **Code review:** Each PR gets one reviewer before merge. Code analysis is also done as a chat review, transcript in `Documentation/ClaudeAnalysis`.
4. **Collision checks:** `Tests/CollisionChecks` is a small console program that runs Link into blocks, enemies, items and doors without a window and fails loudly if a rule breaks.

---

> Access CSE3902 resources [here](https://jholewinski.github.io/cse3902/index.html)!
