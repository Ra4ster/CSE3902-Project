using Byte.Collidable;
using Byte.Sprite;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Byte.Projectile
{
    public abstract class AbstractProjectile : IProjectile
    {
        protected readonly ISprite sprite;
        protected readonly Point size;

        public Vector2 Position { get; set; }
        public Vector2 Velocity { get; set; }

        public bool HasCollided { get; protected set; }
        bool IProjectile.HasCollided => HasCollided;

        public bool IsExpired { get; protected set; }
        bool IProjectile.IsExpired => IsExpired;
        public void Expire() => IsExpired = true;
        const float half = 2f;
        public virtual Rectangle BoundingBox => new Rectangle(
            (int)(Position.X - size.X / half),
            (int)(Position.Y - size.Y / half),
            size.X,
            size.Y
        );



        //This distinguishes between player's projectiles that should damage enemy and enemy projectiles that should damage the player.
        public static CollisionProperties PlayerProjectileProperties { get; } = new CollisionProperties
        {
            Type = CollidableTypes.Projectile,
            IsStatic = false,
            DamagesEnemies = true,
            DamagesPlayer = false
        };

        public static CollisionProperties EnemyProjectileProperties { get; } = new CollisionProperties
        {
            Type = CollidableTypes.EnemyProjectile,
            IsStatic = false,
            DamagesEnemies = false,
            DamagesPlayer = true
        };

        public static CollisionProperties SpellProjectileProperties { get; } = new CollisionProperties
        {
            Type = CollidableTypes.Spell,
            IsStatic = false,
            DamagesEnemies = true,
            DamagesPlayer = false
        };
        public CollisionProperties Properties { get; set; }

        protected AbstractProjectile(ISprite sprite, Point size, Vector2 position, Vector2 velocity, CollisionProperties properties)
        {
            this.sprite = sprite;
            this.size = size;
            Position = position;
            Velocity = velocity;
            Properties = properties;
        }

        public virtual void Collided()
        {
            HasCollided = true;
        }
        void IProjectile.Collided() => Collided();

        public virtual void Update(GameTime gameTime)
        {
            Position += Velocity * (float)gameTime.ElapsedGameTime.TotalSeconds;
            sprite.Update(gameTime);
        }

        public virtual void Draw(SpriteBatch spriteBatch)
        {
            if (!HasCollided && !IsExpired)
                sprite.Draw(spriteBatch);
        }
    }
}
