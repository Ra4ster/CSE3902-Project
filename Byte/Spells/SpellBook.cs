namespace Byte.Spells;

// which spells link has unlocked so far
public class SpellBook
{
    private readonly HashSet<SpellType> unlocked = [];

    public bool IsUnlocked(SpellType spell) => unlocked.Contains(spell);

    public bool Unlock(SpellType spell) => unlocked.Add(spell);
}
