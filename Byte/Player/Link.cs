using System.Collections.ObjectModel;
using Byte.Collidable;
using Byte.Controller;
using Byte.Sprite;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Audio;
using Byte.Spells;

namespace Byte.Player
{
    public class Link(Vector2 position, ISprite newSprite, SpriteBatch newSpriteBatch, Texture2D sheet) : LinkInterface, Byte.Collidable.ICollidable
    {
        public CollisionProperties Properties { get; } =
        new CollisionProperties
        {
            Type = CollidableTypes.Player
        };
        public const int SpriteScale = LinkConstants.SPRITE_SCALE;

        public Rectangle BoundingBox => new Rectangle(
            (int)Position.X - LinkConstants.ORIGIN_X * SpriteScale,
            (int)Position.Y - LinkConstants.ORIGIN_Y * SpriteScale,
            LinkConstants.FRAME_SIZE * SpriteScale,
            LinkConstants.FRAME_SIZE * SpriteScale);

        // Smaller than BoundingBox: only used for taking damage, so enemies must visibly touch Link.
        public Rectangle HurtBox
        {
            get
            {
                Rectangle box = BoundingBox;
                box.Inflate(-LinkConstants.HURTBOX_INSET, -LinkConstants.HURTBOX_INSET);
                return box;
            }
        }

        public SwordHitbox Sword { get; } = new SwordHitbox();
        public bool isDamaged = false; // Checks if link has taken damage
        private float damageTimer = 0f;
        private const float DamageDuration = LinkConstants.INVINCIBILITY_TIME;
        private Vector2 knockbackVelocity;
        private float knockbackTimer;
        public int HitsTaken { get; private set; }
        public bool isGameStart = true; // Checks if game was just started

        // use to see if movement/other needs to be stopped - cant move when attacking
        public bool IsAttacking { get; set; } = false;

        // The starting reference point for most animations and sprite drawing
        public static readonly Vector2 LinkOrigin = LinkConstants.ORIGIN;

        // current health
        public float Health { get; set; } = LinkConstants.START_HEALTH;

        // maximum health
        public float MaximumHealth { get; set; } = LinkConstants.MAX_HEALTH;

        // Current position of the character
        public Vector2 Position { get; set; } = position;
        // Misleading name - direction sprite should be moving
        public float MovementSpeed { get; set; } = LinkConstants.MOVE_SPEED;

        public Vector2 Velocity { get; set; } = Vector2.Zero;

        // Direction that link is facing
        public Vector2 Direction { get; set; } = CardinalDirections.South;


        // The sprite sheet with link textures
        public Texture2D SpriteSheet { get; set; } = sheet;

        // The time in between each frame of animation
        public TimeSpan TimeDelay { get; set; } = TimeSpan.FromMilliseconds(100);

        // the current state link is in
        public IPlayerState state { get; set; } = new PlayerIdleState();

        // the current frames that need to be drawn
        public Collection<Rectangle> sourceRects { get; set; } = new Collection<Rectangle> { new Rectangle() };

        // the sprite that is active for link
        public ISprite currentSprite { get; set; } = newSprite;

        // the sprite batch used for drawing
        public SpriteBatch spriteBatch { get; set; } = newSpriteBatch;

        // How quickly Link slows down (higher = more friction)
        public float Deceleration { get; set; } = LinkConstants.DECELERATION;

        // Minimum velocity before Link fully stops
        private const float StopThreshold = LinkConstants.STOP_THRESHOLD;


        public bool IsInvulnerable { get; set; } = false;
        private TimeSpan? invulnerableStartTime;

