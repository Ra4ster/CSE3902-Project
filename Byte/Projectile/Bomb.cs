using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Byte.Projectile
{
    public class Bomb : AbstractProjectile
    {
        private const float SCALE = 6.0f;
        private const float EXPLOSION_DURATION = 0.3f;
        private const float FUSE_DURATION = 2.0f;
        private const int EXPLOSION_SIZE = 16;

        private readonly MovingAnimatedSprite bombSprite;
        private readonly MovingAnimatedSprite explosionSprite;

        private bool isExploding = false;
        private float explosionTimer = 0f;
        private float fuseTimer = 0f;

        public bool IsExploding => isExploding;

        public override Rectangle BoundingBox
        {
            get
            {
                if (!isExploding)
                    return base.BoundingBox;

                int explosionSize = (int)(EXPLOSION_SIZE * SCALE);
                int halfSize = explosionSize / 2;
                return new Rectangle(
                    (int)Position.X - halfSize,
                    (int)Position.Y - halfSize,
                    explosionSize,
                    explosionSize);
            }
        }

        const int startPosX = 8;
        const int startPosY = 16;

        public Bomb(MovingAnimatedSprite bombSprite, MovingAnimatedSprite explosionSprite, Vector2 position, Vector2 velocity)
            : base(
                bombSprite,
                new Point((int)(startPosX * SCALE), (int)(startPosY * SCALE)),
                position,
                velocity,
                PlayerProjectileProperties
            )
        {
            this.bombSprite = bombSprite;
            this.explosionSprite = explosionSprite;
        }

        public override void Update(GameTime gameTime)
        {

            float seconds = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (!isExploding)
            {
                base.Update(gameTime);
                bombSprite.SetPos(Position);
                bombSprite.Update(gameTime);

                fuseTimer += seconds;

                if (HasCollided || fuseTimer >= FUSE_DURATION)
                {
                    StartExplosion();
                    ByteGame.soundManager.PlaySound("Bomb_Blow");
                }
            }
            else
            {
                Velocity = Vector2.Zero;
                explosionTimer += seconds;

                explosionSprite.SetPos(Position);
                explosionSprite.Update(gameTime);

                if (explosionTimer >= EXPLOSION_DURATION)
                {
                    IsExpired = true;
                    HasCollided = true;
                }
            }
        }
        public override void Collided()
        {
            if (!isExploding)
            {
                ByteGame.soundManager.PlaySound("Bomb_Blow");
                StartExplosion();
            }
        }
        private void StartExplosion()
        {
            isExploding = true;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            if (IsExpired) return;

            if (!isExploding)
                bombSprite.Draw(spriteBatch);
            else
                explosionSprite.Draw(spriteBatch);
        }
    }
}