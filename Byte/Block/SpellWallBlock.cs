using Byte.Sprite;
using Microsoft.Xna.Framework;

namespace Byte.Block;

public class SpellWallBlock : AbstractBlock
{
    private TimeSpan remaining;

    public bool IsExpired => remaining <= TimeSpan.Zero;

    public SpellWallBlock(ISprite sprite, Vector2 position, TimeSpan lifetime) : base(sprite, position)
    {
        remaining = lifetime;
    }

    public override void Update(GameTime gameTime)
    {
        remaining -= gameTime.ElapsedGameTime;
        base.Update(gameTime);
    }
}
