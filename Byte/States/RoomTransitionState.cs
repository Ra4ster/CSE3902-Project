using Byte.Core.Rooms;
using Byte.Projectile;
using Byte.Rooms;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Byte.States;

public sealed class RoomTransitionState : IGameState
{
    private readonly ByteGame game;
    private readonly Door? door;

    private IRoom fromRoom = null!;
    private IRoom toRoom = null!;
    private Vector2 arrivalTile;
    private Vector2 linkStart;
    private Vector2 linkEnd;
    private Vector2 scrollDirection;
    private float duration;
    private float elapsed;

    private readonly IRoom? warpTargetRoom;
    private readonly Vector2 warpTargetPosition;

    public RoomTransitionState(ByteGame game, Door door)
    {
        this.game = game;
        this.door = door;
    }

    public RoomTransitionState(ByteGame game, IRoom targetRoom, Vector2 targetWorldPosition)
    {
        this.game = game;
        warpTargetRoom = targetRoom;
        warpTargetPosition = targetWorldPosition;
    }

    private bool IsScroll => scrollDirection != Vector2.Zero;

    private float Progress => MathHelper.Clamp(elapsed / duration, 0f, GameStateConstants.FullProgress);

    public void Enter()
    {
        fromRoom = game.Rooms.CurrentRoom;
        linkStart = game.link.Position + RoomLayout.RoomOffset(fromRoom);

        if (warpTargetRoom is not null)
        {
            _ = game.Rooms.GoToRoom(warpTargetRoom.Name);
            toRoom = game.Rooms.CurrentRoom;
            linkEnd = warpTargetPosition + RoomLayout.RoomOffset(toRoom);
            scrollDirection = Vector2.Zero;
            duration = GameStateConstants.RoomFadeDuration;
        }
        else if (door is not null)
        {
            arrivalTile = game.Rooms.EnterDoor(door);
            toRoom = game.Rooms.CurrentRoom;
            linkEnd = ByteGame.LinkPositionAt(arrivalTile) + RoomLayout.RoomOffset(toRoom);
            scrollDirection = ScrollDirection(door.doorDirection);
            duration = IsScroll ? GameStateConstants.RoomScrollDuration : GameStateConstants.RoomFadeDuration;
        }

        elapsed = 0f;
    }

    public void Update(GameTime gameTime)
    {
        elapsed += (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (elapsed < duration)
            return;

        if (warpTargetRoom is not null)
        {
            game.link.CorrectPosition(warpTargetPosition);
            game.link.Velocity = Vector2.Zero;
            ProjectileManager.Instance.Clear();
            game.upperMap?.OnRoomEntered(game.Rooms.CurrentRoom.Name);
        }
        else
        {
            game.PlaceLink(arrivalTile);
        }

        game.StateMachine.ChangeState(new GameplayState(game));
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        if (IsScroll)
            DrawScroll();
        else
            DrawFade(spriteBatch);
        game.Renderer.DrawHud(game.InventoryGraphics, game.Rooms.CurrentRoom.Name, 0f);
    }

    private void DrawScroll()
    {
        float t = Progress;
        Vector2 fromShift = -scrollDirection * RoomSize(fromRoom) * t;
        Vector2 toShift = scrollDirection * RoomSize(toRoom) * (GameStateConstants.FullProgress - t);
        Rectangle camera = RoomLayout.RoomViewport(toRoom);

        DrawRoom(fromRoom, fromShift, camera);
        DrawRoom(toRoom, toShift, camera);

        Vector2 linkAt = Vector2.Lerp(linkStart + fromShift, linkEnd + toShift, t);
        DrawLinkAt(linkAt, camera);
    }

    private void DrawFade(SpriteBatch spriteBatch)
    {
        float t = Progress;
        bool showingOldRoom = t < GameStateConstants.HalfProgress;
        IRoom room = showingOldRoom ? fromRoom : toRoom;
        Rectangle camera = RoomLayout.RoomViewport(room);

        DrawRoom(room, Vector2.Zero, camera);
        DrawLinkAt(showingOldRoom ? linkStart : linkEnd, camera);

        float darkness = showingOldRoom
            ? t / GameStateConstants.HalfProgress
            : (GameStateConstants.FullProgress - t) / GameStateConstants.HalfProgress;
        game.Renderer.BeginScreen();
        game.Overlay.FillScreen(spriteBatch, new Color(Color.Black, darkness));
        game.Renderer.EndBatch();
    }

    private void DrawRoom(IRoom room, Vector2 shift, Rectangle camera)
    {
        game.Renderer.DrawRoom(room, shift, camera);
    }

    private void DrawLinkAt(Vector2 windowPosition, Rectangle camera)
    {
        game.Renderer.DrawLink(game.link, windowPosition, camera);
    }

    private static Vector2 RoomSize(IRoom room) => new(room.Bounds.Width, room.Bounds.Height);

    private static Vector2 ScrollDirection(DoorDirection direction) => direction switch
    {
        DoorDirection.North => -Vector2.UnitY,
        DoorDirection.South => Vector2.UnitY,
        DoorDirection.East => Vector2.UnitX,
        DoorDirection.West => -Vector2.UnitX,
        _ => Vector2.Zero
    };
}
