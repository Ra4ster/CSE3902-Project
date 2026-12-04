using Byte.Controller;
using Byte.Factory;
using Byte.InventoryAndHud;
using Byte.Player;
using Byte.Projectile;
using Byte.Rooms;
using Byte.Sounds;
using Byte.Spells;
using Byte.States;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Byte.Command;

public static class CommandConstants
{
    internal static readonly Keys[] PressOnlyKeys =
    [
        Keys.E,
        Keys.Enter,
        Keys.R,
        Keys.H,
        Keys.OemOpenBrackets,
        Keys.OemCloseBrackets,
        Keys.I,
        Keys.P,
        Keys.T,
        Keys.D1
    ];

    public static void Configure(
        InputControllers inputControllers,
        ByteGame game,
        RoomManager roomManager,
        Link link,
        InventoryManager inventoryManager,
        InventoryData inventoryData,
        SelectionController selectionController,
        SoundManager soundManager,
        SpellBook spellBook)
    {
        inputControllers.Clear();
        Dictionary<Keys, ICommand> keys = inputControllers.KeyBindings;
        ProjectileFactory projectileFactory = new(
            GameAssets.Instance.LinkSheet,
            GameAssets.Instance.BossSheet);
        ItemFactory itemFactory = new ItemFactory();

        ICommand openInventory = new ChangeStateCommand(
            game.StateMachine,
            () => new InventoryState(game));
        ICommand pause = new ChangeStateCommand(
            game.StateMachine,
            () => new PausedState(game));
        ICommand triggerWin = new TriggerWinCommand();
        ICommand attack = new AttackCommand(game, link);
        ICommand moveUp = new MoveUpCommand(game, link);
        ICommand moveDown = new MoveDownCommand(game, link);
        ICommand moveLeft = new MoveLeftCommand(game, link);
        ICommand moveRight = new MoveRightCommand(game, link);
        ICommand quit = new QuitCommand(game);
        ICommand reset = new ResetCommand(game);
        ICommand takeDamage = new PlayerTakeDamageCommand(link);
        ICommand nextRoom = new NextRoomCommand(game);
        ICommand previousRoom = new PreviousRoomCommand(game);
        ICommand toggleBoundingBoxes = new ToggleBoundingBoxesCommand();
        ICommand pauseMusic = new PauseMusicCommand();
        ICommand interactWithDoor = new InteractWithDoorCommand(
            roomManager,
            link,
            inventoryData,
            soundManager);
        ICommand useEquippedItem = CreateProjectileCommand(
            link,
            inventoryManager,
            inventoryData,
            selectionController,
            projectileFactory);
        ICommand castRedSpell = new CastRedSpellCommand(link, spellBook, projectileFactory);
        ICommand castGreenSpell = new CastGreenSpellCommand(game, link, spellBook, itemFactory);
        keys.Add(Keys.D0, quit);
        keys.Add(Keys.Q, quit);
        keys.Add(Keys.W, moveUp);
        keys.Add(Keys.S, moveDown);
        keys.Add(Keys.A, moveLeft);
        keys.Add(Keys.D, moveRight);
        keys.Add(Keys.Up, moveUp);
        keys.Add(Keys.Down, moveDown);
        keys.Add(Keys.Left, moveLeft);
        keys.Add(Keys.Right, moveRight);
        keys.Add(Keys.Z, attack);
        keys.Add(Keys.N, attack);
        keys.Add(Keys.R, reset);
        keys.Add(Keys.E, takeDamage);
        keys.Add(Keys.Enter, interactWithDoor);
        keys.Add(Keys.OemCloseBrackets, nextRoom);
        keys.Add(Keys.OemOpenBrackets, previousRoom);
        keys.Add(Keys.H, toggleBoundingBoxes);
        keys.Add(Keys.M, pauseMusic);
        keys.Add(Keys.I, openInventory);
        keys.Add(Keys.P, pause);
        keys.Add(Keys.T, triggerWin);
        keys.Add(Keys.B, useEquippedItem);
        keys.Add(Keys.D1, castRedSpell);

        keys.Add(Keys.D3, castGreenSpell);

        inputControllers.LeftClickBindings.Add(GameConstants.WINDOW_SIZE, previousRoom);
        inputControllers.RightClickBindings.Add(GameConstants.WINDOW_SIZE, nextRoom);
    }

    private static ICommand CreateProjectileCommand(
        Link link,
        InventoryManager inventoryManager,
        InventoryData inventoryData,
        SelectionController selectionController,
        ProjectileFactory projectileFactory)
    {
        Func<IProjectile, bool> canUse = inventoryManager.CanUseItem;
        Func<Vector2, Vector2, IProjectile?> createProjectile = (position, direction) =>
        {
            if (selectionController.EquippedItem == ItemType.Bomb && !inventoryData.HasBomb)
            {
                selectionController.UnequipItem();
                return null;
            }
            if (selectionController.EquippedItem == ItemType.Bow && !inventoryData.HasBow)
            {
                selectionController.UnequipItem();
                return null;
            }

            if (selectionController.EquippedItem == ItemType.None)
                return null;

            return selectionController.EquippedItem switch
            {
                ItemType.Bow => projectileFactory.CreateArrow(position, direction),
                ItemType.Bomb => projectileFactory.CreateBomb(position),
                ItemType.Boomerang => projectileFactory.CreateBoomerang(position, direction),
                _ => null
            };
        };

        return new UseProjectileCommand(
            link,
            createProjectile!,
            canUse);
    }
}