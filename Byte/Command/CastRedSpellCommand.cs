using Byte.Player;
using Byte.Projectile;
using Byte.Spells;
using Byte.States;
using Microsoft.Xna.Framework;

namespace Byte.Command;

// shoots a ring of fireballs out from link, starting straight up and going clockwise
public class CastRedSpellCommand : ICommand
{
    private readonly Link link;
    private readonly SpellBook spellBook;
    private readonly ProjectileFactory projectileFactory;
    private TimeSpan? lastCast;

    public CastRedSpellCommand(Link link, SpellBook spellBook, ProjectileFactory projectileFactory)
    {
        this.link = link;
        this.spellBook = spellBook;
        this.projectileFactory = projectileFactory;
    }

    public void Execute(GameTime gameTime)
    {
        if (!spellBook.IsUnlocked(SpellType.Red))
            return;

        if (lastCast.HasValue && gameTime.TotalGameTime - lastCast.Value < SpellConstants.RED_COOLDOWN)
            return;

        lastCast = gameTime.TotalGameTime;
        ByteGame.soundManager.PlaySound("MagicalRod");

        Vector2 center = link.Position + UseProjectileCommand.LINK_CENTER_OFFSET;
        for (int i = 0; i < SpellConstants.RED_FIREBALL_COUNT; i++)
        {
            // y points down on screen, so subtracting a quarter turn puts the first one on top
            float angle = MathHelper.TwoPi * i / SpellConstants.RED_FIREBALL_COUNT - MathHelper.PiOver2;
            Vector2 direction = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
            Vector2 spawnPosition = center + direction * SpellConstants.RED_SPAWN_RADIUS;

            ProjectileManager.Instance.Add(projectileFactory.CreateSpellFireball(spawnPosition, direction));
        }

        GameEvents.RaiseSpellCast(SpellType.Red, link.Position + UseProjectileCommand.LINK_CENTER_OFFSET);
    }
}
