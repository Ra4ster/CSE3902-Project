using Byte.Player;
using Byte.Projectile;
using Byte.Spells;
using Microsoft.Xna.Framework;

namespace Byte.Command;

// shoots a ring of fireballs out from link, starting straight up and going clockwise
public class CastBlueSpellCommand : ICommand
{
    private readonly Link link;
    private readonly SpellBook spellBook;
    private readonly ProjectileFactory projectileFactory;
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




    }
}
