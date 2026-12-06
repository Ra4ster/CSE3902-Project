using Microsoft.Xna.Framework;

namespace Byte.States;

public interface IGameState
{
    void Enter();

    void Update(GameTime gameTime);

    void Draw();
}