        public void Update(GameTime gameTime)
        {
            ApplyVelocityDecay(gameTime);
            if (IsInvulnerable)
            {
                currentSprite.Color = Color.LightBlue;
                if (invulnerableStartTime == null)
                    invulnerableStartTime = gameTime.TotalGameTime;
                if (gameTime.TotalGameTime - invulnerableStartTime > SpellConstants.BLUE_DURATION)
                {
                    ByteGame.soundManager.PlaySound("MagicalRod");
                    IsInvulnerable = false;
                    invulnerableStartTime = null;
                    currentSprite.Color = Color.White;
                }
            }
            if (ByteGame.soundManager.LowhealthSound.State == SoundState.Playing && Health > 1)
                ByteGame.soundManager.StopLowHealthSound();


            if (Velocity == Vector2.Zero && !IsAttacking)
            {
                GetNewState(new PlayerIdleState());
            }

            if (IsAttacking)
                Velocity = Vector2.Zero;
            _ = state.Update(this, gameTime);

            float seconds =
                (float)gameTime.ElapsedGameTime.TotalSeconds;

            Position += Velocity * seconds;

            if (knockbackTimer > 0f)
            {
                float step = Math.Min(seconds, knockbackTimer);
                Position += knockbackVelocity * step;
                knockbackTimer -= step;
            }

            // Keep the sprite aligned with Link's position
            if (currentSprite is MovingAnimatedSprite animatedSprite)
                animatedSprite.SetPos(Position);
            else if (currentSprite is StaticSprite staticSprite)
                staticSprite.SetPos(Position);
            if (isDamaged)
            {
                damageTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;

                const float scaleUp = LinkConstants.DAMAGE_FLASH_SECONDS;
                const int isEven = 2;
                if (currentSprite != null)
                {
                    currentSprite.Color = (int)(damageTimer / scaleUp) % isEven == 0
                        ? Color.Red : Color.White;
                }

                if (damageTimer <= 0)
                {
                    isDamaged = false;

                    if (currentSprite != null)
                        currentSprite.Color = Color.White;
                }
            }
        }

        public void Heal(float amount) => Health = Math.Min(Health + amount, MaximumHealth);

        // Interface method; keeps old callers (debug key, etc.) working.
        public void TakeDamage() => TakeDamage(null, LinkConstants.HALF_HEART);

        public void TakeDamage(Vector2? sourceCenter, float amount = LinkConstants.HALF_HEART)
        {
            if (isDamaged || IsInvulnerable)
                return;
            ByteGame.soundManager.PlaySound("Link_Hurt");
            isDamaged = true;
            damageTimer = DamageDuration;
            // This framework scene has no death state yet; keep collisions testable at zero HP.
            Health = Math.Max(0, Health - amount);
            HitsTaken++;
            if (Health <= 1 && Health > 0 && ByteGame.soundManager.LowhealthSound.State == SoundState.Stopped)
                ByteGame.soundManager.PlayLowHealthSound();

            if (sourceCenter is Vector2 source)
            {
                Vector2 away = BoundingBox.Center.ToVector2() - source;
                knockbackVelocity = away == Vector2.Zero
                    ? Vector2.Zero
                    : Vector2.Normalize(away) * LinkConstants.KNOCKBACK_SPEED;
                knockbackTimer = LinkConstants.KNOCKBACK_SECONDS;
            }

            if (currentSprite != null)
                currentSprite.Color = Color.Red;
        }

        // Collision correction happens after animation updates. Keep drawing in sync.
        public void CorrectPosition(Vector2 position)
        {
            Position = position;
            if (currentSprite is MovingAnimatedSprite sprite)
                sprite.SetPos(position);
            else if (currentSprite is StaticSprite staticSprite)
                staticSprite.SetPos(position);
        }


        // update player position
        public void Move(Vector2 direction)
        {
            Velocity = MovementSpeed * direction;
        }

        // apply the attack animation and disable movment until attack is finished
        public void Attack()
        {
            if (!IsAttacking)
            {
                Sword.BeginAttack();
                ByteGame.soundManager.PlaySound("SwordSlash");
            }
            this.IsAttacking = true;
            Velocity = new Vector2(0, 0);

            if (this.state is not PlayerAttackState)
                this.GetNewState(new PlayerAttackState());
        }

        // display the item currently being used
        public void UseItem()
        {
            this.IsAttacking = true;
            Velocity = new Vector2(0, 0);

            if (this.state is not PlayerUseItemState)
                this.GetNewState(new PlayerUseItemState());
        }

        // update state to the new type that is being passed
        public void GetNewState(IPlayerState state)
        {
            if (this.state.GetType() != state.GetType())
                this.state = state; // if the state passed is the same as current state dont do anything
        }
        public void ApplyVelocityDecay(GameTime gameTime)
        {
            float deltaTime =
                (float)gameTime.ElapsedGameTime.TotalSeconds;

            // Reduce velocity toward zero
            Velocity = new Vector2(
                MoveTowardsZero(Velocity.X, Deceleration * deltaTime),
                MoveTowardsZero(Velocity.Y, Deceleration * deltaTime)
            );

            // Stop tiny residual movement
            if (Velocity.Length() < StopThreshold)
                Velocity = Vector2.Zero;
        }

        private float MoveTowardsZero(float value, float amount)
        {
            if (value > 0)
                return Math.Max(0, value - amount);
            if (value < 0)
                return Math.Min(0, value + amount);

            return 0;
        }
    }
}
