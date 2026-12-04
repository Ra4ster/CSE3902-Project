using Microsoft.Xna.Framework;

namespace Byte.Player
{
    public class PlayerMoveRightState : IPlayerState
    {
        private bool hasSprite;

        // Contains walking east frames
        readonly Rectangle[] eastFrames =
        {
            new Rectangle(35, 11, 16, 16),
            new Rectangle(52,11,16,16)
        };
        public PlayerMoveRightState()
        {


        }
        public IPlayerState Update(Link link, GameTime gametime)
        {
            link.Velocity = new Vector2(link.MovementSpeed, 0);
            // check if already walking if not start walking
            if (!hasSprite || link.currentSprite is not MovingAnimatedSprite)
            {
                hasSprite = true;
                link.currentSprite = new MovingAnimatedSprite(link.SpriteSheet,
                     link.Position,
                     link.Velocity,
                    Color.White,
                    eastFrames,
                    .1f,
                    6.0f);
            }

            if (link.currentSprite is MovingAnimatedSprite)
            {
                // if walking update position
                MovingAnimatedSprite sprite = (MovingAnimatedSprite)link.currentSprite;

                sprite.SetPos(link.Position);
                sprite.Update(gametime);
            }
            link.currentSprite.MoveOrigin(Link.LinkOrigin);
            return this;
        }
        public void Draw(Link link)
        {
            if (link.IsInvulnerable)
            {
                link.currentSprite.Color = Color.LightBlue;
            }
            link.currentSprite.Draw(link.spriteBatch!);
        }
    }
}
