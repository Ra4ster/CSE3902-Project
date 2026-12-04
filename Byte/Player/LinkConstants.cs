
using System.Numerics;

namespace Byte.Player
{
    internal class LinkConstants
    {
        // Sprite hitbox
        public const int SPRITE_SCALE = 6;
        public const int FRAME_SIZE = 16;
        public const int ORIGIN_X = 8;
        public const int ORIGIN_Y = 13;
        public static readonly Vector2 ORIGIN = new(ORIGIN_X, ORIGIN_Y);

        // Movement
        public const float MOVE_SPEED = 400f;
        public const float DECELERATION = 2000f;
        public const float STOP_THRESHOLD = 5f;

        // Health/damage
        public const float START_HEALTH = 3f;
        public const float MAX_HEALTH = 3f;
        public const float HALF_HEART = 0.5f;
        public const float INVINCIBILITY_TIME = 1f;
        public const float DAMAGE_FLASH_SECONDS = 0.1f;
        public const int HURTBOX_INSET = 24;
        public const float KNOCKBACK_SPEED = 900f;
        public const float KNOCKBACK_SECONDS = 0.15f;
    }
}
