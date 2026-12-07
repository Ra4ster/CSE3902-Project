using Byte.Item;
using Byte.Spells;
using Byte.States;

namespace Byte.Sounds;

public static class GameEventSounds
{
    private static readonly IReadOnlyDictionary<SpellType, string> SpellSounds = new Dictionary<SpellType, string>
    {
        [SpellType.Red] = "MagicalRod",
        [SpellType.Green] = "MagicalRod",
        [SpellType.Yellow] = "Shield",
        [SpellType.Blue] = "Recorder"
    };

    public static void Register(SoundManager soundManager)
    {
        GameEvents.SpellCast += spell => soundManager.PlaySound(SpellSounds[spell]);
        GameEvents.SpellUnlocked += _ => soundManager.PlaySound("Secret");
        GameEvents.EnemyKilled += _ => soundManager.PlaySound("Enemy_Die");
        GameEvents.ItemPickedUp += item => soundManager.PlaySound(PickupSound(item));
    }

    private static string PickupSound(IItem item) => item switch
    {
        Rupee => "Get_Rupee",
        Heart => "Get_Heart",
        Triforce => "Fanfare",
        _ => "Get_Item"
    };
}
