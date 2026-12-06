using Byte.Player;
using Byte.Spells;
using Byte.States;
using Microsoft.Xna.Framework;

namespace Byte.Command;

// Makes player invulnerable and changes color to light blue for a set amount of time
public class CastBlueSpellCommand : ICommand
{
    private readonly Link link;
    private readonly SpellBook spellBook;
    private TimeSpan? lastCast;

    public CastBlueSpellCommand(Link link, SpellBook spellBook)
    {
        this.link = link;
        this.spellBook = spellBook;
    }

    public void Execute(GameTime gameTime)
    {
        if (!spellBook.IsUnlocked(SpellType.Blue))
            return;

        if (lastCast.HasValue && gameTime.TotalGameTime - lastCast.Value < SpellConstants.BLUE_COOLDOWN)
            return;
        lastCast = gameTime.TotalGameTime;
        ByteGame.soundManager.PlaySound("Recorder");
        link.IsInvulnerable = true;
        link.currentSprite.Color = Color.DarkBlue;

        GameEvents.RaiseSpellCast(SpellType.Blue, link.Position + UseProjectileCommand.LINK_CENTER_OFFSET);
    }
}
