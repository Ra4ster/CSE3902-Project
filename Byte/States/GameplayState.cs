using Byte.Projectile;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Byte.States;

public sealed class GameplayState : IGameState
{
    private readonly ByteGame game;

    public GameplayState(ByteGame game) => this.game = game;

    public void Enter()
    {
    }

    public void Update(GameTime gameTime)
    {
        game.UpdateGameplayInput(gameTime);
        if (game.StateMachine.HasPendingChange)
            return;

        game.UpdateWorld(gameTime);

        if (game.link.Health <= 0)
        {
            GameEvents.RaiseLinkDied();
            game.StateMachine.ChangeState(new GameOverState(game));
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        game.Renderer.DrawScene(
            game.Rooms.CurrentRoom,
            game.link,
            ProjectileManager.Instance,
            game.StatusFont,
            ByteGame.DrawBoundingBoxes,
            Vector2.Zero);
        game.Renderer.DrawHud(game.InventoryGraphics, game.Rooms.CurrentRoom.Name, 0f);
    }
}
