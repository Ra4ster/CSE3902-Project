# Requirements of LOZ Game:

## Table of Contents

1.  [Sprint 1](#sprint-1): Introduction
2.  [Sprint 2](#sprint-2): Enemy, Player, Projectiles, Blocks, Items
3.  [Sprint 3](#sprint-3): Collision and Level Framework
4.  [Sprint 4](#sprint-4): _N/A (not not implementing)_

---

## Sprint 1

- [x] Figure out meeting times and dates.
- [x] Assign each job for sprint 2, including one for **pull reviews** and **documentation**.
- [x] Initialize repository using team members' Sprint 0.

## Sprint 2

- Enemies:
  - [x] Load enemy art for the 3 enemies + boss, saving the sprite's bounds.
  - [x] Create a path-based approach to each enemy, allowing them to patrol around; possibly using player-tracking.
  - [x] Create a test case in `Game.cs` for showing all enemies' movement (_no hitboxes, dmg, walls, etc. required_).
  - [x] Implement Aquamentus boss, different from the smaller enemies.
    - [x] Aquamentus spits a spread of three fireballs on a timer.
  - [x] Create an `EnemyFactory` with _ONE_ method, and move the enemy loading logic to `EnemyManager`.
  - [x] `O` / `P` cycle to the previous / next enemy, showing exactly one at a time.
  - [x] Enemy positions, patrol points and wander targets are clamped so the whole sprite stays inside the window.
  - [x] `R` rebuilds every enemy at its starting position and returns to the first enemy.
- Player:
  - [x] Link moves in the four cardinal directions at 200 px/s with `W`/`A`/`S`/`D` or the arrow keys.
  - [x] Movement changes Link's facing direction; vertical input takes priority over horizontal, so Link never moves diagonally (as in the original game).
  - [x] Idle state shows a still frame for the current facing direction (west is the east frame flipped).
  - [x] Walking state plays a two-frame walk animation for each direction.
  - [x] `Z` / `N` plays a four-frame sword attack in the facing direction; Link cannot move until the attack finishes.
  - [x] `1` / `2` / `3` play Link's item-use pose in the facing direction while the item is spawned.
  - [x] `E` damages Link: health drops by one and Link is tinted red, clearing after 0.5 seconds.
  - [x] Each behavior is its own `IPlayerState` class (Idle, MoveUp/Down/Left/Right, Attack, UseItem); `Link` delegates update and draw to its current state.
  - [x] `R` rebuilds Link at the starting position, facing south, idle and undamaged.
- Projectiles:
  - [x] Create an `IProjectile` interface (`Update`, `Draw`, `IsExpired`) shared by every projectile.
  - [x] Create a projectile factory that loads the projectile art from the link sheet (only the factory knows the sheet coordinates).
  - [x] Create a projectile manager that updates and draws every live projectile and removes expired ones.
  - [x] Arrow: flies straight in Link's facing direction and despawns after a set distance or off screen.
  - [x] Bomb: placed in front of Link, plays the explosion animation after a short fuse, then despawns.
  - [x] Boomerang: flies out to its range, returns along the same path, then despawns.
  - [x] Add 1 / 2 / 3 keybindings to use the arrow, bomb and boomerang, with a delay so holding the key doesn't spam.
  - [x] `R` rebuilds the projectile manager so every projectile in flight is cleared.
  - [x] Aquamentus fireball projectile (boss attack).
- Blocks:
  - [x] Load the dungeon tile sheet and save the bounds for each tile.
  - [x] Create the 11 block classes with a block factory and manager (only the factory knows the sheet coordinates).
  - [x] Add t / y keybindings to cycle through the blocks, with a delay so holding the key doesn't skip past blocks.
  - [x] `R` rebuilds the block list so it goes back to the starting block.
- Items:
  - [x] Five pickups: rupee, heart, boomerang, bow and bomb.
  - [x] Rupee, heart and boomerang flash between two color frames once per second; bow and bomb are static, matching the original game.
  - [x] Create every item through an `ItemFactory` (only the factory knows the item sheet coordinates).
  - [x] An `ItemManager` draws one item at a time; `U` / `I` cycle to the previous / next item with a 0.2 second repeat delay.
  - [x] Items are stationary and do not interact with other objects this sprint.
  - [x] Items are usable through the projectile keys: `1` fires the bow's arrow, `2` places a bomb, `3` throws the boomerang.
  - [x] `R` rebuilds the item list and returns to the first item.

## Sprint 3

### Various Sprint 2 Cleanups:

- [x] Enemy cycling with projectiles causes projectiles to disappear along with previous enemy.
- [x] Various enemy classes need implementing
- [x] Enemy factory needs enemy description (_as per functionality check-in_).

### Sprint 3 Goals:

- Rooms:
  - [x] Create a custom Json Serializer for making blocks easier to create (i.e. `"Brick": [1,2]` instead of `{"type": "Brick", "position": {"x": 1, "y": 2}}`).
  - [x] Document the format of a room.json file for future room creation in a `DESIGN.md`.
  - [x] Load room file data through each of the factories.
  - [x] Room-owned lists and manager for the current room.
  - [x] Instantiate at least 3 rooms and a debug room with every block/item in it.
  - [x] Doors in the room file: position, direction, target room, arrival tile.
  - [x] Walking into a door moves Link to the target room.
  - [x] `[` / `]` jump to the previous / next room (debug).
  - [x] Every room has at least one enemy and one item (`Hall` and `Chamber` are still empty).
- Collisions:
  - [x] `ICollidable` + detector that finds overlapping pairs and which side they hit on.
  - [x] Dispatcher that maps a (type, type) pair to one handler, either order.
  - [x] Link can't walk through walls/barrier tiles, can walk over floor, sand, stairs and ladder.
  - [x] Link gets nudged around a block corner if he clips it by less than a quarter tile.
  - [x] Link flashes red and loses 1 HP when touching an enemy, 0.5 s invulnerable after.
  - [x] Enemies flash red and lose 1 HP when the sword hits them during an attack, once per swing.
  - [x] Items disappear when Link touches them.
  - [x] Projectiles collide with enemies and walls.
  - [x] Link death at 0 HP.
- Other:
  - [x] Remove Sprint 2 cycling code and dependencies.
  - [x] `Tests/CollisionChecks` covers blocks, enemies, sword, items, doors and corner nudging.
  - [ ] Publish GitHub Sprint 3 release.

## Sprint 4

- Package A (Dungeon Design & Layout)
- [x] Level file format is now defined with doors, items, blocks, and enemies.
  - [x] In particular, doors are given types such as "bombable" and "locked", for interactivity.
- [] Level one is fully implemented, matching each room background and room connection as the original Zelda 1 game. See: [video](https://www.youtube.com/watch?v=ZZmz-7tF8GI). **WIP**
- [] Added basement room with a bow inside and a ladder block to get down to it. There should also be stairs entering/exiting from it. Note: Possibly requires a new asset, as ladder is not in blockSheet. **WIP: Sprint 5**.
- [x] Bombable walls open when a bomb is exploded next to it, which converts the door type to "blown". The door should stay blown after leaving the room and returning.
- [x] Room state persistence: Defeated enemies and collected items stay gone when Link returns. There should be data structures inside of the managers which hold everything.
- [x] Expose a room connectivity API which can be used in map building, so that you know which room connects to which. This includes a player tracker for where the player is.
  - Note: This has been implemented in `LevelRepresentation`!
    -Package E (Audio & Code Qualtiy)
- [x] Sound effects based on the original: sword swing, enemy hit, enemy death, Link hurt, item pickup, key/door unlock, bomb blow-up, boss roar, low-health beep, Triforce fanfare
- [x] Press M to mute and unmute the background music
- [x] Central sound manager that other packages call (one simple API: play effect, play music, stop, mute)
- [x] Lead the magic-numbers/strings cleanup: move values into constants or config classes across the codebase
- [] Set up the chosen code analysis tool (see Shared Team Tasks) and share its findings with the team
- Items:
  - [x] Use 'B' to use the item equipped in the B slot.
  - [x] Items can be equipped by selecting them with the cursor in the inventory.
  - [x] You must have a bomb in your inventory in order to place a bomb.
  - [x] You must have at least one rupee in order to fire an arrow.
- Inventory/HUD:
  - [x] Press 'I' for the inventory to drop down.
  - [x] Can select an item for the B Slot by navigating the cursor with the arrow keys and then selecting the desired item.
  - [x] Upper map shows which rooms you have currently visited.
  - [x] Lower map gives you a layout of the dungeon.
  - [x] Number of lives are displayed as well as B slot item (used by pressing B) and sword (used by pressing Z).
  - [x] Number of rupees, bombs, keys, and whether you have the map and compass is also displayed.

## Sprint 5: Spells!

> **Our idea**: Sprint 5 focuses on adding an input system and four color-coded spells (red fireball, green teleport, yellow wall, blue invincibility) with sprites and animations. Alongside that, the team will refactor the input, inventory/HUD, and even handling to reduce coupling and hardcoded values, including a centralized event system, an AnimationManager, and a queue-based KeyboardController for key combos.

Person A (Ayush):

- [] Develops input system to allow for code input, where password is 5 inputs long
  - Ex: up, left, down, right, left – if player inputs these directions, they unlock each spell
- [] Create red spell – shoots fireballs that kill all enemies in a circle around the player

Person B (Ethan):

- [] Refactor inventory and HUD class to reduce the number of hardcoded values and make code more readable.
- [] Add one Spell with key combo (after unlocking using a specific input combo, you only need one button to use it again): Green spell; teleports you back to whichever room you place the object in.

Person C(Baowen):

- [] Add an event system so game events like “kills, pickups, spells” go through one place instead of classes calling each other directly
- [] Add in yellow spell spawns a wall block in front of link that disappears after 10 seconds

Person D (Tyler):

- [] Refactor input system for player to decrease coupling – instead of checking which keys are pressed in player –send what movement needs to be done
- [] Add in sprites for the spells, create blue spell that activates with 2 being pressed after code inputted – spell causes player to be invincible and blue for 10 seconds.

Person E (Jack):

- [x] Work on animations for each event, including a standard way to call them (AnimationManager?).
  - [x] Animations now call on entry into rooms when enemies spawn.
- [x] Make KeyboardController differentiate between key-combos using key types (press, release) and a key queue: reference.
- [x] Finished room JSON files: the rooms now follow the full eagle level!
- [ ] Add various tooling for .NET: `dotnet format`, `dotnet-counters` (for GC management), `csharpier`, `dotnet-trace`, etc. Also xUnit if we make a testing section.
