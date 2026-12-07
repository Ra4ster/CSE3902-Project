using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public interface IAnimation
{
    bool IsFinished { get; }
    void Update(GameTime gameTime);
    void Draw(SpriteBatch painter);
}
