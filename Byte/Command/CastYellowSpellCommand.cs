using Byte.Factory;
using Byte.Player;
using Byte.Rooms;
using Byte.Spells;
using Byte.States;
using Microsoft.Xna.Framework;

namespace Byte.Command;

internal class CastYellowSpellCommand : ICommand
{
    private static readonly Vector2 HalfWall = new Vector2(RoomGrid.TILE_WORLD_SIZE / 2f);

    private readonly RoomManager roomManager;
    private readonly Link link;
    private readonly SpellBook spellBook;
    private readonly BlockFactory blockFactory;
    private TimeSpan? lastCast;

    public CastYellowSpellCommand(RoomManager roomManager, Link link, SpellBook spellBook, BlockFactory blockFactory)
    {
        this.roomManager = roomManager;
        this.link = link;
        this.spellBook = spellBook;
        this.blockFactory = blockFactory;
    }

    public void Execute(GameTime gameTime)
    {
        if (!spellBook.IsUnlocked(SpellType.Yellow) || roomManager.CurrentRoom is not Room room)
            return;

        if (lastCast.HasValue && gameTime.TotalGameTime - lastCast.Value < SpellConstants.YELLOW_COOLDOWN)
            return;

        lastCast = gameTime.TotalGameTime;
        Vector2 wallCenter = link.BoundingBox.Center.ToVector2() + link.Direction * RoomGrid.TILE_WORLD_SIZE;
        room.AddBlock(blockFactory.CreateSpellWallBlock(wallCenter - HalfWall, SpellConstants.YELLOW_DURATION));
        GameEvents.RaiseSpellCast(SpellType.Yellow);
    }
}
