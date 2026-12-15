using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Byte.Sprite.Enemy
{
    /// <summary>
    /// An enemy that patrols cardinal directions.
    /// </summary>
    /// <seealso cref="SeekingEnemy"/>
    internal class PatrolEnemy : AbstractEnemy
    {
        private const float BLOCKED_COOLDOWN = 0.3f;

        protected readonly Vector2[] patrolPath;
        protected int currentWaypoint;
        protected int waypointStep = 1;
        private float blockedCooldown;
        protected float patrolSpeed { get; }

        internal PatrolEnemy(Texture2D texture, ref Vector2 position, ref Vector2 velocity, Color color,
            Rectangle[] sourceRectangles, float frameDuration, float scale, Vector2[] patrolPath, float patrolSpeed)
            : base(texture, ref position, ref velocity, color, sourceRectangles, frameDuration, scale)
        {
            this.patrolPath = Array.ConvertAll(patrolPath, ClampToWindow);
            this.patrolSpeed = patrolSpeed;
            currentWaypoint = 0;
        }

        protected int NextWaypoint() =>
            (currentWaypoint + waypointStep + patrolPath.Length) % patrolPath.Length;


        public override void Update(GameTime gameTime)
        { // Removes the blocked cooldown over time.
            if (IsSpawning)
                return;

            blockedCooldown = Math.Max(0f, blockedCooldown - (float)gameTime.ElapsedGameTime.TotalSeconds);
            base.Update(gameTime);
        }
        protected override void Move(GameTime gameTime)
        {
            Vector2 target = ClampToWindow(patrolPath[currentWaypoint]);

            float dx = target.X - position.X;
            float dy = target.Y - position.Y;

            const float threshold = 2f;

            if (Math.Abs(dx) + Math.Abs(dy) <= threshold)
            {
                position = target;
                currentWaypoint = NextWaypoint();

                target = ClampToWindow(patrolPath[currentWaypoint]);
                dx = target.X - position.X;
                dy = target.Y - position.Y;
            }

            if (Math.Abs(dx) > threshold)
                velocity = new Vector2(Math.Sign(dx) * patrolSpeed, 0f);
            else if (Math.Abs(dy) > threshold)
            {
                position.X = target.X;
                velocity = new Vector2(0f, Math.Sign(dy) * patrolSpeed);
            }
            else
                velocity = Vector2.Zero;
        }

        // Reverse the patrol direction when blocked.
        public override void OnBlocked(Vector2 correction)
        {
            base.OnBlocked(correction);
            if (blockedCooldown > 0f)
                return;

            blockedCooldown = BLOCKED_COOLDOWN;
            waypointStep = -waypointStep;
            currentWaypoint = NextWaypoint();
        }
    }
}