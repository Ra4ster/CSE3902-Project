using Byte.Item;
using Byte.Rooms;
using Byte.Spells;
using Byte.Sprite.Enemy;

namespace Byte.States;

public static class GameEvents
{
    public static event Action? TriforcePickedUp;

    public static event Action? LinkDied;

    public static event Action<IRoom>? RoomCleared;

    public static event Action<IRoom>? RoomEntered;

    public static event Action<IItem>? ItemPickedUp;

    public static event Action<AbstractEnemy>? EnemyKilled;

    public static event Action<SpellType>? SpellUnlocked;

    public static event Action<SpellType>? SpellCast;

    public static void RaiseTriforcePickedUp() => TriforcePickedUp?.Invoke();

    public static void RaiseLinkDied() => LinkDied?.Invoke();

    public static void RaiseRoomCleared(IRoom room) => RoomCleared?.Invoke(room);

    public static void RaiseRoomEntered(IRoom room) => RoomEntered?.Invoke(room);

    public static void RaiseItemPickedUp(IItem item) => ItemPickedUp?.Invoke(item);

    public static void RaiseEnemyKilled(AbstractEnemy enemy) => EnemyKilled?.Invoke(enemy);

    public static void RaiseSpellUnlocked(SpellType spell) => SpellUnlocked?.Invoke(spell);

    public static void RaiseSpellCast(SpellType spell) => SpellCast?.Invoke(spell);

    public static event Action<Door>? DoorBumped;

    public static void RaiseDoorBumped(Door door) => DoorBumped?.Invoke(door);
}
