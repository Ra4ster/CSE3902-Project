
using Byte.Animations;
using Byte.Spells;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Byte.Factory
{
    public class AnimationFactory
    {
        private const float FRAME_TIME = 0.1f;
        private const float HF_TIME = FRAME_TIME / 2f;
        private const float SPELL_LIFETIME = 0.5f;

        private static readonly Rectangle[] POOF_FRAMES =
        {
            new(138, 185, 16, 16), new(155, 185, 16, 16), new(172, 185, 16, 16)
        };

        public SpriteAnimation CreateEnemyDeath(Vector2 center) =>
            CreatePoof(center);

        public SpriteAnimation CreateEnemySpawn(Vector2 center, Action onFinished) =>
            CreatePoof(center, onFinished);

        public SpriteAnimation CreatePickup(Vector2 center) =>
            Create(GameAssets.Instance.LinkSheet, POOF_FRAMES, HF_TIME, center);

        public SpriteAnimation CreateSpellCast(SpellType spell, Vector2 center, Func<Vector2>? follow = null) =>
            Create(GameAssets.Instance.EnemySheet, SpellFrames(spell), FRAME_TIME, center, follow, SPELL_LIFETIME);

        private static SpriteAnimation CreatePoof(Vector2 center, Action? onFinished = null) =>
            Create(GameAssets.Instance.LinkSheet, POOF_FRAMES, FRAME_TIME, center, onFinished: onFinished);

        private static Rectangle[] SpellFrames(SpellType spell) => spell switch
        {
            SpellType.Green => new[] { new Rectangle(371, 11, 16, 16) },
            SpellType.Red => new[] { new Rectangle(355, 11, 16, 16) },
            SpellType.Yellow => new[] { new Rectangle(321, 11, 16, 16) },
            SpellType.Blue => new[] { new Rectangle(338, 11, 16, 16) },
            _ => new[] { new Rectangle(36, 1, 16, 16) }
        };

        private static SpriteAnimation Create(
            Texture2D sheet,
            Rectangle[] frames,
            float frameTime,
            Vector2 center,
            Func<Vector2>? follow = null,
            float? lifetime = null,
            Action? onFinished = null)
        {
            MovingAnimatedSprite sprite = new(sheet, center, Vector2.Zero, Color.White, frames, frameTime, GameConstants.SCALE);

            const float divisor = 2f;
            sprite.MoveOrigin(new Vector2(frames[0].Width / divisor, frames[0].Height / divisor));
            return new SpriteAnimation(sprite, follow, lifetime, onFinished);
        }
    }
}