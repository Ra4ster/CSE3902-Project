
using Byte.Sprite;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Byte.Animations
{
    public class SpriteAnimation : IAnimation
    {
        private readonly MovingAnimatedSprite sprite;
        private Func<Vector2>? followTarget { get; }

        public bool IsFinished => sprite.IsFinished;

        public SpriteAnimation(MovingAnimatedSprite sprite, Func<Vector2>? followTarget = null)
        {
            ArgumentNullException.ThrowIfNull(sprite);
            this.sprite = sprite;
            this.followTarget = followTarget;
            this.sprite.loopAnimation = false; // Play once
        }

        public void Update(GameTime gameTime)
        {
            if (followTarget is not null)
                sprite.SetPos(followTarget());
            sprite.Update(gameTime);
        }

        public void Draw(SpriteBatch painter)
        {
            if (!IsFinished)
                sprite.Draw(painter);
        }
    }
}
