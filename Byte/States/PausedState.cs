using Byte.Projectile;
using Byte.Command;
using Byte.Controller;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Byte.States;

public sealed class PausedState : IGameState
{
    private readonly ByteGame game;
    private IController controls = null!;

    public PausedState(ByteGame game) => this.game = game;

    public void Enter()
    {
        controls = StateInput.PressOnly(new Dictionary<Keys, ICommand>
        {
            [Keys.P] = new ChangeStateCommand(game.StateMachine, () => new GameplayState(game)),
            [Keys.Q] = new QuitCommand(game),
        });
    }

    public void Update(GameTime gameTime) => controls.Update(gameTime);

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

        game.Renderer.BeginScreen();
        game.Overlay.FillScreen(spriteBatch, GameStateConstants.PauseDimColor);
        _ = game.Overlay.DrawCenteredText(spriteBatch, GameStateConstants.PausedText,
            GameStateConstants.CenterY, Color.White, GameStateConstants.TitleTextScale);
        _ = game.Overlay.DrawCenteredText(spriteBatch, GameStateConstants.PausedHintText,
            GameStateConstants.CenterY + GameStateConstants.LineSpacing, Color.White, GameStateConstants.TextScale);
        game.Renderer.EndBatch();
    }
}
