using Byte.Command;
using Byte.Controller;
using Byte.Player;
using Byte.Projectile;
using Byte.Rooms;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Byte.States;

public sealed class WinState : IGameState
{
    private enum Phase { Flashing, Curtains, Complete }

    private const int FlashFramesPerCycle = 2;
    private const float CurtainHalf = 0.5f;
    private const int HintLine = 2;

    private readonly ByteGame game;
    private IController controls = null!;
    private Phase phase;
    private float elapsed;

    public WinState(ByteGame game) => this.game = game;

    public void Enter()
    {
        phase = Phase.Flashing;
        elapsed = 0f;

        Link link = game.link;
        link.Velocity = Vector2.Zero;
        link.IsAttacking = false;
        link.Direction = CardinalDirections.South;
        link.GetNewState(new PlayerIdleState());

        controls = StateInput.PressOnly(new Dictionary<Keys, ICommand>
        {
            [Keys.Enter] = new ResetCommand(game),
            [Keys.Q] = new QuitCommand(game),
        });
    }

    public void Update(GameTime gameTime)
    {
        ArgumentNullException.ThrowIfNull(gameTime);
        elapsed += (float)gameTime.ElapsedGameTime.TotalSeconds;
        switch (phase)
        {
            case Phase.Flashing:
                _ = game.link.state.Update(game.link, gameTime);
                if (elapsed >= GameStateConstants.WinFlashDuration)
                    NextPhase(Phase.Curtains);
                break;
            case Phase.Curtains:
                if (elapsed >= GameStateConstants.WinCurtainDuration)
                    NextPhase(Phase.Complete);
                break;
            case Phase.Complete:
                controls.Update(gameTime);
                break;
        }
    }

    public void Draw()
    {
        switch (phase)
        {
            case Phase.Flashing:
                DrawScene();
                if (IsFlashFrame())
                    FillRoom(new Color(GameStateConstants.WinFlashColor, GameStateConstants.WinFlashAlpha));
                break;
            case Phase.Curtains:
                DrawScene();
                DrawCurtains(Math.Min(elapsed / GameStateConstants.WinCurtainDuration, GameStateConstants.FullProgress));
                break;
            case Phase.Complete:
                DrawCompleteScreen();
                break;
        }
        game.Renderer.DrawHud(game.InventoryGraphics, game.Rooms.CurrentRoom.Name, 0f);
    }

    private void DrawScene() => game.Renderer.DrawScene(
        game.Rooms.CurrentRoom,
        game.link,
        ProjectileManager.Instance,
        game.StatusFont,
        ByteGame.DrawBoundingBoxes,
        Vector2.Zero);

    private void NextPhase(Phase next)
    {
        phase = next;
        elapsed = 0f;
    }

    private bool IsFlashFrame() => (int)(elapsed / GameStateConstants.WinFlashInterval) % FlashFramesPerCycle == 0;

    private void FillRoom(Color color)
    {
        game.Renderer.Fill(RoomLayout.RoomViewport(game.Rooms.CurrentRoom), color);
    }

    private void DrawCurtains(float progress)
    {
        Rectangle room = RoomLayout.RoomViewport(game.Rooms.CurrentRoom);
        int panelWidth = (int)Math.Ceiling(room.Width * CurtainHalf * progress);
        int overhang = panelWidth > 0 ? (int)GameConstants.SCALE : 0;

        game.Renderer.Fill(new Rectangle(room.Left, room.Top, panelWidth, room.Height), Color.Black);
        game.Renderer.Fill(new Rectangle(room.Right - panelWidth, room.Top, panelWidth + overhang, room.Height), Color.Black);
    }

    private void DrawCompleteScreen()
    {
        game.Renderer.FillScreen(Color.Black);
        _ = game.Renderer.DrawCenteredText(GameStateConstants.WinTitleText, GameStateConstants.CenterY,
            GameStateConstants.WinTitleColor, GameStateConstants.TitleTextScale);
        _ = game.Renderer.DrawCenteredText(GameStateConstants.WinSubtitleText,
            GameStateConstants.CenterY + GameStateConstants.LineSpacing, Color.White, GameStateConstants.TextScale);
        _ = game.Renderer.DrawCenteredText(GameStateConstants.WinHintText1,
            GameStateConstants.CenterY + GameStateConstants.LineSpacing * HintLine, Color.White, GameStateConstants.TextScale);
        _ = game.Renderer.DrawCenteredText(GameStateConstants.WinHintText2,
            GameStateConstants.CenterY + GameStateConstants.LineSpacing * (HintLine + 1), Color.White, GameStateConstants.TextScale);
    }
}
