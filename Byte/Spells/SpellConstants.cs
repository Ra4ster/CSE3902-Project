using Microsoft.Xna.Framework.Input;

namespace Byte.Spells;

public static class SpellConstants
{
    public const int CODE_LENGTH = 5;

    public static readonly IReadOnlyDictionary<SpellType, Keys[]> Codes = new Dictionary<SpellType, Keys[]>
    {
        [SpellType.Red] = [Keys.Up, Keys.Left, Keys.Down, Keys.Right, Keys.Left],
        [SpellType.Green] = [Keys.Down, Keys.Down, Keys.Up, Keys.Up, Keys.Right],
        [SpellType.Yellow] = [Keys.Left, Keys.Right, Keys.Left, Keys.Right, Keys.Up],
        [SpellType.Blue] = [Keys.Right, Keys.Up, Keys.Right, Keys.Down, Keys.Down]
    };

    public const int RED_FIREBALL_COUNT = 8;
    public const float RED_SPAWN_RADIUS = 60f;
    public static readonly TimeSpan RED_COOLDOWN = TimeSpan.FromSeconds(1);

    public static readonly TimeSpan GREEN_COOLDOWN = TimeSpan.FromSeconds(1);
    public static readonly TimeSpan BLUE_COOLDOWN = TimeSpan.FromSeconds(20);

    public static readonly TimeSpan YELLOW_COOLDOWN = TimeSpan.FromSeconds(1);
    public static readonly TimeSpan YELLOW_DURATION = TimeSpan.FromSeconds(10);

    public static readonly TimeSpan BLUE_DURATION = TimeSpan.FromSeconds(10);
}
