using Byte.Factory;
using Byte.Item;
using Byte.Player;
using Byte.Projectile;
using Byte.Rooms;
using Byte.Spells;
using Byte.States;
using Microsoft.Xna.Framework;

namespace Byte.Command;

internal class CastGreenSpellCommand : ICommand
{
    private readonly ByteGame game;
    private readonly Link link;
    private readonly SpellBook spellBook;
    private readonly ItemFactory itemFactory;

    private TimeSpan? lastCast;
    private IItem? greenSpell;
    private Room? anchorRoom;

    public CastGreenSpellCommand(ByteGame game, Link link, SpellBook spellBook, ItemFactory itemFactory)
    {
        this.game = game;
        this.link = link;
        this.spellBook = spellBook;
        this.itemFactory = itemFactory;
    }

    public void Execute(GameTime gameTime)
    {
        if (!spellBook.IsUnlocked(SpellType.Green))
            return;

        if (lastCast.HasValue && gameTime.TotalGameTime - lastCast.Value < SpellConstants.GREEN_COOLDOWN)
            return;

        lastCast = gameTime.TotalGameTime;

        if (greenSpell is null || anchorRoom is null)
        {
            if (game.Rooms.CurrentRoom is not Room currentRoom)
                return;

            ByteGame.soundManager.PlaySound("MagicalRod");
            IItem marker = itemFactory.CreateGreenSpell(link.Position);
            currentRoom.AddItem(marker);

            greenSpell = marker;
            anchorRoom = currentRoom;
            return;
        }

        Vector2 destination = greenSpell.Position;
        Room targetRoom = anchorRoom;

        greenSpell.Collect();
        greenSpell = null;
        anchorRoom = null;
        GameEvents.RaiseGreenSpellUsed();

        if (targetRoom == game.Rooms.CurrentRoom)
        {
            link.CorrectPosition(destination);
            link.Velocity = Vector2.Zero;
            ProjectileManager.Instance.Clear();
        }
        else
            game.StateMachine.ChangeState(new RoomTransitionState(game, targetRoom, destination));

        GameEvents.RaiseSpellCast(SpellType.Green, link.Position + UseProjectileCommand.LINK_CENTER_OFFSET);
    }
}