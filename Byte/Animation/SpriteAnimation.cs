
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Byte.Animations
{
    public class SpriteAnimation : IAnimation
    {
        private readonly MovingAnimatedSprite sprite;
        private Func<Vector2>? followTarget { get; }
        private readonly float? lifetime;
        private float elapsed;

        public bool IsFinished => lifetime is float max ? elapsed >= max : sprite.IsFinished;

        public SpriteAnimation(MovingAnimatedSprite sprite, Func<Vector2>? followTarget = null, float? lifetime = null)
        {
            ArgumentNullException.ThrowIfNull(sprite);
            this.sprite = sprite;
            this.followTarget = followTarget;
            this.lifetime = lifetime;
            this.sprite.loopAnimation = lifetime is not null; // Play once
        }

        public void Update(GameTime gameTime)
        {
            elapsed += (float)gameTime.ElapsedGameTime.TotalSeconds;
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
