using Byte.Item;
using Byte.Rooms;
using Byte.Spells;
using Byte.Sprite.Enemy;
using Microsoft.Xna.Framework;

namespace Byte.States;

public static class GameEvents
{
    public static event Action? TriforcePickedUp;

    public static event Action? LinkDied;

    public static event Action<IRoom>? RoomCleared;

    public static event Action<IItem>? ItemPickedUp;

    public static event Action? GreenSpellUsed;

    public static event Action<AbstractEnemy>? EnemyDefeated;
    public static event Action<SpellType, Vector2>? SpellCast;


    public static void RaiseTriforcePickedUp() => TriforcePickedUp?.Invoke();

    public static void RaiseLinkDied() => LinkDied?.Invoke();

    public static void RaiseRoomCleared(IRoom room) => RoomCleared?.Invoke(room);

    public static void RaiseItemPickedUp(IItem item) => ItemPickedUp?.Invoke(item);

    public static void RaiseGreenSpellUsed() => GreenSpellUsed?.Invoke();

    public static void RaiseEnemyDefeated(AbstractEnemy enemy) => EnemyDefeated?.Invoke(enemy);
    public static void RaiseSpellCast(SpellType spell, Vector2 center) => SpellCast?.Invoke(spell, center);
}
